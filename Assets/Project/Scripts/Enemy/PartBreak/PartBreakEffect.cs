using ProjectFantasy.Combat;
using ProjectFantasy.Utils;
using UnityEngine;

namespace ProjectFantasy.Enemy
{
    // 부위 파괴 시 그 부위에서 폭발 이펙트 재생 + 보스 히트스톱
    [RequireComponent(typeof(BreakablePartManager), typeof(HitStop))]
    [DisallowMultipleComponent]
    public sealed class PartBreakEffect : MonoBehaviour
    {
        [Tooltip("파괴 순간 재생할 이펙트 (Looping 끈 Variant)")]
        [SerializeField] private GameObject breakEffectPrefab;
        [Tooltip("파괴 순간 보스 애니메이션 정지 시간 (초)")]
        [SerializeField, Min(0f)] private float breakHitStopDuration = 0.15f;
        [Tooltip("이펙트 부모 (비우면 Pools/Effects)")]
        [SerializeField] private Transform effectRoot;

        private readonly EffectPool effectPool = new EffectPool();
        private BreakablePartManager partManager;
        private HitStop hitStop;

        private void Awake()
        {
            partManager = GetComponent<BreakablePartManager>();
            hitStop = GetComponent<HitStop>();
            effectPool.SetRoot(PoolContainers.Resolve(effectRoot, PoolContainers.Effects));
        }
        private void OnEnable() => partManager.PartBroken += HandlePartBroken;
        private void OnDisable() => partManager.PartBroken -= HandlePartBroken;

        private void HandlePartBroken(BreakablePart part)
        {
            if (breakEffectPrefab != null)
                effectPool.Spawn(breakEffectPrefab, part.GetCenter(transform.position), Quaternion.identity, EffectPool.OneShot);
            hitStop.Apply(breakHitStopDuration);
        }
    }
}
