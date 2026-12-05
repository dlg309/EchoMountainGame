using System.Collections;
using EchoMountain.Riding;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace EchoMountain.Tests
{
    public sealed class UiThemeTests
    {
        [TestCase(0)] [TestCase(1)] [TestCase(2)] [TestCase(3)]
        public void TextAndAccentLabelsPassContrastOverBrightSnow(int role)
        {
            Color[] labels = { MountainUiTheme.Ink, MountainUiTheme.Muted, MountainUiTheme.Accent, MountainUiTheme.Teal };
            Color glass = MountainUiTheme.GlassTint;
            Color snowBehindGlass = Color.Lerp(Color.white, new Color(glass.r, glass.g, glass.b), glass.a);
            Assert.That(MountainUiTheme.Contrast(labels[role], snowBehindGlass), Is.GreaterThanOrEqualTo(4.5f));
            Assert.That(MountainUiTheme.Contrast(labels[role], MountainUiTheme.Surface), Is.GreaterThanOrEqualTo(4.5f));
        }

        [UnityTest]
        public IEnumerator FrostedBackdropRendersWhilePausedAndReleasesOnDisable()
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) Assert.Ignore("Requires graphics.");
            yield return SceneManager.LoadSceneAsync(FreeRoamMap.ScenePath);
            yield return null;
            var run = Object.FindFirstObjectByType<MountainRun>();
            run.ShowStart();
            try
            {
                for (int frame = 0; frame < 12; frame++) yield return null;
                var backdrop = run.GetComponent<UiFrostedBackdrop>();
                Assert.That(backdrop, Is.Not.Null);
                Assert.That(UiFrostedBackdrop.Texture, Is.Not.Null);
                Assert.That(UiFrostedBackdrop.Texture.IsCreated(), Is.True);
                var texture = UiFrostedBackdrop.Texture;
                var pixels = new Texture2D(texture.width, texture.height, TextureFormat.RGB24, false);
                var previous = RenderTexture.active;
                try
                {
                    RenderTexture.active = texture;
                    pixels.ReadPixels(new Rect(0, 0, texture.width, texture.height), 0, 0); pixels.Apply();
                    string folder = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "EchoMountain-Theme-Dec05");
                    System.IO.Directory.CreateDirectory(folder);
                    System.IO.File.WriteAllBytes(System.IO.Path.Combine(folder, "blurred-world.png"), pixels.EncodeToPNG());
                    float minimum = 1f, maximum = 0f;
                    foreach (Color pixel in pixels.GetPixels()) { minimum = Mathf.Min(minimum, pixel.grayscale); maximum = Mathf.Max(maximum, pixel.grayscale); }
                    Assert.That(maximum - minimum, Is.GreaterThan(0.10f), "Blur must contain rendered scenery.");
                }
                finally { RenderTexture.active = previous; Object.Destroy(pixels); }
                backdrop.enabled = false;
                yield return null;
                Assert.That(UiFrostedBackdrop.Texture, Is.Null);
                Assert.That(GameObject.Find("Alpine UI backdrop camera"), Is.Null);
                LogAssert.NoUnexpectedReceived();
            }
            finally { Time.timeScale = 1f; }
            var scene = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("Theme cleanup " + System.Guid.NewGuid().ToString("N")));
            yield return SceneManager.UnloadSceneAsync(scene);
        }
    }
}
