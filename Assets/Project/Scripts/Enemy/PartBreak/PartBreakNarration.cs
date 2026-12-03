using ProjectFantasy.Narration;
using UnityEngine;
namespace ProjectFantasy.Enemy
{
    // 갑옷에 막혔을 때·첫 부위 파괴 시 안내 내레이션 (전투당 1회씩)
    [RequireComponent(typeof(BreakablePartManager), typeof(EnemyController))]
    [DisallowMultipleComponent]
    public sealed class PartBreakNarration : MonoBehaviour
    {
        [Tooltip("HP가 하한에 막혔을 때 (부위를 부수라는 안내)")]
        [SerializeField] private NarrationData armorBlockedNarration;
        [Tooltip("첫 부위 파괴 시 (이제 쓰러뜨릴 수 있다는 안내)")]
        [SerializeField] private NarrationData armorBrokenNarration;
        [Tooltip("비우면 씬에서 자동 탐색 (최초 1회)")]
        [SerializeField] private NarrationPlayer narrationPlayer;

        private BreakablePartManager partManager;
        private EnemyController enemyController;
        private bool hasPlayedBroken;
        private void Awake()
        {
            partManager = GetComponent<BreakablePartManager>();
            enemyController = GetComponent<EnemyController>();
            if (narrationPlayer == null) narrationPlayer = FindFirstObjectByType<NarrationPlayer>();
        }
        private void OnEnable()
        {
            partManager.ArmorBlocked += HandleArmorBlocked;
            partManager.PartBroken += HandlePartBroken;
            enemyController.CombatReset += HandleCombatReset;
        }
        private void OnDisable()
        {
            partManager.ArmorBlocked -= HandleArmorBlocked;
            partManager.PartBroken -= HandlePartBroken;
            enemyController.CombatReset -= HandleCombatReset;
        }
        private void HandleArmorBlocked() => Play(armorBlockedNarration);
        private void HandlePartBroken(BreakablePart part)
        {
            if (hasPlayedBroken) return;
            hasPlayedBroken = true;
            Play(armorBrokenNarration);
        }
        private void HandleCombatReset() => hasPlayedBroken = false;
        private void Play(NarrationData narrationData)
        {
            if (narrationPlayer != null && narrationData != null) narrationPlayer.Play(narrationData);
        }
    }
}
