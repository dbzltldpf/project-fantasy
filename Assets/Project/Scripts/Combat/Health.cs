using System;
using ProjectFantasy.Core;
using UnityEngine;

namespace ProjectFantasy.Combat
{
    // 체력과 피격 후 무적 시간 관리
    [DisallowMultipleComponent]
    public sealed class Health : MonoBehaviour, IDamageable
    {
        private const int MinMaxHealth = 1;
        private const int NoMinHealth = 0;
        [Tooltip("최대 체력")]
        [SerializeField, Min(MinMaxHealth)] private int maxHealth = 100;
        [Tooltip("피격 후 무적 시간 (초, 허수아비는 0)")]
        [SerializeField, Min(0f)] private float invincibleDuration = 0.5f;

        private IDamageBlocker damageBlocker;
        private IDamageReducer damageReducer;
        private IDamageMultiplier damageMultiplier;
        private IDamageFilter damageFilter;
        private IHealthFloor healthFloor;
        private float invincibleEndTime;
        private bool isInvincibleForced;
        public int MaxHealth => maxHealth;
        public int CurrentHealth { get; private set; }
        public bool IsAlive => CurrentHealth > 0;
        // 테스트 메뉴용 무적 (회피·부활로 풀리지 않음)
        public bool IsTestInvincible { get; set; }
        public bool IsInvincible => IsTestInvincible || isInvincibleForced || Time.time < invincibleEndTime;

        public event Action<int, int> HealthChanged;
        public event Action<DamageInfo> Damaged;
        public event Action<DamageInfo> Blocked;
        public event Action<DamageInfo> Rejected;
        public event Action Died;

        private void Awake()
        {
            CurrentHealth = maxHealth;
            damageBlocker = GetComponent<IDamageBlocker>();
            damageReducer = GetComponent<IDamageReducer>();
            damageMultiplier = GetComponent<IDamageMultiplier>();
            damageFilter = GetComponent<IDamageFilter>();
            healthFloor = GetComponent<IHealthFloor>();
        }

        private DamageInfo ApplyMultiplier(in DamageInfo damageInfo)
        {
            if (damageMultiplier == null) return damageInfo;
            int multipliedAmount = Mathf.RoundToInt(damageInfo.Amount * damageMultiplier.GetMultiplier(damageInfo));
            return damageInfo.WithAmount(multipliedAmount);
        }
        // 방어(가드) → 방어력 감소 → 적용 순서, Damaged에는 감소 후 피해량 전달
        public DamageResult TakeDamage(in DamageInfo damageInfo)
        {
            if (!IsAlive || IsInvincible || damageInfo.Amount <= 0) return DamageResult.Ignored;
            if (damageFilter != null && !damageFilter.CanReceive(damageInfo))
            {
                Rejected?.Invoke(damageInfo);
                return DamageResult.Rejected;
            }
            if (damageBlocker != null && damageBlocker.TryBlock(damageInfo))
            {
                Blocked?.Invoke(damageInfo);
                return DamageResult.Blocked;
            }

            DamageInfo multiplied = ApplyMultiplier(damageInfo);
            DamageInfo applied = damageReducer != null ? multiplied.WithAmount(damageReducer.Reduce(multiplied)) : multiplied;
            int minHealth = healthFloor != null && healthFloor.IsActive ? healthFloor.GetMinHealth(maxHealth) : NoMinHealth;
            CurrentHealth = Mathf.Max(minHealth, CurrentHealth - applied.Amount);
            invincibleEndTime = Time.time + invincibleDuration;

            HealthChanged?.Invoke(CurrentHealth, maxHealth);
            Damaged?.Invoke(applied);
            if (!IsAlive) Died?.Invoke();
            return DamageResult.Applied;
        }

        public void Heal(int amount)
        {
            if (!IsAlive || amount <= 0) return;

            CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
            HealthChanged?.Invoke(CurrentHealth, maxHealth);
        }

        // 데이터 기반 최대 체력 지정 (적 등), 현재 체력도 가득 채움
        public void SetMaxHealth(int value)
        {
            maxHealth = Mathf.Max(MinMaxHealth, value);
            RestoreFull();
        }

        // 최대 체력으로 복구 (사망 상태 포함, 리스폰·허수아비용)
        public void RestoreFull()
        {
            CurrentHealth = maxHealth;
            invincibleEndTime = 0f;
            isInvincibleForced = false;
            HealthChanged?.Invoke(CurrentHealth, maxHealth);
        }
        public void SetInvincible(bool isInvincible) => isInvincibleForced = isInvincible;
        // 막기·방어력·무적을 무시하고 즉시 사망 (테스트용)
        public void Kill()
        {
            if (!IsAlive) return;
            CurrentHealth = 0;
            HealthChanged?.Invoke(CurrentHealth, maxHealth);
            Died?.Invoke();
        }
    }
}
