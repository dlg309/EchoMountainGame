using UnityEngine;

namespace EchoMountain.Riding
{
    internal static class GameSettings
    {
        internal static GUIStyle MenuButton() => MountainUiTheme.Button();
        private static string Prefix => Application.isEditor ? "Echo.Editor.Settings." : "Echo.Settings.";
        internal static float Master = Read("Master", 0.8f), Effects = Read("Effects", 1f), Wind = Read("Wind", 1f);
        internal static float Fov = Read("Fov", 60f), Distance = Read("Distance", 2.6f);
        internal static bool Spanish = Read("Spanish", 0f) > 0f;
        private static float Read(string name, float fallback) => Application.isBatchMode ? fallback : PlayerPrefs.GetFloat(Prefix + name, fallback);
        internal static string T(string english, string spanish) => Spanish ? spanish : english;
        internal static void Save()
        {
            AudioListener.volume = Master;
            if (Application.isBatchMode) return;
            PlayerPrefs.SetFloat(Prefix + "Master", Master); PlayerPrefs.SetFloat(Prefix + "Effects", Effects);
            PlayerPrefs.SetFloat(Prefix + "Wind", Wind); PlayerPrefs.SetFloat(Prefix + "Fov", Fov);
            PlayerPrefs.SetFloat(Prefix + "Distance", Distance); PlayerPrefs.SetFloat(Prefix + "Spanish", Spanish ? 1f : 0f);
            PlayerPrefs.SetInt(Prefix + "Quality", QualitySettings.GetQualityLevel());
            PlayerPrefs.SetInt(Prefix + "Vsync", QualitySettings.vSyncCount);
            PlayerPrefs.SetInt(Prefix + "Fps", Application.targetFrameRate);
            PlayerPrefs.SetInt(Prefix + "Width", Screen.width); PlayerPrefs.SetInt(Prefix + "Height", Screen.height);
            PlayerPrefs.SetInt(Prefix + "Mode", (int)Screen.fullScreenMode); PlayerPrefs.Save();
        }
        internal static void Apply()
        {
            AudioListener.volume = Master;
            if (Application.isBatchMode || Application.isEditor) return;
            QualitySettings.SetQualityLevel(Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "Quality", QualitySettings.GetQualityLevel()), 0, QualitySettings.names.Length - 1));
            QualitySettings.vSyncCount = PlayerPrefs.GetInt(Prefix + "Vsync", QualitySettings.vSyncCount);
            Application.targetFrameRate = PlayerPrefs.GetInt(Prefix + "Fps", -1);
            if (PlayerPrefs.HasKey(Prefix + "Width")) Screen.SetResolution(PlayerPrefs.GetInt(Prefix + "Width"), PlayerPrefs.GetInt(Prefix + "Height"),
                (FullScreenMode)Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "Mode"), 0, 3));
        }
    }
}
