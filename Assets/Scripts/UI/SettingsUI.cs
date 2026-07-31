using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class SettingsUI : MonoBehaviour
    {
        [SerializeField] private Slider _volumeSlider;
        [SerializeField] private TMP_Dropdown _fullscreenDropdown;
        [SerializeField] private TMP_Dropdown _resolutionDropdown;

        private void Awake()
        {
            LoadResolutions();

            // UI Events
            _volumeSlider.onValueChanged.AddListener(Settings.SetVolume);
            _fullscreenDropdown.onValueChanged.AddListener(Settings.SetFullscreenMode);
            _resolutionDropdown.onValueChanged.AddListener(Settings.SetResolution);

            RegisterCallbacks();
        }

        private void OnDestroy()
        {
            UnregisterCallbacks();
        }

        public void Show(bool show)
        {
            if (show)
            {
                Settings.Load();
                RefreshView();
            }

            gameObject.SetActive(show);
        }

        public void RefreshView()
        {
            _volumeSlider.SetValueWithoutNotify(Settings.Volume);
            _fullscreenDropdown.SetValueWithoutNotify(Settings.FullScreenModeIndex);
            _resolutionDropdown.SetValueWithoutNotify(Settings.ResolutionIndex);
        }

        public void ResetToDefault()
        {
            Settings.ResetToDefault();
            RefreshView();
        }

        public void Apply()
        {
            Settings.SaveAndApply();
        }

        public void RegisterCallbacks()
        {
            Settings.OnVolumeChanged.AddListener(_volumeSlider.SetValueWithoutNotify);
            Settings.OnFullScreenModeChanged.AddListener(_fullscreenDropdown.SetValueWithoutNotify);
            Settings.OnResolutionChanged.AddListener(_resolutionDropdown.SetValueWithoutNotify);
        }

        public void UnregisterCallbacks()
        {
            Settings.OnVolumeChanged.RemoveListener(_volumeSlider.SetValueWithoutNotify);
            Settings.OnFullScreenModeChanged.RemoveListener(_fullscreenDropdown.SetValueWithoutNotify);
            Settings.OnResolutionChanged.RemoveListener(_resolutionDropdown.SetValueWithoutNotify);
        }

        private void LoadResolutions()
        {
            Resolution[] resolutions = Settings.Resolutions;
            _resolutionDropdown.ClearOptions();
            List<string> options = new();

            for (int i = 0; i < resolutions.Length; i++)
            {
                string option = resolutions[i].ToString();
                options.Add(option);
            }

            _resolutionDropdown.AddOptions(options);
            _resolutionDropdown.RefreshShownValue();
            _resolutionDropdown.SetValueWithoutNotify(Settings.ResolutionIndex);
        }
    }
}
