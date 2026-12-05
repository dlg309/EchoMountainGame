using UnityEngine;

namespace EchoMountain.Riding
{
    public sealed partial class MountainRun
    {
        private Texture2D loadingBackdrop;
        private int resolutionIndex;
        private readonly Vector2Int[] menuResolutions = { new(1280, 720), new(1600, 900), new(1920, 1080), new(2560, 1440) };

        private void DrawEquipped(Rect area)
        {
            if (Event.current.type != EventType.Repaint) return;
            menuRider ??= new MenuRiderPreview(transform);
            MountainUiTheme.Preview(area, menuRider.Texture);
        }

        private void DrawSettings(float width, float height)
        {
            float x = (width - 1120f) * 0.5f, y = (height - 660f) * 0.5f;
            Panel(new Rect(x, y, 1120f, 660f), ice);
            GUI.Label(new Rect(x + 30f, y + 22f, 680f, 60f), GameSettings.T("Settings", "Ajustes"), headline);
            string[] tabs = GameSettings.Spanish ? new[] { "Audio", "Pantalla", "Cámara", "Gráficos", "Idioma" } : settingsTabs;
            settingsTab = GUI.Toolbar(new Rect(x + 30f, y + 95f, 670f, 40f), settingsTab, tabs, button);
            float row = y + 164f;
            bool changed = GUI.changed;
            GUI.changed = false;
            switch (settingsTab)
            {
                case 0:
                    GameSettings.Master = SettingSlider(x, ref row, GameSettings.T("Master volume", "Volumen general"), GameSettings.Master, 0f, 1f, "%", 100f);
                    GameSettings.Effects = SettingSlider(x, ref row, GameSettings.T("Board / landing effects", "Tabla / aterrizaje"), GameSettings.Effects, 0f, 1f, "%", 100f);
                    GameSettings.Wind = SettingSlider(x, ref row, GameSettings.T("Wind ambience", "Ambiente de viento"), GameSettings.Wind, 0f, 1f, "%", 100f);
                    GUI.Label(new Rect(x + 30f, row + 20f, 660f, 65f), GameSettings.T("Audio follows the ride and pauses with the game.", "El audio se pausa con el juego."), copy);
                    break;
                case 1:
                    if (SettingButton(x, ref row, GameSettings.T("Window mode", "Modo de ventana"), Screen.fullScreenMode == FullScreenMode.Windowed ? GameSettings.T("Windowed", "Ventana") : GameSettings.T("Borderless", "Sin bordes")))
                        Screen.fullScreenMode = Screen.fullScreenMode == FullScreenMode.Windowed ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
                    var resolution = menuResolutions[resolutionIndex];
                    if (SettingButton(x, ref row, GameSettings.T("Resolution", "Resolución"), $"{resolution.x} × {resolution.y}  >")) resolutionIndex = (resolutionIndex + 1) % menuResolutions.Length;
                    if (GUI.Button(new Rect(x + 340f, row, 350f, 38f), GameSettings.T("Apply resolution", "Aplicar resolución"), button))
                    { resolution = menuResolutions[resolutionIndex]; Screen.SetResolution(resolution.x, resolution.y, Screen.fullScreenMode); }
                    row += 65f;
                    if (SettingButton(x, ref row, "VSync", QualitySettings.vSyncCount > 0 ? "On" : "Off")) QualitySettings.vSyncCount = QualitySettings.vSyncCount == 0 ? 1 : 0;
                    if (SettingButton(x, ref row, GameSettings.T("Frame limit (VSync off)", "Límite de FPS (sin VSync)"), Application.targetFrameRate <= 0 ? GameSettings.T("Unlimited", "Sin límite") : Application.targetFrameRate + " FPS"))
                        Application.targetFrameRate = Application.targetFrameRate == 30 ? 60 : Application.targetFrameRate == 60 ? 120 : Application.targetFrameRate == 120 ? -1 : 30;
                    break;
                case 2:
                    if (SettingButton(x, ref row, GameSettings.T("Follow camera", "Cámara de seguimiento"), Customization.Look.cinemachine ? "Cinemachine" : "Echo chase")) ChooseLookPart(8, 1);
                    GameSettings.Fov = SettingSlider(x, ref row, GameSettings.T("Field of view", "Campo de visión"), GameSettings.Fov, 45f, 90f, "°");
                    GameSettings.Distance = SettingSlider(x, ref row, GameSettings.T("Follow distance", "Distancia"), GameSettings.Distance, 2f, 6f, " m");
                    break;
                case 3:
                    if (SettingButton(x, ref row, GameSettings.T("Rider shading", "Sombreado"), Customization.Look.toon ? "Toon" : GameSettings.T("Soft lighting", "Luz suave"))) ChooseLookPart(7, 1);
                    if (SettingButton(x, ref row, GameSettings.T("Quality preset", "Calidad"), QualitySettings.names[QualitySettings.GetQualityLevel()]))
                        QualitySettings.SetQualityLevel((QualitySettings.GetQualityLevel() + 1) % QualitySettings.names.Length, true);
                    break;
                case 4:
                    if (SettingButton(x, ref row, GameSettings.T("Menu language", "Idioma del menú"), GameSettings.Spanish ? "Español" : "English")) GameSettings.Spanish = !GameSettings.Spanish;
                    break;
            }
            if (GUI.changed) { AudioListener.volume = GameSettings.Master; settingsDirty = true; }
            GUI.changed |= changed;
            if (GUI.Button(new Rect(x + 30f, y + 588f, 300f, 44f), GameSettings.T("Back", "Volver"), primaryButton))
            { GameSettings.Save(); settingsDirty = false; ShowSettings = false; }
        }

        private bool settingsDirty;
        private float SettingSlider(float x, ref float y, string label, float value, float min, float max, string unit, float factor = 1f)
        {
            GUI.Label(new Rect(x + 30f, y, 310f, 30f), label, copy);
            MountainUiTheme.Glass(new Rect(x + 332f, y - 5f, 370f, 43f), false, false);
            float result = MountainUiTheme.Slider(new Rect(x + 346f, y + 11f, 225f, 20f), value, min, max);
            GUI.Label(new Rect(x + 590f, y, 110f, 30f), (result * factor).ToString(unit == " m" ? "F1" : "F0") + unit, copy);
            y += 72f; return result;
        }

        private bool SettingButton(float x, ref float y, string label, string value)
        {
            GUI.Label(new Rect(x + 30f, y + 5f, 310f, 35f), label, copy);
            bool clicked = GUI.Button(new Rect(x + 340f, y, 350f, 38f), value, button);
            y += 65f; return clicked;
        }

        private void DrawLoading(float width, float height)
        {
            if (!loadingBackdrop) loadingBackdrop = CreateLoadingBackdrop();
            GUI.DrawTexture(new Rect(0f, 0f, width, height), loadingBackdrop, ScaleMode.StretchToFill);
            var logo = new GUIStyle(headline) { fontSize = 80, fontStyle = FontStyle.BoldAndItalic, alignment = TextAnchor.MiddleCenter };
            GUI.Label(new Rect(0, height * 0.21f, width, 110f), "ECHO", logo);
            GUI.Label(new Rect(0, height * 0.21f + 78f, width, 110f), "MOUNTAIN", logo);
            float progress = Mathf.SmoothStep(0f, 1f, 1f - (bootReadyAt - Time.realtimeSinceStartup) / 3f);
            float length = width / 3f, left = (width - length) * 0.5f, top = height * 0.77f;
            Fill(new Rect(left, top, length, 9f), new Color(0.85f, 0.94f, 1f));
            Fill(new Rect(left, top + 9f, length * progress, 4f), ice);
            float bx = left + 24f + progress * (length - 48f);
            Matrix4x4 matrix = GUI.matrix;
            GUIUtility.RotateAroundPivot(-8f + Mathf.Sin(Time.realtimeSinceStartup * 5f) * 3f, new Vector2(bx, top));
            Fill(new Rect(bx - 26f, top - 9f, 52f, 6f), new Color(0.08f, 0.18f, 0.29f));
            Fill(new Rect(bx - 30f, top - 12f, 8f, 6f), ice);
            Fill(new Rect(bx + 23f, top - 12f, 8f, 6f), ice);
            Fill(new Rect(bx - 12f, top - 14f, 6f, 6f), Color.white);
            Fill(new Rect(bx + 8f, top - 14f, 6f, 6f), Color.white);
            GUI.matrix = matrix;
            var caption = new GUIStyle(copy) { alignment = TextAnchor.MiddleCenter };
            GUI.Label(new Rect(0, top + 28f, width, 40f), GameSettings.T("Preparing your line", "Preparando tu camino") + $"   {progress * 100f:F0}%", caption);
        }

        private static Texture2D CreateLoadingBackdrop()
        {
            const int w = 640, h = 360;
            var texture = new Texture2D(w, h, TextureFormat.RGB24, false) { name = "Echo alpine loading backdrop" };
            var pixels = new Color[w * h];
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
            {
                float u = x / (float)w, v = y / (float)h;
                Color color = Color.Lerp(new Color(1f, 0.65f, 0.51f), new Color(0.19f, 0.35f, 0.62f), v);
                for (int layer = 0; layer < 3; layer++)
                {
                    float peak = 0.16f + layer * 0.025f + Mathf.Abs(Mathf.Sin(u * (8f + layer * 3f) + layer * 2.1f)) * (0.25f + layer * 0.055f);
                    if (v < peak - layer * 0.12f)
                        color = v > peak - layer * 0.12f - 0.055f ? new Color(0.88f - layer * 0.06f, 0.88f - layer * 0.03f, 0.97f) : new Color(0.38f - layer * 0.04f, 0.47f - layer * 0.02f, 0.68f);
                }
                if (v < 0.13f + 0.05f * Mathf.Sin(u * 5f)) color = Color.Lerp(new Color(0.64f, 0.77f, 0.92f), Color.white, v * 4f);
                pixels[y * w + x] = color;
            }
            texture.SetPixels(pixels); texture.Apply(); return texture;
        }
    }
}
