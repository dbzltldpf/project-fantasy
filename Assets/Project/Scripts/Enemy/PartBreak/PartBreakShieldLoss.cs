using UnityEngine;
namespace ProjectFantasy.Enemy
{
    // 방패를 쥔 부위가 부서지면 방패 상실, 전투 초기화 시 복구
    [RequireComponent(typeof(BreakablePartManager), typeof(EnemyController))]
    [DisallowMultipleComponent]
    public sealed class PartBreakShieldLoss : MonoBehaviour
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
        private void HandlePartBroken(BreakablePart breakablePart)
        {
            if (breakablePart.RemovesShield) enemyController.Loadout.RemoveShield();
        }
        private void HandleCombatReset()
        {
            enemyController.Loadout.RestoreShield();
        }
    }
}
