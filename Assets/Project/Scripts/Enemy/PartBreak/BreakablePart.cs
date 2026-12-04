using System;
using UnityEngine;

namespace ProjectFantasy.Enemy
{
    [Serializable]
    public sealed class BreakablePart
    {
        private const int NoDurability = 0;
        private const int MinDurability = 1;
        [SerializeField]
        private string displayName;
        [SerializeField]
        private Collider[] colliders;
        [Tooltip("파괴 시 숨길 렌더러 (투구·망토·왼팔)")]
        [SerializeField] private Renderer[] renderers;
        [Tooltip("힌트 아웃라인을 그릴 렌더러 (맞혀야 할 부위, 비우면 파괴 렌더러 사용)")]
        [SerializeField] private Renderer[] hintRenderers;
        private int maxDurability;
        [SerializeField, Min(0f)]
        private float normalMultiplier = 1f;
        [SerializeField, Min(0f)]
        private float brokenMultiplier = 1.5f;
        private int currentDurability;
        [Tooltip("최대 체력 대비 내구도 비율")]
        [SerializeField, Range(0f, 1f)]
        private float durabilityRatio;
        [Tooltip("파괴 시 방패를 잃음 (왼팔 등)")]
        [SerializeField] private bool removesShield;

        public string DisplayName => displayName;
        public Collider[] Colliders => colliders;
        public Renderer[] Renderers => renderers;
        public Renderer[] HintRenderers => hintRenderers != null && hintRenderers.Length > 0 ? hintRenderers : renderers;
        public int MaxDurability => maxDurability;
        public float BrokenMultiplier => brokenMultiplier;
        public int CurrentDurability => currentDurability;
        public bool IsBroken => currentDurability <= NoDurability;
        public bool RemovesShield => removesShield;
        public void ResetState(int ownerMaxHealth)
        {
            int durability = Mathf.RoundToInt(ownerMaxHealth * durabilityRatio);
            maxDurability = Mathf.Max(MinDurability, durability);
            currentDurability = maxDurability;
        }
        // 부위 히트박스 중심 (콜라이더가 없으면 fallback)
        public Vector3 GetCenter(Vector3 fallback) =>
            colliders != null && colliders.Length > 0 ? colliders[0].bounds.center : fallback;
        public float CurrentMultiplier() => IsBroken ? brokenMultiplier : normalMultiplier;

        // 이번 피해로 인해 파괴되었는지 여부를 반환
        public bool ApplyDamage(int amount)
        {
            if (IsBroken) return false;
            currentDurability = Mathf.Max(NoDurability, currentDurability - amount);
            return IsBroken;
        }
    }
}
