using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace ProjectFantasy.UI
{
    // 설정 슬라이더 표시(0~1, 퍼센트 글자), 값 변경 알림 (적용·저장은 모름)
    public sealed class SettingsSliderView : MonoBehaviour
    {
        private const string PercentFormat = "{0:0}%";
        private const float PercentScale = 100f;

        [SerializeField] private Slider slider;
        [SerializeField] private TMP_Text valueLabel;
        public event Action<float> Changed;
        private void Awake()
        {
            slider.onValueChanged.AddListener(HandleValueChanged);
        }
        public void SetValue(float value)
        {
            slider.SetValueWithoutNotify(value);
            UpdateLabel(value);
        }
        private void HandleValueChanged(float value)
        {
            UpdateLabel(value);
            Changed?.Invoke(value);
        }
        private void UpdateLabel(float value) => valueLabel.SetText(PercentFormat, value * PercentScale);
    }

}
