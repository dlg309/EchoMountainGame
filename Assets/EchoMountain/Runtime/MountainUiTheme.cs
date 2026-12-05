using UnityEngine;

namespace EchoMountain.Riding
{
    public static class MountainUiTheme
    {
        public static readonly Color Canvas = Hex(0x071421);
        public static readonly Color Surface = Hex(0x10263A);
        public static readonly Color Raised = Hex(0x17344D);
        public static readonly Color Accent = Hex(0x38D6E6);
        public static readonly Color Teal = Hex(0x2BB6C4);
        public static readonly Color Ink = Hex(0xF3F7FA);
        public static readonly Color Muted = Hex(0x9FB3C8);
        public static readonly Color Amber = Hex(0xF59E2D);
        public static readonly Color GlassTint = WithAlpha(Hex(0x0C1F30), 0.88f);
        private static Texture2D rest, hover, active, vignette, previewFade;
        private static GUIStyle glass, featured, slider, thumb;
        private static Texture2D menuScrim;
        public static void MenuScrim(float width, float height)
        {
            if (Event.current.type != EventType.Repaint) return;
            if (!menuScrim)
            {
                menuScrim = new Texture2D(256, 1, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
                for (int i = 0; i < 256; i++)
                {
                    float u = i / 255f;
                    float opacity = Mathf.Lerp(0.98f, 0.02f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.24f, 0.72f, u)));
                    menuScrim.SetPixel(i, 0, WithAlpha(Canvas, opacity));
                }
                menuScrim.Apply(false, true);
            }
            GUI.DrawTexture(new Rect(0, 0, width, height), menuScrim);
        }

        private static Color Hex(int value) => new((value >> 16 & 255) / 255f, (value >> 8 & 255) / 255f, (value & 255) / 255f);
        private static Color WithAlpha(Color color, float alpha) => new(color.r, color.g, color.b, alpha);

        // Reusable nine-slice plates; gradients, edges and glows are generated once.
        private static Texture2D Plate(Color fill, Color border, bool glow)
        {
            const int size = 64;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
                { name = "Echo alpine UI plate", hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
            {
                var q = new Vector2(Mathf.Abs(x - 31.5f) - 24f, Mathf.Abs(y - 31.5f) - 24f);
                float distance = new Vector2(Mathf.Max(q.x, 0f), Mathf.Max(q.y, 0f)).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - 5f;
                Color color = Color.Lerp(fill * 0.94f, fill, y / 63f); color.a = fill.a;
                if (distance > 0f) color = WithAlpha(border, glow ? 0.16f * Mathf.Exp(-distance * 0.8f) : 0f);
                else if (distance > -1.1f) color = border;
                pixels[y * size + x] = color;
            }
            texture.SetPixels(pixels); texture.Apply(false, true); return texture;
        }

        private static void Ensure()
        {
            if (rest) return;
            rest = Plate(WithAlpha(Surface, 0.96f), WithAlpha(Muted, 0.24f), false);
            hover = Plate(WithAlpha(Color.Lerp(Surface, Raised, 0.7f), 0.98f), WithAlpha(Accent, 0.70f), true);
            active = Plate(WithAlpha(new Color(0.065f, 0.24f, 0.30f), 0.98f), Accent, true);
            glass = new GUIStyle { border = new RectOffset(12, 12, 12, 12) };
            glass.normal.background = Plate(GlassTint, WithAlpha(Muted, 0.16f), false);
            featured = new GUIStyle(glass);
            featured.normal.background = Plate(GlassTint, WithAlpha(Accent, 0.28f), true);
        }

        public static GUIStyle Button(int size = 17)
        {
            Ensure();
            var style = new GUIStyle(GUI.skin.button) { fontSize = size, fontStyle = FontStyle.Bold,
                border = new RectOffset(12, 12, 12, 12), padding = new RectOffset(12, 12, 5, 5) };
            style.normal.background = rest; style.hover.background = hover; style.focused.background = hover;
            style.active.background = active;
            style.onNormal.background = style.onHover.background = style.onActive.background = style.onFocused.background = active;
            foreach (var state in new[] { style.normal, style.hover, style.active, style.focused,
                style.onNormal, style.onHover, style.onActive, style.onFocused }) state.textColor = Ink;
            return style;
        }

        public static void Glass(Rect rect, bool highlighted = false, bool blur = true)
        {
            if (Event.current.type != EventType.Repaint) return;
            Ensure();
            Color previous = GUI.color; GUI.color = Color.white;
            if (blur && UiFrostedBackdrop.Texture)
            {
                Vector3 a = GUI.matrix.MultiplyPoint3x4(new Vector3(rect.x + 4f, rect.y + 4f));
                Vector3 b = GUI.matrix.MultiplyPoint3x4(new Vector3(rect.xMax - 4f, rect.yMax - 4f));
                GUI.color = new Color(0.55f, 0.72f, 0.90f, 1f);
                GUI.DrawTextureWithTexCoords(new Rect(rect.x + 4f, rect.y + 4f, rect.width - 8f, rect.height - 8f),
                    UiFrostedBackdrop.Texture, new Rect(a.x / Screen.width, 1f - b.y / Screen.height,
                        (b.x - a.x) / Screen.width, (b.y - a.y) / Screen.height));
            }
            GUI.color = Color.white;
            (highlighted ? featured : glass).Draw(rect, GUIContent.none, false, false, false, false);
            GUI.color = previous;
        }

        public static void Backdrop(float width, float height, bool modal = false)
        {
            if (Event.current.type != EventType.Repaint) return;
            Color previous = GUI.color;
            GUI.color = new Color(0.55f, 0.72f, 0.90f, 1f);
            if (UiFrostedBackdrop.Texture) GUI.DrawTexture(new Rect(0, 0, width, height), UiFrostedBackdrop.Texture);
            GUI.color = previous;
            Fill(new Rect(0, 0, width, height), WithAlpha(Canvas, modal ? 0.48f : 0.80f));
            if (!vignette) vignette = Fade(false);
            GUI.DrawTexture(new Rect(0, 0, width, height), vignette);
        }

        public static void Preview(Rect area, Texture image)
        {
            if (Event.current.type != EventType.Repaint || !image) return;
            Fill(area, Canvas);
            GUI.DrawTexture(area, image, ScaleMode.ScaleToFit);
            if (!previewFade) previewFade = Fade(true);
            GUI.DrawTexture(area, previewFade);
        }

        private static Texture2D Fade(bool preview)
        {
            const int size = 128;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
                { name = "Alpine navy vignette", hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
            {
                float u = x / 127f, v = y / 127f;
                float edge = preview ? Mathf.Max(Mathf.Abs(u - 0.5f), Mathf.Abs(v - 0.5f)) * 2f
                    : new Vector2((u - 0.5f) * 1.4f, (v - 0.5f) * 1.1f).magnitude;
                float alpha = preview ? Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.67f, 1f, edge))
                    : Mathf.SmoothStep(0f, 0.85f, edge);
                texture.SetPixel(x, y, WithAlpha(preview ? Canvas : Hex(0x06111C), alpha));
            }
            texture.Apply(false, true); return texture;
        }

        public static float Slider(Rect area, float value, float minimum, float maximum)
        {
            Ensure();
            if (slider == null)
            {
                slider = new GUIStyle(GUI.skin.horizontalSlider) { fixedHeight = 8f, margin = new RectOffset(), border = new RectOffset(4, 4, 4, 4) };
                slider.normal.background = rest;
                thumb = new GUIStyle(GUI.skin.horizontalSliderThumb) { fixedWidth = 12f, fixedHeight = 18f,
                    margin = new RectOffset(0, 0, -5, 0), border = new RectOffset(5, 5, 5, 5) };
                thumb.normal.background = Plate(Ink, Accent, false);
                thumb.hover.background = thumb.active.background = thumb.normal.background;
            }
            float result = GUI.HorizontalSlider(area, value, minimum, maximum, slider, thumb);
            Fill(new Rect(area.x + 2f, area.y + 2f, Mathf.Max(0, (area.width - 12f) * Mathf.InverseLerp(minimum, maximum, result)), 4f), Teal);
            return result;
        }

        public static void Fill(Rect area, Color color)
        {
            Color previous = GUI.color; GUI.color = color;
            GUI.DrawTexture(area, Texture2D.whiteTexture); GUI.color = previous;
        }

        public static float Contrast(Color foreground, Color background)
        {
            float Linear(float c) => c <= 0.04045f ? c / 12.92f : Mathf.Pow((c + 0.055f) / 1.055f, 2.4f);
            float Luminance(Color c) => 0.2126f * Linear(c.r) + 0.7152f * Linear(c.g) + 0.0722f * Linear(c.b);
            float a = Luminance(foreground), b = Luminance(background);
            return (Mathf.Max(a, b) + 0.05f) / (Mathf.Min(a, b) + 0.05f);
        }
    }
}
