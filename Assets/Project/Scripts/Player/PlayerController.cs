using System;
using System.Diagnostics;
using ProjectFantasy.Combat;
using ProjectFantasy.Core;
using ProjectFantasy.InventorySystem;
using ProjectFantasy.Items;
using ProjectFantasy.Magic;
using ProjectFantasy.Weapon;
using UnityEngine;

namespace ProjectFantasy.Player
{
    // 플레이어 컴포넌트 조립과 상태 머신 구동
    [RequireComponent(typeof(PlayerInputHandler), typeof(PlayerMotor), typeof(PlayerAnimator))]
    [RequireComponent(typeof(MeleeAttacker), typeof(Health), typeof(PlayerLoadout))]
    [RequireComponent(typeof(ShieldGuard), typeof(PlayerRangedWeapon), typeof(RangedAttacker))]
    [RequireComponent(typeof(PlayerAmmoVisual), typeof(PlayerMagicCaster), typeof(SpellCaster))]
    [RequireComponent(typeof(HitStop), typeof(PlayerItemHandler))]
    [DisallowMultipleComponent]
    public sealed class PlayerController : MonoBehaviour
    {
        private const float MaxMoveInputMagnitude = 1f;
        private const int InvalidFrame = -1;

        [Tooltip("이동·조준 기준 카메라 (비우면 Main Camera)")]
        [SerializeField] private Transform cameraTransform;
        [Tooltip("조준 지점이 이 거리보다 가깝거나 뒤쪽이면 카메라 정면을 바라봄")]
        [SerializeField, Min(0f)] private float minAimFacingDistance = 1.5f;
        [Tooltip("조준점이 이 거리보다 가까우면 조준선 위에서 발사 (m)")]
        [SerializeField, Min(0f)] private float minLaunchAimDistance = 3f;
        [Tooltip("근접 발사 시 조준점에서 뒤로 물릴 거리 (m)")]
        [SerializeField, Min(0f)] private float closeLaunchBackOffset = 0.3f;
        [Tooltip("피격 경직·넉백 데이터")]
        [SerializeField] private HitReactionData hitReactionData;
        [Tooltip("조준 모드 예상 경로 표시 (선택)")]
        [SerializeField] private TrajectoryPreview trajectoryPreview;

        private StateMachine<PlayerStateBase> stateMachine;
        private Health health;
        private HitStop hitStop;
        private Vector3 cachedAimPoint;
        private int cachedAimFrame = InvalidFrame;

        public PlayerInputHandler InputHandler { get; private set; }
        public PlayerMotor Motor { get; private set; }
        public PlayerAnimator PlayerAnimator { get; private set; }
        public MeleeAttacker Attacker { get; private set; }
        public PlayerLoadout Loadout { get; private set; }
        public ShieldGuard ShieldGuard { get; private set; }
        public PlayerRangedWeapon RangedWeapon { get; private set; }
        public RangedAttacker RangedAttacker { get; private set; }
        public PlayerAmmoVisual AmmoVisual { get; private set; }
        public PlayerMagicCaster MagicCaster { get; private set; }
        public SpellCaster SpellCaster { get; private set; }
        public PlayerItemHandler ItemHandler { get; private set; }
        public HitReactionData HitReactionData => hitReactionData;
        public TrajectoryPreview TrajectoryPreview => trajectoryPreview;
        public AttackComboData AttackComboData => Loadout.CurrentWeapon != null ? Loadout.CurrentWeapon.ComboData : null;
        public bool CanAttack => AttackComboData != null && AttackComboData.ActionCount > 0;
        public bool IsAimViewActive { get; private set; }
        public RangedDraw Draw { get; } = new RangedDraw();
        public bool IsCurrentState(PlayerStateBase stateBase) => stateMachine.CurrentState == stateBase;
        // 장비 변경·아이템 사용 가능 여부
        public bool IsInLocomotion => stateMachine.CurrentState == LocomotionState;
        // 장비 변경·아이템 사용 가능 여부 (평상시, 석궁 장전 중)
        public bool CanUseItems => IsInLocomotion || IsCurrentState(ReloadState);
        public PlayerLocomotionState LocomotionState { get; private set; }
        public PlayerAirState AirState { get; private set; }
        public PlayerAttackState AttackState { get; private set; }
        public PlayerGuardState GuardState { get; private set; }
        public PlayerAimState AimState { get; private set; }
        public PlayerRangedFireState RangedFireState { get; private set; }
        public PlayerReloadState ReloadState { get; private set; }
        public PlayerCastState CastState { get; private set; }
        public PlayerSpellTargetState SpellTargetState { get; private set; }
        public PlayerPickUpState PickUpState { get; private set; }
        public PlayerUseItemState UseItemState { get; private set; }
        public PlayerHitState HitState { get; private set; }
        public PlayerDeadState DeadState { get; private set; }
        public PlayerDodgeState DodgeState { get; private set; }

        // 숄더뷰/조준점 전환 알림 (카메라·UI는 PlayerAimPresenter가 연결)
        public event Action<bool> AimViewChanged;

        private void Awake()
        {
            InputHandler = GetComponent<PlayerInputHandler>();
            Motor = GetComponent<PlayerMotor>();
            PlayerAnimator = GetComponent<PlayerAnimator>();
            PlayerAnimator.SetSpeedRange(Motor.Data.WalkSpeed, Motor.Data.RunSpeed);
            Attacker = GetComponent<MeleeAttacker>();
            Loadout = GetComponent<PlayerLoadout>();
            ShieldGuard = GetComponent<ShieldGuard>();
            RangedWeapon = GetComponent<PlayerRangedWeapon>();
            RangedAttacker = GetComponent<RangedAttacker>();
            AmmoVisual = GetComponent<PlayerAmmoVisual>();
            MagicCaster = GetComponent<PlayerMagicCaster>();
            SpellCaster = GetComponent<SpellCaster>();
            ItemHandler = GetComponent<PlayerItemHandler>();
            health = GetComponent<Health>();
            hitStop = GetComponent<HitStop>();

            if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;

            CreateStates();
        }

        private void OnEnable()
        {
            health.Damaged += HandleDamaged;
            health.Blocked += HandleBlocked;
            health.Died += HandleDied;
            Loadout.WeaponChanged += HandleWeaponChanged;
            stateMachine.StateChanged += HandleStateChanged;
        }

        private void OnDisable()
        {
            health.Damaged -= HandleDamaged;
            health.Blocked -= HandleBlocked;
            health.Died -= HandleDied;
            Loadout.WeaponChanged -= HandleWeaponChanged;
            stateMachine.StateChanged -= HandleStateChanged;
        }

        private void Start()
        {
            ValidateWeaponStates();
            stateMachine.Initialize(LocomotionState);
        }

        // 히트스톱 중에는 상태 시계·이동 모두 정지
        private void Update()
        {
            if (hitStop.IsActive) return;

            float deltaTime = Time.deltaTime;
            stateMachine.Tick(deltaTime);
            Motor.Tick(deltaTime);
        }

        public void ChangeState(PlayerStateBase nextState) => stateMachine.ChangeState(nextState);
        // 체력 회복 후 지정 위치에서 이동 상태로 복귀 (스테이지 재시작)
        public void Revive(Vector3 position, Quaternion rotation)
        {
            health.RestoreFull();
            Motor.Teleport(position, rotation);
            ChangeState(LocomotionState);
        }
        public void StartPickUp(WorldItem target)
        {
            PickUpState.SetTarget(target);
            ChangeState(PickUpState);
        }

        public void StartUseItem(ConsumableData item)
        {
            UseItemState.SetItem(item);
            ChangeState(UseItemState);
        }

        // 카메라 기준 수평 이동 벡터 (크기 = 입력 강도)
        public Vector3 GetCameraRelativeMove()
        {
            Vector2 input = InputHandler.MoveInput;
            if (input.sqrMagnitude <= Mathf.Epsilon) return Vector3.zero;

            Vector3 right = cameraTransform.right;
            right.y = 0f;

            Vector3 move = GetCameraFlatForward() * input.y + right.normalized * input.x;
            return Vector3.ClampMagnitude(move, MaxMoveInputMagnitude);
        }

        // 카메라가 보는 수평 방향 (조준·발사 시 캐릭터 정면)
        public Vector3 GetCameraFlatForward()
        {
            Vector3 forward = cameraTransform.forward;
            forward.y = 0f;
            return forward.sqrMagnitude > Mathf.Epsilon ? forward.normalized : transform.forward;
        }

        // 화면 중앙 조준 레이
        public Ray GetAimRay() => new Ray(cameraTransform.position, cameraTransform.forward);

        // 조준점이 가리키는 월드 지점 (프레임당 레이캐스트 1회로 캐싱)
        public Vector3 GetAimPoint()
        {
            if (cachedAimFrame != Time.frameCount)
            {
                cachedAimPoint = RangedAttacker.ResolveAimPoint(GetAimRay());
                cachedAimFrame = Time.frameCount;
            }
            return cachedAimPoint;
        }

        // 조준 지점을 향하는 수평 방향 (몸·활·조준선 일치), 너무 가깝거나 뒤쪽이면 카메라 정면
        public Vector3 GetAimFacingDirection()
        {
            Vector3 cameraForward = GetCameraFlatForward();
            Vector3 toAimPoint = GetAimPoint() - transform.position;
            toAimPoint.y = 0f;

            bool isTooClose = toAimPoint.sqrMagnitude < minAimFacingDistance * minAimFacingDistance;
            bool isBehind = Vector3.Dot(toAimPoint, cameraForward) <= 0f;
            return isTooClose || isBehind ? cameraForward : toAimPoint.normalized;
        }

        public Vector3 GetMuzzlePosition() => transform.TransformPoint(RangedWeapon.Current.MuzzleOffset);

        // 조준점에 맞는 발사 속도 계산 (미리보기·발사 공용)
        public bool TryResolveLaunch(float speedScale, out Vector3 origin, out Vector3 launchVelocity, out ProjectileProfile profile)
        {

            origin = default;
            launchVelocity = default;
            if (!RangedWeapon.TryGetProjectileProfile(out profile)) return false;

            profile = profile.WithSpeedScale(speedScale);
            origin = GetMuzzlePosition();
            ResolveLaunch(ref origin, profile, out launchVelocity);
            return true;
        }
        // 평소엔 활에서 조준점으로, 근접·뒤쪽·활 경로가 막히면 조준선 위에서 발사
        private void ResolveLaunch(ref Vector3 origin, in ProjectileProfile profile, out Vector3 launchVelocity)
        {
            Vector3 aimPoint = GetAimPoint();
            Vector3 toAimPoint = aimPoint - origin;
            bool isTooClose = toAimPoint.sqrMagnitude < minLaunchAimDistance * minLaunchAimDistance;
            bool isBehind = Vector3.Dot(toAimPoint, cameraTransform.forward) <= 0f;
            bool isBlocked = RangedAttacker.IsLaunchBlocked(origin, aimPoint, closeLaunchBackOffset);
            if (isTooClose || isBehind || isBlocked)
            {
                Ray aimRay = GetAimRay();
                float muzzleDepth = Vector3.Dot(origin - aimRay.origin, aimRay.direction);
                float aimDistance = Vector3.Distance(aimRay.origin, aimPoint);
                origin = aimRay.GetPoint(Mathf.Max(0f, Mathf.Min(muzzleDepth, aimDistance - closeLaunchBackOffset)));
                launchVelocity = aimRay.direction * profile.Speed;
                return;
            }
            launchVelocity = RangedAttacker.ResolveLaunchVelocity(origin, aimPoint, profile);
        }
        public void SetInvincible(bool isInvincible) => health.SetInvincible(isInvincible);
        private void CreateStates()
        {
            LocomotionState = new PlayerLocomotionState(this);
            AirState = new PlayerAirState(this);
            AttackState = new PlayerAttackState(this);
            GuardState = new PlayerGuardState(this);
            AimState = new PlayerAimState(this);
            RangedFireState = new PlayerRangedFireState(this);
            ReloadState = new PlayerReloadState(this);
            CastState = new PlayerCastState(this);
            SpellTargetState = new PlayerSpellTargetState(this);
            PickUpState = new PlayerPickUpState(this);
            UseItemState = new PlayerUseItemState(this);
            HitState = new PlayerHitState(this);
            DeadState = new PlayerDeadState(this);
            DodgeState = new PlayerDodgeState(this);
            stateMachine = new StateMachine<PlayerStateBase>();
        }

        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD")]
        private void ValidateWeaponStates()
        {
            ValidateWeapon(Loadout.UnarmedWeapon);

            Inventory inventory = ItemHandler.Inventory;
            for (int i = 0; i < inventory.Capacity; i++)
            {
                ItemData item = inventory.GetSlot(i).Item;
                if (item is WeaponData weapon) ValidateWeapon(weapon);
                else if (item is ConsumableData consumable) PlayerAnimator.ValidateState(consumable.UseStateName);
            }
        }

        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD")]
        private void ValidateWeapon(WeaponData weapon)
        {
            if (weapon == null)
            {
                UnityEngine.Debug.LogError($"[{nameof(PlayerController)}] 맨손(Unarmed) 무기 데이터가 지정되지 않았습니다.", this);
                return;
            }

            PlayerAnimator.ValidateState(weapon.IdleStateName);

            if (weapon is RangedWeaponData ranged)
            {
                PlayerAnimator.ValidateState(ranged.FireStateName);
                if (ranged.HasWindup) PlayerAnimator.ValidateState(ranged.WindupStateName);
                if (ranged.CanAim) PlayerAnimator.ValidateState(ranged.AimIdleStateName);
                if (ranged.RequiresReload) PlayerAnimator.ValidateState(ranged.ReloadStateName);
                return;
            }

            if (weapon is MagicWeaponData magic)
            {
                ValidateSpell(magic);
                return;
            }

            if (weapon.ComboData == null) return;

            for (int i = 0; i < weapon.ComboData.ActionCount; i++)
            {
                ActionData action = weapon.ComboData.GetAction(i);
                if (action == null)
                {
                    UnityEngine.Debug.LogError($"[{nameof(PlayerController)}] '{weapon.ComboData.name}'의 Action {i}이 비어 있습니다.", weapon.ComboData);
                    continue;
                }

                PlayerAnimator.ValidateState(action.StateName);
            }
        }

        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD")]
        private void ValidateSpell(MagicWeaponData weapon)
        {
            if (weapon.Spell == null)
            {
                UnityEngine.Debug.LogError($"[{nameof(PlayerController)}] '{weapon.name}'에 마법(Spell)이 지정되지 않았습니다.", weapon);
                return;
            }

            PlayerAnimator.ValidateState(weapon.Spell.CastStateName);
            if (weapon.Spell is AreaSpellData area) PlayerAnimator.ValidateState(area.TargetingIdleStateName);
        }

        private void HandleStateChanged(PlayerStateBase previousState, PlayerStateBase nextState)
        {
            if (nextState.UsesAimView == IsAimViewActive) return;

            IsAimViewActive = nextState.UsesAimView;
            AimViewChanged?.Invoke(IsAimViewActive);
        }

        private void HandleWeaponChanged(WeaponData weapon) => PlayerAnimator.SetIdleState(weapon.IdleStateHash);

        private void HandleDamaged(DamageInfo damageInfo)
        {
            if (!health.IsAlive) return;

            HitState.SetDamageInfo(damageInfo);
            ChangeState(HitState);
        }

        private void HandleBlocked(DamageInfo damageInfo) => GuardState.OnBlocked(damageInfo);

        private void HandleDied() => ChangeState(DeadState);
    }
}
