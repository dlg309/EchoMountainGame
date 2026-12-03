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
            AssertColor(rig.Find("Front binding"), RiderCustomization.DeckAccents[look.topside]);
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
            Assert.That(store.Look.character, Is.Zero, "Existing saves use the original rider.");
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
                    int expected = model % 3;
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
                        skins[0].BakeMesh(baked);
                        Assert.That(baked.bounds.size.magnitude, Is.LessThan(4f), "The posed skin must stay rider-sized.");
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

        private static void AssertColor(Transform part, Color expected)
        {
            Color actual = part.GetComponent<Renderer>().sharedMaterial.color;
            Assert.That(Mathf.Abs(actual.r - expected.r) + Mathf.Abs(actual.g - expected.g) +
                Mathf.Abs(actual.b - expected.b), Is.LessThan(0.001f), part.name);
        }
    }
}
#endif
