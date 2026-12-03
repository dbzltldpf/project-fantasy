using System;
using System.Collections.Generic;
using System.Diagnostics;
using ProjectFantasy.Combat;
using ProjectFantasy.Core;
using ProjectFantasy.Magic;
using ProjectFantasy.Weapon;
using UnityEngine;

namespace ProjectFantasy.Enemy
{
    // 적 컴포넌트 조립과 상태 머신 구동, 스폰·리스폰·전투 판단 공용 규칙
    [RequireComponent(typeof(EnemyNavigator), typeof(EnemyAnimator), typeof(EnemyPerception))]
    [RequireComponent(typeof(EnemyLoadout), typeof(Health), typeof(HitStop))]
    [RequireComponent(typeof(KillReward))]
    [DisallowMultipleComponent]
    public sealed class EnemyController : MonoBehaviour, IDamageFilter
    {
        private const float HalfAngleDivisor = 2f;

        [SerializeField] private EnemyData data;
        [Tooltip("비어 있으면 스폰 지점 기준 Leash Range 원 사용")]
        [SerializeField] private EnemyTerritory territory;
        private StateMachine<EnemyStateBase> stateMachine;
        private Health health;
        private HitStop hitStop;
        private KillReward killReward;
        private Collider[] colliders;
        private bool isSpawned;
        private float nextAttackTime;
        private float nextGuardTime;
        private readonly EnemyStaggerCounter enemyStaggerCounter = new EnemyStaggerCounter();
        private bool isEngaged;

        public EnemyData Data => data;
        public EnemyNavigator Navigator { get; private set; }
        public EnemyAnimator EnemyAnimator { get; private set; }
        public EnemyPerception Perception { get; private set; }
        public EnemyLoadout Loadout { get; private set; }
        public MeleeAttacker Attacker { get; private set; }
        // 원거리·마법 방식에서만 사용 (없으면 null)
        public RangedAttacker RangedAttacker { get; private set; }
        public SpellCaster SpellCaster { get; private set; }
        public Health Health => health;
        public Vector3 HomePosition { get; private set; }
        public Vector3 ReturnPosition { get; private set; }
        public Quaternion ReturnRotation { get; private set; }
        public bool IsBeyondLeash
        {
            get
            {
                if (Perception.Target == null) return false;
                if (territory != null) return false; // 구역 이탈은 Perception이 대상 상실로 처리
                return (transform.position - HomePosition).sqrMagnitude > data.LeashRange * data.LeashRange;
            }
        }
        public bool CanGuard => Loadout.ShieldGuard.HasShield && Time.time >= nextGuardTime;
        public bool IsAttackReady => Time.time >= nextAttackTime;

        public EnemySpawnState SpawnState { get; private set; }
        public EnemyPatrolState PatrolState { get; private set; }
        public EnemyChaseState ChaseState { get; private set; }
        public EnemyAttackState AttackState { get; private set; }
        public EnemyGuardState GuardState { get; private set; }
        public EnemyShootState ShootState { get; private set; }
        public EnemyCastState CastState { get; private set; }
        public EnemyHitState HitState { get; private set; }
        public EnemyReturnState ReturnState { get; private set; }
        public EnemyDeadState DeadState { get; private set; }
        public EnemyGroggyState GroggyState { get; private set; }
        // 시체 유지가 끝나 비활성화됨 (스포너가 리스폰 예약)
        public event Action<EnemyController> Despawned;
        // 귀환·리스폰으로 전투 상태가 초기화됨
        public event Action CombatReset;

        private void Awake()
        {
            Navigator = GetComponent<EnemyNavigator>();
            EnemyAnimator = GetComponent<EnemyAnimator>();
            Perception = GetComponent<EnemyPerception>();
            Loadout = GetComponent<EnemyLoadout>();
            Attacker = GetComponent<MeleeAttacker>();
            RangedAttacker = GetComponent<RangedAttacker>();
            SpellCaster = GetComponent<SpellCaster>();
            health = GetComponent<Health>();
            hitStop = GetComponent<HitStop>();
            killReward = GetComponent<KillReward>();
            colliders = GetComponentsInChildren<Collider>();

            health.SetMaxHealth(data.MaxHealth);
            killReward.SetExperience(data.Experience);
            Loadout.Apply(data);
            EnemyAnimator.Initialize(data.AnimationData, data.Weapon != null ? data.Weapon.IdleStateName : null);
            EnemyAnimator.SetSpeedRange(data.WalkSpeed, data.RunSpeed);
            Perception.Configure(data.SightRange, data.SightAngle, data.LoseRange, data.ProvokedDuration);
            Perception.SetTerritory(territory);

            CreateStates();
            ValidateStates();
        }

        private void OnEnable()
        {
            health.Damaged += HandleDamaged;
            health.Blocked += HandleBlocked;
            health.Died += HandleDied;
            Perception.TargetChanged += HandleTargetChanged;
        }

        private void OnDisable()
        {
            health.Damaged -= HandleDamaged;
            health.Blocked -= HandleBlocked;
            health.Died -= HandleDied;
            Perception.TargetChanged -= HandleTargetChanged;
        }

        // 씬에 직접 배치한 적은 제자리에서 스폰 (스포너가 생성한 적은 이미 스폰됨)
        private void Start()
        {
            if (!isSpawned) Spawn(transform.position, transform.rotation);
        }

        // 히트스톱 중에는 상태 시계·이동 모두 정지
        private void Update()
        {
            bool isFrozen = hitStop.IsActive;
            Navigator.SetPaused(isFrozen);
            if (isFrozen) return;

            float deltaTime = Time.deltaTime;
            if (health.IsAlive) Perception.Tick();
            stateMachine.Tick(deltaTime);
            Navigator.Tick(deltaTime);
        }

        public void ChangeState(EnemyStateBase nextState) => stateMachine.ChangeState(nextState);

        // 스폰·리스폰: 체력·보상 기록·타이머 초기화 후 등장 모션
        public void Spawn(Vector3 position, Quaternion rotation)
        {
            isSpawned = true;
            HomePosition = position;
            ReturnPosition = position;
            ReturnRotation = rotation;
            ResetCombat();
            SetCollidersEnabled(true);
            Navigator.Warp(position, rotation);

            if (stateMachine.CurrentState == null) stateMachine.Initialize(SpawnState);
            else stateMachine.ChangeState(SpawnState);
        }

        public void Despawn()
        {
            gameObject.SetActive(false);
            Despawned?.Invoke(this);
        }
        public void SetTerritory(EnemyTerritory value)
        {
            territory = value;
            Perception.SetTerritory(value);
        }
        // 귀환·리스폰 시 전투 흔적 제거 (체력·기여자·대상)
        public void ResetCombat()
        {
            health.RestoreFull();
            killReward.ClearContributors();
            Perception.ClearTarget();
            nextAttackTime = 0f;
            nextGuardTime = 0f;
            enemyStaggerCounter.Reset();
            CastState.ResetCooldowns();
            CombatReset?.Invoke();
            isEngaged = false;
        }

        // 유지 거리 안에서 대상을 바라보는 중: 전투 방식이 공격·막기·사격·시전 결정
        public void TryStartCombatAction() => data.CombatStyle.TryStartAttack(this);

        public void StartCounter(ActionData action)
        {
            AttackState.SetCounter(action);
            ChangeState(AttackState);
        }

        // 공격·막기·경직이 끝난 뒤 대상 유무에 따라 복귀
        public void ReturnToCombat() => ChangeState(Perception.HasTarget ? (EnemyStateBase)ChaseState : ReturnState);

        public void StartAttackCooldown() => nextAttackTime = Time.time + data.RollAttackCooldown();
        public void StartGuardCooldown() => nextGuardTime = Time.time + data.Guard.GuardCooldown;
        public void StartGroggy(float duration)
        {
            if (!health.IsAlive) return;
            if (stateMachine.CurrentState == GroggyState) return;
            GroggyState.SetDuration(duration);
            ChangeState(GroggyState);
        }
        public void SetCollidersEnabled(bool isEnabled)
        {
            foreach (Collider hitCollider in colliders)
            {
                hitCollider.enabled = isEnabled;
            }
        }

        public bool IsFacingTarget()
        {
            return Vector3.Angle(transform.forward, Perception.GetDirectionToTarget()) <= data.AttackAngle / HalfAngleDivisor;
        }

        private void CreateStates()
        {
            SpawnState = new EnemySpawnState(this);
            PatrolState = new EnemyPatrolState(this);
            ChaseState = new EnemyChaseState(this);
            AttackState = new EnemyAttackState(this);
            GuardState = new EnemyGuardState(this);
            ShootState = new EnemyShootState(this);
            CastState = new EnemyCastState(this);
            HitState = new EnemyHitState(this);
            ReturnState = new EnemyReturnState(this);
            DeadState = new EnemyDeadState(this);
            GroggyState = new EnemyGroggyState(this);
            stateMachine = new StateMachine<EnemyStateBase>();
        }
        // 경직 면역 중에는 피해만 받고 행동 유지 (무한 경직 방지)
        private void HandleDamaged(DamageInfo damageInfo)
        {
            if (!health.IsAlive) return;

            Perception.NotifyAttacked(damageInfo.Instigator);
            if (stateMachine.CurrentState == SpawnState || stateMachine.CurrentState == GroggyState) return;
            float staggerWindow = data.HitReaction.StunDuration + data.StaggerImmunity;
            if (!enemyStaggerCounter.TryStagger(damageInfo.StaggerLimit, staggerWindow)) return;
            HitState.SetDamageInfo(damageInfo);
            ChangeState(HitState);
        }

        private void HandleBlocked(DamageInfo damageInfo)
        {
            Perception.NotifyAttacked(damageInfo.Instigator);
            if (stateMachine.CurrentState == GuardState) GuardState.OnBlocked(damageInfo);
        }

        private void HandleDied()
        {
            EnemyEvents.RaiseEnemyKilled(data);
            ChangeState(DeadState);
        }
        private void HandleTargetChanged(Transform target)
        {
            if (target == null || isEngaged) return;
            isEngaged = true;
            ReturnPosition = transform.position;
            ReturnRotation = transform.rotation;
        }
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD")]
        private void ValidateStates()
        {
            if (data.HitReaction == null) UnityEngine.Debug.LogError($"[{name}] '{data.name}'에 Hit Reaction이 없습니다.", data);

            foreach (string state in data.AnimationData.GetBaseStates())
            {
                EnemyAnimator.ValidateState(state);
            }

            if (data.Weapon != null) EnemyAnimator.ValidateState(data.Weapon.IdleStateName);

            string styleError = data.CombatStyle.Validate(this);
            if (styleError != null) UnityEngine.Debug.LogError($"[{name}] '{data.name}': {styleError}", data);

            // 검증 전용 (에디터·개발 빌드에서 시작 시 1회)
            List<string> states = new List<string>();
            List<ActionData> actions = new List<ActionData>();
            data.CombatStyle.CollectAnimationStates(data, states, actions);
            foreach (string state in states)
            {
                EnemyAnimator.ValidateState(state);
            }
            foreach (ActionData action in actions)
            {
                if (action != null) EnemyAnimator.ValidateState(action.StateName);
            }
        }

        public bool CanReceive(in DamageInfo damageInfo)
        {
            return IsInTerritory(damageInfo) && IsAllowedWeapon(damageInfo);
        }
        private bool IsInTerritory(in DamageInfo damageInfo)
        {
            if (territory == null || damageInfo.Instigator == null) return true;
            return territory.Contains(damageInfo.Instigator.transform.position);
        }
        private bool IsAllowedWeapon(in DamageInfo damageInfo)
        {
            if (damageInfo.Instigator == null) return true;
            if (!damageInfo.Instigator.TryGetComponent(out IWeaponWielder wielder)) return true;
            return data.AllowsWeapon(wielder.CurrentWeaponType);
        }
    }
}
