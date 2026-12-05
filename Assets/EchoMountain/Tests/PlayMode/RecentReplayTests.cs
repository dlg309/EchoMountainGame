using System.Collections;
using EchoMountain.Riding;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace EchoMountain.Tests
{
    public sealed class RecentReplayTests
    {
        [Test]
        public void MultipleRotationsBankAndReset()
        {
            var score = new TrickScore();
            score.SampleAir(0f, BoardGrab.None, 0.1f);
            typeof(TrickScore).GetMethod("SampleFlip", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(score, new object[] { 730f });
            for (int i = 1; i <= 8; i++) score.SampleAir(i * 90f, BoardGrab.None, 0.1f);
            score.Land(720f, LandingOutcome.Clean);
            Assert.That(score.Points, Is.GreaterThanOrEqualTo(1320));
            Assert.That(score.Feedback, Does.Contain("2x Frontflip"));
            Assert.That(score.FlipRotation, Is.Zero);
            Assert.That(score.Rotation, Is.Zero);
        }
        [UnityTest]
        public IEnumerator DropInsKeepIndependentRecentRunsAndReplayExitsCleanly()
        {
            yield return SceneManager.LoadSceneAsync(FreeRoamMap.ScenePath);
            yield return null;
            var run = Object.FindFirstObjectByType<MountainRun>();
            for (int i = 0; i < 45; i++) yield return new WaitForFixedUpdate();
            run.MoveToDropIn(1);
            Assert.That(run.HasRecentRun(0));
            for (int i = 0; i < 45; i++) yield return new WaitForFixedUpdate();
            run.ShowStart();
            Assert.That(run.HasRecentRun(1));
            Assert.That(run.HasRecentRun(0));
            run.StartReplay();
            Assert.That(run.Phase, Is.EqualTo(MountainPhase.Replay));
            Assert.That(run.GetComponent<Rigidbody>().isKinematic);
            Assert.That(run.GetComponent<LabRider>().enabled, Is.False);
            run.Replay.Scrub(run.Replay.Clip.Duration * 0.5f);
            Assert.That(run.Replay.Clip.Sample(0f).dropInId, Is.EqualTo(1));
            run.EndReplay();
            Assert.That(run.Phase, Is.EqualTo(MountainPhase.Riding));
            Assert.That(run.GetComponent<Rigidbody>().linearVelocity.sqrMagnitude, Is.LessThan(0.001f));
            Assert.That(run.Tricks.PendingPoints, Is.Zero);
            Time.timeScale = 1f;
            var scene = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("Replay cleanup"));
            yield return SceneManager.UnloadSceneAsync(scene);
        }
    }
}
