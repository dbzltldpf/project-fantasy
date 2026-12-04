using UnityEngine;
namespace ProjectFantasy.Enemy
{
    // 부위 파괴 시 해당 메시 숨김, 전투 초기화 시 복구
    [RequireComponent(typeof(BreakablePartManager), typeof(EnemyController))]
    [DisallowMultipleComponent]
    public sealed class BrokenPartVisual : MonoBehaviour
    {
        private BreakablePartManager breakablePartManager;
        private EnemyController enemyController;
        private void Awake()
        {
            breakablePartManager = GetComponent<BreakablePartManager>();
            enemyController = GetComponent<EnemyController>();
        }
        private void OnEnable()
        {
            breakablePartManager.PartBroken += HandlePartBroken;
            enemyController.CombatReset += HandleCombatReset;
        }
        private void OnDisable()
        {
            breakablePartManager.PartBroken -= HandlePartBroken;
            enemyController.CombatReset -= HandleCombatReset;
        }
        private void HandlePartBroken(BreakablePart part)
        {
            SetVisible(part, false);
        }
        private void HandleCombatReset()
        {
            foreach (BreakablePart part in breakablePartManager.BreakableParts)
            {
                SetVisible(part, true);
            }
        }
        private void SetVisible(BreakablePart part, bool visible)
        {
            for (int i = 0; i < part.Renderers.Length; i++)
            {
                if (part.Renderers[i] == null) continue;
                part.Renderers[i].enabled = visible;
            }
        }
    }
}
