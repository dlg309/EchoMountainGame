using System.Collections;
using System.Linq;
using EchoMountain.Riding;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace EchoMountain.Tests
{
    public sealed class BasinRefreshTests
    {
        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            Time.timeScale = 1f;
            var scene = SceneManager.GetActiveScene();
            if (scene.path != FreeRoamMap.ScenePath) yield break;
            SceneManager.SetActiveScene(SceneManager.CreateScene("Basin refresh cleanup " + System.Guid.NewGuid().ToString("N")));
            yield return SceneManager.UnloadSceneAsync(scene);
        }

        [TestCase(0f, 0f)]
        [TestCase(120f, 60f)]
        [TestCase(71f, 35.5f)]
        [TestCase(-1f, 0f)]
        public void SpeedDisplayHalvesWithoutChangingTheInput(float actual, float display)
        {
            Assert.That(LabHud.DisplaySpeed(actual), Is.EqualTo(display));
        }

        [TestCase(300f, "Easy")]
        [TestCase(419.9f, "Easy")]
        [TestCase(420f, "Medium")]
        [TestCase(564.9f, "Medium")]
        [TestCase(565f, "Hard")]
        public void ParkProgressionHasReadableBoundaries(float z, string tier) =>
            Assert.That(BasinCourseInfo.ParkTier(z), Is.EqualTo(tier));

        [Test]
        public void OutfitDescriptionsRetainBothNamesAndOriginalOutfits()
        {
            for (int i = 0; i < RiderCustomization.CharacterModels.Length; i++)
            {
                Assert.That(RiderCustomization.CharacterLabel(i), Does.Contain(RiderCustomization.CharacterNames[i]));
                Assert.That(RiderCustomization.CharacterDescriptions[i], Is.Not.Empty);
            }
            Assert.That(RiderCustomization.CharacterLabel(0), Does.Contain("Casual 2 Male"));
            Assert.That(RiderCustomization.CharacterLabel(2), Does.Contain("Lucia / Casual Female"));
        }

        [UnityTest]
        public IEnumerator RunsHaveSeparatedStartsAndSolidGuides()
        {
            yield return SceneManager.LoadSceneAsync(FreeRoamMap.ScenePath);
            yield return null;
            var map = Object.FindFirstObjectByType<FreeRoamMap>();
            var root = map.transform.Find("Separated basin runs");
            Assert.That(root, Is.Not.Null);
            Assert.That(map.DropIn(0).position.x, Is.LessThan(map.DropIn(1).position.x - 100f));
            Assert.That(map.DropIn(1).position.x, Is.LessThan(map.DropIn(2).position.x - 90f));
            var barriers = root.Find("West Ridge molded safety barriers").GetComponentsInChildren<BoxCollider>();
            Assert.That(barriers.Length, Is.GreaterThan(330));
            foreach (var barrier in barriers)
            {
                Assert.That(barrier.isTrigger, Is.False);
                Assert.That(barrier.enabled);
                Assert.That(barrier.transform.lossyScale.z, Is.GreaterThan(3f));
            }
            var forest = root.Find("Quaternius run boundary forest");
            Assert.That(forest.GetComponentsInChildren<MeshRenderer>().Length, Is.GreaterThan(400));
            Assert.That(map.Rails.Count, Is.EqualTo(8));
            foreach (var rail in map.Rails)
            {
                Assert.That(rail.path, Is.Not.Null);
                Assert.That(rail.surface.enabled);
            }
            Capture("big-air", new Vector3(-205f, 218f, 245f), new Vector3(-160f, 185f, 160f));
            Capture("west-ridge", new Vector3(48f, 196f, 390f), new Vector3(0f, 151f, 280f));
            Capture("switchyard", new Vector3(173f, 161f, 470f), new Vector3(132f, 133f, 370f));
            float Ground(float x, float z) => map.Terrain.SampleHeight(new Vector3(x, 0f, z));
            Assert.That(Ground(-160f, 170f), Is.GreaterThan(Ground(-160f, 150f) + 3f));
            Assert.That(Ground(-160f, 170f), Is.GreaterThan(Ground(-160f, 220f) + 25f));
            Assert.That(Ground(-80f, 350f), Is.GreaterThan(Ground(0f, 350f) + 8f));
            Time.timeScale = 1f;
        }

        private static void Capture(string name, Vector3 position, Vector3 aim)
        {
            var go = new GameObject("Basin QA camera");
            var camera = go.AddComponent<Camera>(); camera.enabled = false;
            camera.transform.position = position; camera.transform.LookAt(aim);
            camera.clearFlags = CameraClearFlags.Skybox; camera.farClipPlane = 3000f;
            var target = new RenderTexture(1280, 720, 24);
            var pixels = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            var previous = RenderTexture.active;
            try
            {
                target.Create();
                UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(camera,
                    new UnityEngine.Rendering.RenderPipeline.StandardRequest { destination = target });
                RenderTexture.active = target;
                pixels.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); pixels.Apply();
                string folder = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "EchoMountain-Courses-Dec04");
                System.IO.Directory.CreateDirectory(folder);
                System.IO.File.WriteAllBytes(System.IO.Path.Combine(folder, name + ".png"), pixels.EncodeToPNG());
            }
            finally
            {
                RenderTexture.active = previous; target.Release();
                Object.Destroy(target); Object.Destroy(pixels); Object.Destroy(go);
            }
        }

        [UnityTest]
        public IEnumerator BigAirLaunchHasExtendedAirtimeAndResetClearsIt()
        {
            yield return SceneManager.LoadSceneAsync(FreeRoamMap.ScenePath);
            yield return null;
            var map = Object.FindFirstObjectByType<FreeRoamMap>();
            var run = Object.FindFirstObjectByType<MountainRun>();
            var rider = run.GetComponent<LabRider>();
            var body = rider.GetComponent<Rigidbody>();
            float oldCapture = Time.captureDeltaTime;
            Time.captureDeltaTime = Time.fixedDeltaTime;
            try
            {
                Vector3 p = new(-160f, 0f, 153f);
                p.y = map.Terrain.SampleHeight(p) + 0.17f;
                Vector3 ahead = p + Vector3.forward;
                ahead.y = map.Terrain.SampleHeight(ahead) + 0.17f;
                rider.SetSpawn(p, Quaternion.LookRotation(ahead - p));
                body.linearVelocity = body.rotation * Vector3.forward * 26f;
                float air = 0f, longest = 0f, clearance = 0f;
                for (int i = 0; i < 400 && body.position.z < 310f; i++)
                {
                    yield return new WaitForFixedUpdate();
                    if (!rider.IsGrounded) air += Time.fixedDeltaTime; else air = 0f;
                    longest = Mathf.Max(longest, air);
                    clearance = Mathf.Max(clearance, body.position.y - map.Terrain.SampleHeight(body.position));
                }
                Debug.Log($"Big Air: uninterrupted flight {longest:F2}s, clearance {clearance:F2}m");
                Assert.That(longest, Is.GreaterThan(1.5f));
                Assert.That(clearance, Is.GreaterThan(6f));
                run.MoveToDropIn(0);
                Assert.That(Vector3.Distance(body.position, map.DropIn(0).position), Is.LessThan(0.1f));
                Assert.That(run.Tricks.PendingPoints, Is.Zero);
                Assert.That(body.linearVelocity.magnitude, Is.LessThan(0.01f));
            }
            finally { Time.captureDeltaTime = oldCapture; Time.timeScale = 1f; }
        }
    }
}
