using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public static class Settings
{
    // Fields
    public static float Volume { get; private set; }
    public static int FullScreenModeIndex { get; private set; }
    public static int ResolutionIndex { get; private set; }
    public static Resolution[] Resolutions { get; } = Screen.resolutions.Reverse().ToArray();

    // Events
    public static UnityEvent<float> OnVolumeChanged { get; } = new UnityEvent<float>();
    public static UnityEvent<int> OnFullScreenModeChanged { get; } = new UnityEvent<int>();
    public static UnityEvent<int> OnResolutionChanged { get; } = new UnityEvent<int>();

    // Defaults
    private const float DEFAULT_VOLUME = 1.0f;

    public static void SetVolume(float value)
    {
        Volume = value;
    }

    public static void SetFullscreenMode(int index)
    {
        FullScreenModeIndex = index;
    }

    public static void SetResolution(int index)
    {
        ResolutionIndex = index;
    }

    #region Data

    public static void ResetToDefault()
    {
        SetVolume(DEFAULT_VOLUME);
        SetFullscreenMode(0);
        SetResolution(0);
    }

    public static void LoadAndApply()
    {
        Load();
        Apply();
    }

    public static void SaveAndApply()
    {
        Save();
        Apply();
    }

    public static void Load()
    {
        SetVolume(PlayerPrefs.GetFloat("Volume", DEFAULT_VOLUME));
        SetFullscreenMode(PlayerPrefs.GetInt("FullScreenMode", 0));
        SetResolution(PlayerPrefs.GetInt("ResolutionIndex", 0));

        Debug.Log("Settings loaded from PlayerPrefs");
    }

    private static void Save()
    {
        PlayerPrefs.SetFloat("Volume", Volume);
        PlayerPrefs.SetInt("FullScreenMode", FullScreenModeIndex);
        PlayerPrefs.SetInt("ResolutionIndex", ResolutionIndex);
        PlayerPrefs.Save();

        Debug.Log("Settings saved to PlayerPrefs");
    }

    private static void Apply()
    {
        // Apply volume
        AudioListener.volume = Volume;

        // Get fullscreen mode
        FullScreenMode fsMode = default;
        switch (FullScreenModeIndex)
        {
            case 0:
                fsMode = FullScreenMode.ExclusiveFullScreen;
                break;
            case 1:
                fsMode = FullScreenMode.Windowed;
                break;
            case 2:
                fsMode = FullScreenMode.FullScreenWindow;
                break;
        }
        // Get resolution
        Resolution res = Resolutions[ResolutionIndex];

        // Apply fullscreen mode and resolution
        Screen.SetResolution(res.width, res.height, fsMode);

        Debug.Log("Settings applied");

        #endregion
    }
}
