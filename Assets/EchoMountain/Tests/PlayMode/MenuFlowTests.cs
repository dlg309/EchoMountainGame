using System.Collections;
using System.Reflection;
using EchoMountain.Riding;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace EchoMountain.Tests
{
    public sealed class MenuFlowTests
    {
        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            Time.timeScale = 1f;
            var scene = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("Menu test cleanup " + System.Guid.NewGuid().ToString("N")));
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest]
        public IEnumerator ReturnToMenuClearsMotionAndResumesAtDropIn()
        {
            yield return SceneManager.LoadSceneAsync(FreeRoamMap.ScenePath);
            yield return null;
            var run = Object.FindFirstObjectByType<MountainRun>();
            var body = run.GetComponent<Rigidbody>();
            body.linearVelocity = new Vector3(5, 2, 8);
            run.ShowStart();
            Assert.That(Time.timeScale, Is.Zero);
            Assert.That(typeof(MountainRun).GetField("bootMenu", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(run), Is.True);
            Assert.That(body.linearVelocity.sqrMagnitude, Is.LessThan(0.001f));
            Assert.That(run.Tricks.Points, Is.Zero);
            // Same unpause path used by the Ride button.
            var hud = run.GetComponent<LabHud>();
            typeof(LabHud).GetMethod("SetPaused", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(hud, new object[] { false });
            typeof(MountainRun).GetField("bootMenu", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(run, false);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
            run.RestartRun();
            yield return new WaitForFixedUpdate();
            Assert.That(run.GetComponent<LabRider>().IsRecovering, Is.False);
        }

        [Test]
        public void GalleryUsesRequestedNamesWithoutChangingModelIds()
        {
            for (int i = 0; i < RiderCustomization.CharacterModels.Length; i++)
            {
                string model = RiderCustomization.CharacterModels[i];
                Assert.That(RiderCustomization.CharacterNames[i], Is.EqualTo(model.Contains("Female") || model == "Witch" ? "Lucia" : "Jason"));
            }
        }

        [UnityTest]
        public IEnumerator EquippedRiderPortraitRendersAndCleansUp()
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) Assert.Ignore("Requires graphics.");
            yield return SceneManager.LoadSceneAsync(FreeRoamMap.ScenePath);
            yield return null;
            Time.timeScale = 0f;
            var run = Object.FindFirstObjectByType<MountainRun>();
            var type = typeof(MountainRun).Assembly.GetType("EchoMountain.Riding.MenuRiderPreview");
            var preview = (System.IDisposable)System.Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.NonPublic, null, new object[] { run.transform }, null);
            var target = (RenderTexture)type.GetMethod("Render", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(preview, null);
            var previous = RenderTexture.active;
            var pixels = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
            try
            {
                RenderTexture.active = target;
                pixels.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0); pixels.Apply();
                string path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "EchoMountain-Menus-Dec04");
                System.IO.Directory.CreateDirectory(path);
                System.IO.File.WriteAllBytes(System.IO.Path.Combine(path, "equipped-rider.png"), pixels.EncodeToPNG());
                int visible = 0;
                Color background = pixels.GetPixel(0, 0);
                foreach (Color pixel in pixels.GetPixels()) if (Vector4.Distance(pixel, background) > 0.1f) visible++;
                Assert.That(visible, Is.GreaterThan(3000), "The equipped rider and board must be visible.");
            }
            finally { RenderTexture.active = previous; Object.Destroy(pixels); preview.Dispose(); }
            yield return null;
            Assert.That(GameObject.Find("Menu equipped rider preview"), Is.Null);
        }

        [UnityTest]
        public IEnumerator MenuPanelsRenderAcrossPausedFrames()
        {
            yield return SceneManager.LoadSceneAsync(FreeRoamMap.ScenePath);
            yield return null;
            var run = Object.FindFirstObjectByType<MountainRun>();
            run.ShowStart();
            for (int i = 0; i < 6; i++) yield return null;
            var hud = run.GetComponent<LabHud>();
            var gallery = typeof(LabHud).GetProperty("ShowCustomization", BindingFlags.NonPublic | BindingFlags.Instance);
            gallery.SetValue(hud, true);
            for (int i = 0; i < 6; i++) yield return null;
            gallery.SetValue(hud, false);
            typeof(MountainRun).GetProperty("ShowSettings", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(run, true);
            for (int i = 0; i < 6; i++) yield return null;
            LogAssert.NoUnexpectedReceived();
        }
    }
}
