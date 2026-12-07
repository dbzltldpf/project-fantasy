using ProjectFantasy.UI;
using UnityEngine;
using UnityEngine.Audio;
namespace ProjectFantasy.Settings
{
    // 믹서 채널 볼륨 적용·저장(PlayerPrefs), 시작 시 저장값 복원
    public sealed class VolumeSettings : MonoBehaviour
    {
        private const float MinLinearVolume = 0.0001f;
        private const float DecibelPerLog = 20f;
        [SerializeField] private AudioMixer mixer;
        [SerializeField] private string exposedParameter;
        [SerializeField] private string prefsKey;
        [SerializeField, Range(0, 1)] private float defaultVolume = 1f;
        [SerializeField] private SettingsSliderView sliderView;

        private void OnEnable()
        {
            sliderView.Changed += Select;
        }
        private void OnDisable()
        {
            sliderView.Changed -= Select;
        }
        // SetFloat는 Awake에서 무시되므로 Start에서 복원
        private void Start()
        {
            float saved = PlayerPrefs.GetFloat(prefsKey, defaultVolume);
            Apply(saved);
            sliderView.SetValue(saved);
        }
        private void Select(float volume)
        {
            Apply(volume);
            PlayerPrefs.SetFloat(prefsKey, volume);
        }
        private void Apply(float volume)
        {
            float decibel = Mathf.Log10(Mathf.Max(MinLinearVolume, volume)) * DecibelPerLog;
            mixer.SetFloat(exposedParameter, decibel);
        }
    }

}