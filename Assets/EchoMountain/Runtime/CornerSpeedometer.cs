using UnityEngine;

namespace EchoMountain.Riding
{
    public static class CornerSpeedometer
    {
        private static Texture2D plate;
        private static GUIStyle label, digits, units;
        private const float Radius = 260f;

        public static void Draw(float width, float height, float displayedKmh)
        {
            if (Event.current.type != EventType.Repaint) return;
            if (!plate) plate = CreatePlate();
            label ??= Style(15, MountainUiTheme.Teal, FontStyle.Bold);
            digits ??= Style(36, MountainUiTheme.Ink, FontStyle.Bold);
            units ??= Style(13, MountainUiTheme.Muted, FontStyle.Normal);
            Matrix4x4 previousMatrix = GUI.matrix;
            Color previousColor = GUI.color;
            GUI.color = Color.white;
            const float inset = 12f;
            var panel = new Rect(width - Radius - inset, height - Radius - inset, Radius, Radius);
            GUI.DrawTexture(panel, plate);
            GUI.Label(new Rect(width - 104f, height - 242f, 90f, 25f), "SPEED", label);
            Vector2 pivot = new(width - 51f, height - 75f);
            const float scaleRadius = 148f;
            for (int i = 0; i < 90; i++)
            {
                Vector2 a = Direction(i / 90f), b = Direction((i + 1) / 90f);
                Line(pivot + a * scaleRadius, pivot + b * scaleRadius, 2f, MountainUiTheme.Teal);
            }
            for (int i = 0; i <= 12; i++)
            {
                Vector2 direction = Direction(i / 12f);
                Line(pivot + direction * (scaleRadius - (i % 3 == 0 ? 17f : 10f)),
                    pivot + direction * (scaleRadius - 4f), i % 3 == 0 ? 2f : 1f, MountainUiTheme.Muted);
            }
            float speed = float.IsFinite(displayedKmh) ? Mathf.Max(0f, displayedKmh) : 0f;
            Vector2 needle = Direction(Mathf.Clamp01(speed / 120f));
            Line(pivot, pivot + needle * 119f, 3f, MountainUiTheme.Amber);
            GUI.Label(new Rect(width - 150f, height - 57f, 98f, 48f), speed.ToString("F0"), digits);
            GUI.Label(new Rect(width - 58f, height - 32f, 45f, 22f), "km/h", units);
            GUI.matrix = previousMatrix; GUI.color = previousColor;
        }

        private static Vector2 Direction(float fraction)
        {
            float angle = Mathf.PI + fraction * Mathf.PI * 0.5f;
            return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        }

        // Compose in local GUI coordinates. RotateAroundPivot interprets a scaled pivot
        // differently, causing fullscreen needles and ticks to escape their panel.
        private static void Line(Vector2 start, Vector2 end, float thickness, Color color)
        {
            Matrix4x4 previous = GUI.matrix;
            Color previousColor = GUI.color;
            Vector2 delta = end - start;
            GUI.matrix = previous * Matrix4x4.TRS(start,
                Quaternion.Euler(0f, 0f, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg), Vector3.one);
            GUI.color = color;
            GUI.DrawTexture(new Rect(0f, -thickness * 0.5f, delta.magnitude + 0.4f, thickness), Texture2D.whiteTexture);
            GUI.matrix = previous; GUI.color = previousColor;
        }

        private static Texture2D CreatePlate()
        {
            const int size = 512;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
                { name = "Alpine quarter-circle gauge", hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
            {
                float distance = new Vector2(size - 1f - x, y).magnitude;
                float coverage = Mathf.Clamp01((size - 1f - distance) * 0.8f);
                Color color = Color.Lerp(MountainUiTheme.Canvas, MountainUiTheme.Surface, y / (float)size);
                if (distance > size - 4f) color = Color.Lerp(color, MountainUiTheme.Teal, 0.28f);
                color.a = coverage * 0.94f;
                pixels[y * size + x] = color;
            }
            texture.SetPixels(pixels); texture.Apply(false, true); return texture;
        }

        private static GUIStyle Style(int size, Color color, FontStyle weight)
        {
            var style = new GUIStyle(GUI.skin.label) { fontSize = size, fontStyle = weight };
            style.normal.textColor = color; return style;
        }
    }
}
