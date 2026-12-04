using System;
using System.Collections.Generic;
using System.Diagnostics;
using ProjectFantasy.Combat;
using ProjectFantasy.Core;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace ProjectFantasy.Enemy
{
    [DisallowMultipleComponent]
    public sealed class BreakablePartManager : MonoBehaviour, IDamageMultiplier, IHealthFloor
    {
        private const float NoMultiplier = 1f;
        private const int NoFrame = -1;
        [Tooltip("피해 로그 출력 (에디터/개발 빌드 전용)")]
        [SerializeField] private bool logPartDamage = true;
        private int guardBrokenFrame = NoFrame;
        [Tooltip("부위가 하나도 안 부서졌을 때 체력 하한 (최대 체력 대비)")]
        [SerializeField, Range(0, 1)] private float armoredHealthRatio = 0.5f;
        private int brokenCount;
        [SerializeField] private BreakablePart[] breakableParts;
        private readonly Dictionary<Collider, BreakablePart> partByCollider = new Dictionary<Collider, BreakablePart>();
        private Health health;
        private EnemyController enemyController;
        private ShieldGuard shieldGuard;
        private bool hasNotifiedArmorBlocked;

        public event Action<BreakablePart> PartBroken;
        public event Action ArmorBlocked;
        public IReadOnlyList<BreakablePart> BreakableParts => breakableParts;
        public bool IsArmored => brokenCount == 0;
        public bool IsActive => IsArmored;
        public int GetMinHealth(int maxHealth) => Mathf.CeilToInt(maxHealth * armoredHealthRatio);
        private void Awake()
        {
            health = GetComponent<Health>();
            enemyController = GetComponent<EnemyController>();
            shieldGuard = GetComponent<ShieldGuard>();

            foreach (var part in breakableParts)
            {
                foreach (var hitbox in part.Colliders)
                {
                    if (hitbox == null) continue;
                    if (partByCollider.ContainsKey(hitbox))
                    {
                        Debug.LogWarning($"[{nameof(BreakablePartManager)}] '{hitbox.name}' 콜라이더가 여러 부위에 등록되어 있습니다. 첫 부위만 사용합니다.", this);
                        continue;
                    }
                    partByCollider[hitbox] = part;
                }
            }
        }
        private void OnEnable()
        {
            health.Damaged += HandleDamaged;
            enemyController.CombatReset += HandleCombatReset;
            if (shieldGuard != null) shieldGuard.GuardBroken += HandleGuardBroken;
        }
        private void OnDisable()
        {
            health.Damaged -= HandleDamaged;
            enemyController.CombatReset -= HandleCombatReset;
            if (shieldGuard != null) shieldGuard.GuardBroken -= HandleGuardBroken;
        }
        private void HandleDamaged(DamageInfo damageInfo)
        {
            DamageHitPart(damageInfo);
            NotifyArmorBlockedOnce();
        }
        private void HandleGuardBroken(DamageInfo damageInfo)
        {
            guardBrokenFrame = Time.frameCount;
            foreach (BreakablePart part in breakableParts)
            {
                if (part.RemovesShield) DamagePart(part, damageInfo.Amount);
            }
        }
        private void HandleCombatReset()
        {
            brokenCount = 0;
            foreach (var part in breakableParts)
            {
                part.ResetState(health.MaxHealth);
            }
            hasNotifiedArmorBlocked = false;
        }
        private void DamagePart(BreakablePart part, int amount)
        {
            bool justBroken = part.ApplyDamage(amount);
            LogPartDamage(part, amount, justBroken);
            if (justBroken)
            {
                brokenCount++;
                PartBroken?.Invoke(part);
            }
        }
        // 맞은 콜라이더가 부위면 내구도 감소 (가드 파괴와 같은 프레임 타격은 제외)
        private void DamageHitPart(in DamageInfo damageInfo)
        {
            // 가드 파괴 충격은 방패 부위가 이미 받았으므로 같은 프레임 타격은 건너뜀
            if (Time.frameCount == guardBrokenFrame) return;
            if (damageInfo.HitCollider == null) return;
            if (!partByCollider.TryGetValue(damageInfo.HitCollider, out BreakablePart breakablePart)) return;
            DamagePart(breakablePart, damageInfo.Amount);
        }
        public float GetMultiplier(in DamageInfo damageInfo)
        {
            if (damageInfo.HitCollider == null) return NoMultiplier;
            return partByCollider.TryGetValue(damageInfo.HitCollider, out BreakablePart hitPart) ? hitPart.CurrentMultiplier() : NoMultiplier;
        }
        // 갑옷 상태에서 HP가 바닥에 닿으면 전투당 한 번 알림
        private void NotifyArmorBlockedOnce()
        {
            if (hasNotifiedArmorBlocked || !IsArmored) return;
            if (health.CurrentHealth > GetMinHealth(health.MaxHealth)) return;
            hasNotifiedArmorBlocked = true;
            ArmorBlocked?.Invoke();
        }
        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD")]
        private void LogPartDamage(BreakablePart breakablePart, int amount, bool justBroken)
        {
            if (!logPartDamage) return;
            Debug.Log($"[{name}] {breakablePart.DisplayName} -{amount} ({breakablePart.CurrentDurability}/{breakablePart.MaxDurability}) {(justBroken ? "→ 파괴!" : "")}", this);
        }
    }
}