using System.Collections.Generic;
using UnityEngine;

namespace ProjectFantasy.Enemy
{
    // 갑옷에 막히면 안 부서진 부위 아웃라인 깜빡임, 첫 파괴·전투 초기화 시 끔
    [RequireComponent(typeof(BreakablePartManager), typeof(EnemyController))]
    [DisallowMultipleComponent]
    public sealed class BrokenPartOutline : MonoBehaviour
    {
        private const float BlinkRange = 1f;
        private static readonly Color HiddenColor = Color.black;
        [Tooltip("힌트 아웃라인 머티리얼")]
        [SerializeField] private Material outlineMaterial;
        [Tooltip("힌트 아웃라인 색")]
        [SerializeField, ColorUsage(false, true)] private Color hintColor = new Color(1f, 0.1f, 0.05f);
        [Tooltip("초당 깜빡임 속도")]
        [SerializeField, Min(0f)] private float blinkSpeed = 2f;
        private bool isHinting;
        private EnemyController enemyController;
        private BreakablePartManager breakablePartManager;
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private MaterialPropertyBlock propertyBlock;
        private readonly Dictionary<Renderer, int> outlineSlotByRenderer = new Dictionary<Renderer, int>();
        private void Awake()
        {
            enemyController = GetComponent<EnemyController>();
            breakablePartManager = GetComponent<BreakablePartManager>();
            propertyBlock = new MaterialPropertyBlock();

            if (outlineMaterial == null)
            {
                Debug.LogWarning($"[{name}] outlineMaterial 비어있음", this);
                return;
            }

            foreach (var breakablePart in breakablePartManager.BreakableParts)
            {
                foreach (var renderer in breakablePart.HintRenderers)
                {
                    if (renderer == null) continue;

                    Material[] baseMaterial = renderer.sharedMaterials;
                    Material[] newMaterial = new Material[baseMaterial.Length + 1];
                    System.Array.Copy(baseMaterial, newMaterial, baseMaterial.Length);
                    newMaterial[newMaterial.Length - 1] = outlineMaterial;
                    renderer.sharedMaterials = newMaterial;
                    outlineSlotByRenderer[renderer] = baseMaterial.Length;
                }
                SetOutLineColor(breakablePart, HiddenColor);

            }
        }
        private void OnEnable()
        {
            enemyController.CombatReset += HandleCombatReset;
            breakablePartManager.PartBroken += HandlePartBroken;
            breakablePartManager.ArmorBlocked += HandleArmorBlocked;
        }
        private void OnDisable()
        {
            enemyController.CombatReset -= HandleCombatReset;
            breakablePartManager.PartBroken -= HandlePartBroken;
            breakablePartManager.ArmorBlocked -= HandleArmorBlocked;
        }
        private void HandleArmorBlocked() => isHinting = true;
        private void HandlePartBroken(BreakablePart breakablePart) => StopHint();
        private void HandleCombatReset() => StopHint();
        private void StopHint()
        {
            isHinting = false;
            foreach (var breakablePart in breakablePartManager.BreakableParts)
            {
                SetOutLineColor(breakablePart, HiddenColor);
            }
        }
        private void Update()
        {
            if (!isHinting) return;
            Color color = Color.Lerp(HiddenColor, hintColor, Mathf.PingPong(Time.time * blinkSpeed, BlinkRange));
            foreach (var breakablePart in breakablePartManager.BreakableParts)
            {
                if (!breakablePart.IsBroken) SetOutLineColor(breakablePart, color);
            }
        }
        private void SetOutLineColor(BreakablePart breakablePart, Color color)
        {
            propertyBlock.SetColor(BaseColorId, color);
            foreach (var renderer in breakablePart.HintRenderers)
            {
                if (renderer == null) continue;

                if (!outlineSlotByRenderer.TryGetValue(renderer, out int index)) continue;
                renderer.SetPropertyBlock(propertyBlock, index);
            }
        }

    }

}
