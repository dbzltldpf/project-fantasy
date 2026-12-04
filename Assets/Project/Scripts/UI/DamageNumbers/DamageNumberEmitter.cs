using ProjectFantasy.Combat;
using ProjectFantasy.Core;
using ProjectFantasy.Enemy;
using UnityEngine;

namespace ProjectFantasy.UI
{
    // Health 피격·무효·가드 파괴·부위 파괴 시 숫자·글자 표시 요청 (허수아비·적 공용)
    [RequireComponent(typeof(Health))]
    [DisallowMultipleComponent]
    public sealed class DamageNumberEmitter : MonoBehaviour
    {
        [Tooltip("비우면 씬에서 자동 탐색 (최초 1회)")]
        [SerializeField] private DamageNumberSpawner spawner;

        private Health health;
        private ShieldGuard shieldGuard;
        private BreakablePartManager partManager;

        private void Awake()
        {
            health = GetComponent<Health>();
            if (spawner == null) spawner = FindFirstObjectByType<DamageNumberSpawner>();
            TryGetComponent(out shieldGuard);
            TryGetComponent(out partManager);
        }

        private void OnEnable()
        {
            health.Damaged += HandleDamaged;
            health.Rejected += HandleImmune;
            if (shieldGuard != null) shieldGuard.GuardBroken += HandleGuardBroken;
            if (partManager != null) partManager.PartBroken += HandlePartBroken;
        }
        private void OnDisable()
        {
            health.Damaged -= HandleDamaged;
            health.Rejected -= HandleImmune;
            if (shieldGuard != null) shieldGuard.GuardBroken -= HandleGuardBroken;
            if (partManager != null) partManager.PartBroken -= HandlePartBroken;
        }
        private void HandleDamaged(DamageInfo damageInfo)
        {
            if (spawner != null) spawner.Spawn(damageInfo.Amount, damageInfo.HitPoint);
        }
        private void HandleImmune(DamageInfo damageInfo)
        {
            if (spawner != null) spawner.SpawnImmune(damageInfo.HitPoint);
        }
        private void HandleGuardBroken(DamageInfo damageInfo)
        {
            if (spawner != null) spawner.SpawnGuardBreak(damageInfo.HitPoint);
        }
        private void HandlePartBroken(BreakablePart part)
        {
            if (spawner != null) spawner.SpawnPartBreak(part.DisplayName, part.GetCenter(transform.position));
        }
    }
}
