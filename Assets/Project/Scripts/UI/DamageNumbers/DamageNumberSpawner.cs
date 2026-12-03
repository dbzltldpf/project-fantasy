using System;
using ProjectFantasy.Utils;
using UnityEngine;

namespace ProjectFantasy.UI
{
    // 씬 단위 데미지 숫자 생성·풀링 (DamageNumberEmitter가 요청)
    [DisallowMultipleComponent]
    public sealed class DamageNumberSpawner : MonoBehaviour
    {
        [SerializeField] private DamageNumber damageNumberPrefab;
        [SerializeField] private Color damageColor = Color.white;
        [Tooltip("구역 밖 공격 등 피해 거부 시 표시할 글자")]
        [SerializeField] private string immuneText = "무효";
        [SerializeField] private Color immuneColor = Color.green;
        [Tooltip("가드 파괴 시 글자")]
        [SerializeField] private string guardBreakText = "가드 파괴";
        [Tooltip("가드 파괴 글자 색")]
        [SerializeField] private Color guardBreakColor = new Color(1f, 0.6f, 0.1f);
        [Tooltip("부위 파괴 글자 형식 ({0} = 부위 이름)")]
        [SerializeField] private string partBreakFormat = "{0} 파괴!";
        [Tooltip("부위 파괴 글자 색")]
        [SerializeField] private Color partBreakColor = new Color(1f, 0.25f, 0.2f);
        [Tooltip("부위 파괴 글자 수명 배율 (기본 수명 기준)")]
        [SerializeField, Min(1f)] private float partBreakLifetimeScale = 2.5f;
        [Tooltip("글자(무효·가드 파괴)를 데미지 숫자보다 위로 올리는 높이 (m)")]
        [SerializeField, Min(0f)] private float textRaise = 0.3f;
        [SerializeField] private Transform cameraTransform;
        [Tooltip("타격 지점 기준 생성 오프셋")]
        [SerializeField] private Vector3 spawnOffset = new Vector3(0f, 0.3f, 0f);
        [Tooltip("숫자가 겹치지 않도록 수평 랜덤 오프셋 반경")]
        [SerializeField, Min(0f)] private float randomHorizontalRadius = 0.3f;
        [Tooltip("데미지 숫자 부모 (비우면 Pools/DamageNumbers 아래 프리팹별 폴더)")]
        [SerializeField] private Transform poolRoot;
        private readonly PrefabPool<DamageNumber> pool = new PrefabPool<DamageNumber>();
        private Action<DamageNumber> returnAction;

        private void Awake()
        {
            returnAction = ReturnToPool;
            pool.SetRoot(PoolContainers.Resolve(poolRoot, PoolContainers.DamageNumbers));
            if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
        }
        private void SpawnText(string message, Color color, Vector3 worldPosition, float lifetimeScale = DamageNumber.NormalLifetimeScale)
        {
            if (damageNumberPrefab == null) return;
            Rent(worldPosition + Vector3.up * textRaise, out Vector3 position).ShowText(message, position, color, cameraTransform, returnAction, lifetimeScale);
        }
        private DamageNumber Rent(Vector3 worldPosition, out Vector3 position)
        {
            Vector2 randomOffset = UnityEngine.Random.insideUnitCircle * randomHorizontalRadius;
            position = worldPosition + spawnOffset + new Vector3(randomOffset.x, 0f, randomOffset.y);
            return pool.Rent(damageNumberPrefab);
        }
        private void ReturnToPool(DamageNumber number) => pool.Return(damageNumberPrefab, number);
        public void SpawnImmune(Vector3 worldPosition) => SpawnText(immuneText, immuneColor, worldPosition);
        public void SpawnGuardBreak(Vector3 worldPosition) => SpawnText(guardBreakText, guardBreakColor, worldPosition);
        public void Spawn(int amount, Vector3 worldPosition)
        {
            if (damageNumberPrefab == null) return;
            Rent(worldPosition, out Vector3 position).Show(amount, position, damageColor, cameraTransform, returnAction);
        }
        public void SpawnPartBreak(string partName, Vector3 worldPosition) =>
         SpawnText(string.Format(partBreakFormat, partName), partBreakColor, worldPosition, partBreakLifetimeScale);
    }
}
