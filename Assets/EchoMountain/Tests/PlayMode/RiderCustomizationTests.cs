#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using EchoMountain.Riding;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace EchoMountain.Tests
{
    public sealed class RiderCustomizationTests
    {
        private string directory;

        [SetUp]
        public void Setup()
        {
            directory = Path.Combine(Path.GetTempPath(), "EchoMountain-Look-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            if (SceneManager.GetActiveScene().path == FreeRoamMap.ScenePath ||
                SceneManager.GetActiveScene().path == FreeRoamMap.MainMenuPath)
            {
                Scene active = SceneManager.GetActiveScene();
                SceneManager.SetActiveScene(SceneManager.CreateScene("Customization test cleanup"));
                yield return SceneManager.UnloadSceneAsync(active);
            }
            if (Directory.Exists(directory)) Directory.Delete(directory, true);
        }

        [Test]
        public void LookPersistsAndRejectsInvalidChoices()
        {
            string path = Path.Combine(directory, RiderCustomizationStore.FileName);
            var store = new RiderCustomizationStore(path);
            RiderLook look = store.Look.Copy();
            look.jacket = 2;
            look.pants = 1;
            look.helmet = 3;
            look.goggles = 4;
            look.topside = 1;
            look.underside = 2;
            Assert.That(store.Set(look));
            Assert.That(new RiderCustomizationStore(path).Look.underside, Is.EqualTo(2));
            Assert.That(new RiderCustomizationStore(path).Look.goggles, Is.EqualTo(4));
            look.helmet = -1;
            Assert.That(store.Set(look), Is.False);
            Assert.That(new RiderCustomizationStore(path).Look.helmet, Is.EqualTo(3));
            File.WriteAllText(path, "broken JSON");
            Assert.That(new RiderCustomizationStore(path).Look.topside, Is.Zero);
        }

        [UnityTest]
        public IEnumerator MenuSelectionsAppearOnEveryModeAndSurviveSceneLoad()
        {
            string path = Path.Combine(directory, RiderCustomizationStore.FileName);
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(FreeRoamMap.MainMenuPath,
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            var course = UnityEngine.Object.FindFirstObjectByType<MountainRun>();
            var store = new RiderCustomizationStore(path);
            course.UseCustomization(store);
            for (int part = 0; part < 6; part++) course.ChooseLookPart(part, 1);
            course.ChooseLookPart(5, 1);
            Assert.That(new RiderCustomizationStore(path).Look.topside, Is.EqualTo(1));
            Assert.That(new RiderCustomizationStore(path).Look.underside, Is.EqualTo(2));

            course.SelectLine(MountainLine.Pine);
            course.StartRun();
            yield return null;
            AssertLook(course, store.Look);
            course.ShowStart();
            course.SelectLine(MountainLine.Summit);
            course.StartRun();
            yield return null;
            AssertLook(course, store.Look);
            course.ShowStart();
            course.StartPractice();
            yield return null;
            AssertLook(course, store.Look);
            course.ShowStart();

            yield return SceneManager.LoadSceneAsync(FreeRoamMap.ScenePath);
            yield return null;
            Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(FreeRoamMap.ScenePath));
            var roam = UnityEngine.Object.FindFirstObjectByType<MountainRun>();
            roam.UseCustomization(new RiderCustomizationStore(path));
            AssertLook(roam, store.Look);
        }

        private static void AssertLook(MountainRun run, RiderLook look)
        {
            Transform rig = run.transform.parent.Find("Segmented rider");
            AssertColor(rig.Find("Jacket"), RiderCustomization.Colors[look.jacket]);
            AssertColor(rig.Find("Rear thigh"), RiderCustomization.Colors[look.pants]);
            AssertColor(rig.Find("Helmet"), RiderCustomization.Colors[look.helmet]);
            AssertColor(rig.Find("Helmet/Goggles"), RiderCustomization.Colors[look.goggles]);
            AssertColor(rig.Find("Front binding"), RiderCustomization.DeckAccents[look.bindings]);
            var graphic = run.transform.Find("Board graphics").GetComponent<MeshRenderer>();
            Assert.That(graphic.sharedMaterials.Length, Is.EqualTo(2));
            Assert.That(graphic.sharedMaterials[0].GetTexture("_BaseMap"), Is.Not.Null);
            Assert.That(graphic.sharedMaterials[1].GetTexture("_BaseMap"), Is.Not.Null);
            Assert.That(run.GetComponent<MeshFilter>().sharedMesh.name, Is.EqualTo("Twin-tip"));
        }

        [UnityTest]
        public IEnumerator CharacterSelectionPersistsAndPreservesRidingBody()
        {
            string path = Path.Combine(directory, RiderCustomizationStore.FileName);
            File.WriteAllText(path, "{\"version\":1,\"jacket\":2}");
            var store = new RiderCustomizationStore(path);
            Assert.That(store.Look.character, Is.EqualTo(1), "Removed default rider migrates to the kept Casual Male.");
            yield return SceneManager.LoadSceneAsync(FreeRoamMap.ScenePath);
            yield return null;
            var run = UnityEngine.Object.FindFirstObjectByType<MountainRun>();
            run.UseCustomization(store);
            var rider = run.GetComponent<LabRider>();
            var body = rider.GetComponent<Rigidbody>();
            var visual = run.GetComponent<LabRiderVisual>();
            var camera = UnityEngine.Object.FindFirstObjectByType<LabCamera>();
            var colliders = run.GetComponentsInChildren<Collider>().Length;
            var background = InputSystem.settings.backgroundBehavior;
            var routing = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            var keyboard = InputSystem.AddDevice<Keyboard>();
            try
            {
                for (int model = 1; model <= 3; model++)
                {
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Escape));
                    yield return null;
                    yield return null;
                    Assert.That(Time.timeScale, Is.Zero);
                    Vector3 position = body.position;
                    uint reset = rider.ResetCount;
                    run.ChooseLookPart(6, 1);
                    run.ChooseLookPart(7, 1);
                    run.ChooseLookPart(8, 1);
                    yield return null;
                    int expected = RiderCustomization.Roster[model];
                    Assert.That(visual.SelectedCharacter, Is.EqualTo(expected));
                    Assert.That(new RiderCustomizationStore(path).Look.character, Is.EqualTo(expected));
                    Assert.That(body.position, Is.EqualTo(position));
                    Assert.That(rider.ResetCount, Is.EqualTo(reset));
                    Assert.That(run.GetComponentsInChildren<Collider>().Length, Is.EqualTo(colliders));
                    Assert.That(camera.UsingCinemachine, Is.EqualTo(store.Look.cinemachine));
                    var skins = run.transform.parent.GetComponentsInChildren<SkinnedMeshRenderer>();
                    if (expected != 0)
                    {
                        Assert.That(skins, Has.Length.EqualTo(1));
                        Assert.That(skins[0].sharedMesh.vertexCount, Is.GreaterThan(1000));
                        Assert.That(skins[0].sharedMaterials[0].shader.name,
                            Is.EqualTo(store.Look.toon ? "Toon/Toon" : "Universal Render Pipeline/Lit"));
                        var baked = new Mesh();
                        skins[0].BakeMesh(baked, true);
                        Assert.That(skins[0].bounds.size.magnitude, Is.LessThan(3f), "The posed skin must stay rider-sized in world metres.");
                        UnityEngine.Object.Destroy(baked);
                    }
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                    yield return null;
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Escape));
                    yield return null;
                    yield return null;
                    Assert.That(Time.timeScale, Is.GreaterThan(0f));
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                    for (int tick = 0; tick < 90; tick++) yield return new WaitForFixedUpdate();
                    Assert.That(rider.SpeedKmh, Is.GreaterThan(3f));
                    run.RestartRun();
                    yield return null;
                    Assert.That(Vector3.Distance(camera.transform.position, body.position), Is.LessThan(12f));
                }
            }
            finally
            {
                InputSystem.RemoveDevice(keyboard);
                InputSystem.settings.backgroundBehavior = background;
                InputSystem.settings.editorInputBehaviorInPlayMode = routing;
            }
        }

        [UnityTest]
        public IEnumerator CinemachineTracksTravelThroughAnAirborneSpinAndReset()
        {
            yield return SceneManager.LoadSceneAsync(FreeRoamMap.ScenePath);
            yield return null;
            var run = UnityEngine.Object.FindFirstObjectByType<MountainRun>();
            var rider = run.GetComponent<LabRider>();
            var body = rider.GetComponent<Rigidbody>();
            var camera = UnityEngine.Object.FindFirstObjectByType<LabCamera>();
            var look = new RiderLook { cinemachine = true };
            run.GetComponent<LabRiderVisual>().ApplyCustomization(look);
            Vector3 start = body.position;
            Quaternion rotation = body.rotation;
            rider.SetSpawn(start + Vector3.up * 25f, rotation);
            body.linearVelocity = rotation * Vector3.forward * 12f;
            for (int frame = 0; frame < 5; frame++) yield return null;
            float before = camera.transform.eulerAngles.y;
            body.rotation *= Quaternion.Euler(0f, 180f, 0f);
            for (int frame = 0; frame < 10; frame++) yield return null;
            Assert.That(Mathf.Abs(Mathf.DeltaAngle(before, camera.transform.eulerAngles.y)), Is.LessThan(35f));
            rider.SetSpawn(start, rotation);
            yield return null;
            yield return null;
            Assert.That(Vector3.Distance(camera.transform.position, body.position), Is.LessThan(12f));
        }

        [UnityTest]
        public IEnumerator GalleryContainsOnlyPackModelsWithOriginalColorsAndFixedLengthLimbs()
        {
            yield return SceneManager.LoadSceneAsync(FreeRoamMap.ScenePath);
            yield return null;
            var run = UnityEngine.Object.FindFirstObjectByType<MountainRun>();
            var visual = run.GetComponent<LabRiderVisual>();
            var rig = run.transform.parent.Find("Segmented rider");
            for (int index = 0; index < RiderCustomization.CharacterNames.Length; index++)
            {
                var prefab = Resources.Load<GameObject>("Characters/" + index);
                Assert.That(prefab, Is.Not.Null);
                Assert.That(Resources.Load<Texture2D>("Characters/Portraits/" + index), Is.Not.Null);
                visual.ApplyCustomization(new RiderLook { character = index });
                yield return null;
                var skin = rig.Find("Selected character").GetComponentInChildren<SkinnedMeshRenderer>();
                var source = prefab.GetComponentInChildren<SkinnedMeshRenderer>();
                Assert.That(skin.sharedMesh, Is.EqualTo(source.sharedMesh));
                for (int slot = 0; slot < skin.sharedMaterials.Length; slot++)
                    Assert.That(Vector4.Distance(skin.sharedMaterials[slot].color, source.sharedMaterials[slot].color), Is.LessThan(0.0001f));
                Assert.That(rig.Find("Helmet").GetComponent<Renderer>().enabled, Is.False);
                Vector3[] scales = Array.ConvertAll(skin.bones, bone => bone.localScale);
                Transform upper = Array.Find(skin.bones, bone => bone.name == "UpperLeg.L");
                Transform lower = Array.Find(skin.bones, bone => bone.name == "LowerLeg.L");
                Transform foot = Array.Find(skin.bones, bone => bone.name == "Foot.L");
                float thighLength = Vector3.Distance(upper.position, lower.position);
                float shinLength = Vector3.Distance(lower.position, foot.position);
                run.GetComponent<LabRider>().RequestJump();
                for (int frame = 0; frame < 5; frame++) yield return null;
                for (int bone = 0; bone < skin.bones.Length; bone++)
                    Assert.That(skin.bones[bone].localScale, Is.EqualTo(scales[bone]), "Pose must not stretch limbs: " + index);
                Assert.That(Vector3.Distance(upper.position, lower.position), Is.EqualTo(thighLength).Within(0.002f));
                Assert.That(Vector3.Distance(lower.position, foot.position), Is.EqualTo(shinLength).Within(0.002f));
                var baked = new Mesh();
                skin.BakeMesh(baked, true);
                Assert.That(skin.bounds.size.y, Is.GreaterThan(0.5f), "The rider must not shrink below visible size: " + index);
                Assert.That(skin.bounds.size.magnitude, Is.LessThan(3f), "World-space rider size: " + index);
                UnityEngine.Object.Destroy(baked);
                run.RestartRun();
            }
        }

        [UnityTest]
        public IEnumerator PausedZombieRemainsVisible([Values(false, true)] bool toon)
        {
            yield return SceneManager.LoadSceneAsync(FreeRoamMap.ScenePath);
            yield return null;
            var run = UnityEngine.Object.FindFirstObjectByType<MountainRun>();
            Time.timeScale = 0f;
            run.GetComponent<LabRiderVisual>().ApplyCustomization(new RiderLook { character = 44, toon = toon });
            yield return null;
            var skin = run.transform.parent.GetComponentInChildren<SkinnedMeshRenderer>();
            var mesh = new Mesh();
            skin.BakeMesh(mesh, true);
            var bounds = new Bounds(skin.transform.TransformPoint(mesh.vertices[0]), Vector3.zero);
            foreach (var vertex in mesh.vertices) bounds.Encapsulate(skin.transform.TransformPoint(vertex));
            Debug.Log($"Zombie toon={toon} bounds={bounds}, board={run.transform.position}, scale={skin.transform.lossyScale}");
            UnityEngine.Object.Destroy(mesh);
            Assert.That(bounds.size.y, Is.InRange(0.5f, 1.8f));
            Assert.That(Vector3.Distance(bounds.center, run.transform.position), Is.LessThan(1.8f));
            if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null)
            {
                var camera = UnityEngine.Object.FindFirstObjectByType<LabCamera>().GetComponent<Camera>();
                var target = new RenderTexture(640, 360, 24);
                var pixels = new Texture2D(640, 360, TextureFormat.RGB24, false);
                var previous = RenderTexture.active;
                try
                {
                    target.Create();
                    UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(camera,
                        new UnityEngine.Rendering.RenderPipeline.StandardRequest { destination = target });
                    RenderTexture.active = target;
                    pixels.ReadPixels(new Rect(0, 0, 640, 360), 0, 0); pixels.Apply();
                    string output = Path.Combine(Path.GetTempPath(), "EchoMountain-Gallery-Dec04");
                    Directory.CreateDirectory(output);
                    File.WriteAllBytes(Path.Combine(output, "zombie-" + toon + ".png"), pixels.EncodeToPNG());
                }
                finally
                {
                    RenderTexture.active = previous;
                    target.Release(); UnityEngine.Object.Destroy(target); UnityEngine.Object.Destroy(pixels);
                }
            }
            Time.timeScale = 1f;
        }

        [UnityTest]
        public IEnumerator BoardPreviewRotatesAndUpdatesBothFacesWhilePaused()
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null)
                Assert.Ignore("Requires a graphics device to inspect rendered preview pixels.");
            yield return SceneManager.LoadSceneAsync(FreeRoamMap.ScenePath);
            yield return null;
            var run = UnityEngine.Object.FindFirstObjectByType<MountainRun>();
            var visual = run.GetComponent<LabRiderVisual>();
            var look = new RiderLook();
            visual.ApplyCustomization(look);
            Time.timeScale = 0f;
            var preview = new BoardPreview(run.transform);
            try
            {
                var front = CapturePreview(preview.Render(0f), "board-top-before");
                yield return null;
                look.topside = 1;
                visual.ApplyCustomization(look);
                var changed = CapturePreview(preview.Render(0f), "board-top-after");
                Assert.That(PixelChanges(front, changed), Is.GreaterThan(300), "Top choice must update the preview.");
                yield return null;
                var back = CapturePreview(preview.Render(180f / 38f), "board-base-before");
                Assert.That(PixelChanges(changed, back), Is.GreaterThan(300), "Rotation must show a different face while paused.");
                yield return null;
                look.underside = 2;
                visual.ApplyCustomization(look);
                var changedBack = CapturePreview(preview.Render(180f / 38f), "board-base-after");
                Assert.That(PixelChanges(back, changedBack), Is.GreaterThan(300), "Base choice must update the preview.");
            }
            finally { preview.Dispose(); Time.timeScale = 1f; }
            yield return null;
            Assert.That(GameObject.Find("Customization board preview"), Is.Null);
        }

        private static Color32[] CapturePreview(Texture source, string name)
        {
            var target = (RenderTexture)source;
            var previous = RenderTexture.active;
            var pixels = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
            try
            {
                RenderTexture.active = target;
                pixels.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0); pixels.Apply();
                string output = Path.Combine(Path.GetTempPath(), "EchoMountain-Gallery-Dec04");
                Directory.CreateDirectory(output);
                File.WriteAllBytes(Path.Combine(output, name + ".png"), pixels.EncodeToPNG());
                return pixels.GetPixels32();
            }
            finally { RenderTexture.active = previous; UnityEngine.Object.Destroy(pixels); }
        }

        private static int PixelChanges(Color32[] first, Color32[] second)
        {
            int count = 0;
            for (int i = 0; i < first.Length; i++)
                if (Mathf.Abs(first[i].r - second[i].r) + Mathf.Abs(first[i].g - second[i].g)
                    + Mathf.Abs(first[i].b - second[i].b) > 30) count++;
            return count;
        }

        private static void AssertColor(Transform part, Color expected)
        {
            Color actual = part.GetComponent<Renderer>().sharedMaterial.color;
            Assert.That(Mathf.Abs(actual.r - expected.r) + Mathf.Abs(actual.g - expected.g) +
                Mathf.Abs(actual.b - expected.b), Is.LessThan(0.001f), part.name);
        }
    }
}
#endif
