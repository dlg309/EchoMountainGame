using System.Collections;
using System.Reflection;
using EchoMountain.Riding;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace EchoMountain.Tests
{
    public sealed class SessionPracticeTests
    {
        [Test]
        public void LiveCombinationAndLandingFeedbackResetCleanly()
        {
            var score = new TrickScore();
            for (int i = 0; i <= 8; i++) score.SampleAir(i * 90f, BoardGrab.Melon, 0.1f);
            typeof(TrickScore).GetMethod("SampleFlip", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(score, new object[] { -730f });
            Assert.That(score.LiveName, Does.Contain("Double Backflip + 720"));
            Assert.That(score.AirTime, Is.GreaterThan(0.8f));
            Assert.That(score.PendingPoints, Is.GreaterThan(1300));
            score.Land(720f, LandingOutcome.Clean);
            Assert.That(score.Feedback, Does.Contain("Banked"));
            Assert.That(score.PendingPoints, Is.Zero);
            Assert.That(score.AirTime, Is.Zero);
            score.SampleAir(0f, BoardGrab.None, 0.2f);
            score.Land(0f, LandingOutcome.Bail);
            Assert.That(score.Feedback, Does.Contain("Bailed"));
            Assert.That(score.PendingPoints, Is.Zero);
            Assert.That(score.AirTime, Is.Zero);
        }

        [UnityTest]
        public IEnumerator MarkerRetryRestoresPoseAndClearsMotionAndSwitchClearsMarker()
        {
            yield return SceneManager.LoadSceneAsync(FreeRoamMap.ScenePath);
            yield return null;
            var run = Object.FindFirstObjectByType<MountainRun>();
            var marker = run.GetComponent<SessionMarker>();
            var body = run.GetComponent<Rigidbody>();
            try
            {
                for (int i = 0; i < 35; i++) yield return new WaitForFixedUpdate();
                Assert.That(marker.Place(), Is.True);
                Vector3 start = marker.Position; Quaternion heading = marker.Rotation;
                body.position += new Vector3(4f, 3f, 10f);
                body.linearVelocity = Vector3.forward * 20f;
                body.angularVelocity = Vector3.one * 5f;
                Assert.That(marker.Retry(), Is.True);
                Assert.That(Vector3.Distance(body.position, start), Is.LessThan(0.001f));
                Assert.That(Quaternion.Angle(body.rotation, heading), Is.LessThan(0.01f));
                Assert.That(body.linearVelocity.sqrMagnitude, Is.LessThan(0.001f));
                Assert.That(body.angularVelocity.sqrMagnitude, Is.LessThan(0.001f));
                Assert.That(run.Tricks.PendingPoints, Is.Zero);
                Assert.That(run.Tricks.AirTime, Is.Zero);
                Assert.That(marker.HasMarker);
                run.MoveToDropIn(1);
                Assert.That(marker.HasMarker, Is.False);
                Assert.That(marker.Retry(), Is.False);
                run.ShowStart();
                Assert.That(marker.Place(), Is.False);
            }
            finally { Time.timeScale = 1f; }
            var scene = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("Practice cleanup"));
            yield return SceneManager.UnloadSceneAsync(scene);
        }
    }
}
