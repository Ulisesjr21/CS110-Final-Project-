using System;
using System.IO;
using NUnit.Framework;

namespace ProjectHorizon.Tests
{
    public class HorizonTests
    {
        string directory;
        [SetUp]
        public void SetUp()
        {
            directory = Path.Combine(Path.GetTempPath(), "HorizonTest-" + Guid.NewGuid());
            Directory.CreateDirectory(directory);
        }
        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(directory)) Directory.Delete(directory, true);
        }

        JsonStore<ProgressData> ProgressStore() => new JsonStore<ProgressData>(
            Path.Combine(directory, "progress.json"), ProgressData.Defaults, d => d.IsValid());
        JsonStore<SettingsData> SettingsStore() => new JsonStore<SettingsData>(
            Path.Combine(directory, "settings.json"), SettingsData.Defaults, d => d.IsValid());

        [Test]
        public void PlayerOneWinsAtTarget()
        {
            var match = new MatchRules(3);
            Assert.AreEqual(RoundOutcome.Player1, match.RecordRound(false, true));
            match.RecordRound(false, true);
            Assert.IsFalse(match.IsComplete);
            match.RecordRound(false, true);
            Assert.IsTrue(match.IsComplete);
            Assert.AreEqual(RoundOutcome.Player1, match.Winner);
            Assert.AreEqual(3, match.Score1);
        }

        [Test]
        public void PlayerTwoWinsOneRoundMatch()
        {
            var match = new MatchRules(1);
            match.RecordRound(true, false);
            Assert.AreEqual(RoundOutcome.Player2, match.Winner);
            Assert.AreEqual(1, match.Score2);
            Assert.AreEqual(RoundOutcome.None, match.RecordRound(true, false));
            Assert.AreEqual(1, match.Score2);
        }

        [Test]
        public void DrawAndNoDeathDoNotChangeScore()
        {
            var match = new MatchRules(3);
            Assert.AreEqual(RoundOutcome.None, match.RecordRound(false, false));
            Assert.AreEqual(RoundOutcome.Draw, match.RecordRound(true, true));
            Assert.AreEqual(0, match.Score1);
            Assert.AreEqual(0, match.Score2);
        }

        [TestCase(0)]
        [TestCase(6)]
        public void RejectInvalidMatchTarget(int target)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new MatchRules(target));
        }

        [Test]
        public void ProgressRoundTripAndOverwrite()
        {
            var store = ProgressStore();
            var progress = ProgressData.Defaults();
            progress.RecordWinner(RoundOutcome.Player1);
            Assert.IsTrue(store.TrySave(progress));
            progress.RecordWinner(RoundOutcome.Player2);
            Assert.IsTrue(store.TrySave(progress));
            var loaded = ProgressStore().Load(out LoadStatus status);
            Assert.AreEqual(LoadStatus.Loaded, status);
            Assert.AreEqual(1, loaded.player1Wins);
            Assert.AreEqual(1, loaded.player2Wins);
        }

        [Test]
        public void MissingProgressStartsAtZero()
        {
            var progress = ProgressStore().Load(out LoadStatus status);
            Assert.AreEqual(LoadStatus.Missing, status);
            Assert.AreEqual(0, progress.player1Wins);
            Assert.AreEqual(0, progress.player2Wins);
        }

        [TestCase("not-json")]
        [TestCase("{\"version\":1,\"player1Wins\":-5,\"player2Wins\":2}")]
        [TestCase("{\"version\":99,\"player1Wins\":2}")]
        public void InvalidProgressRecoversToDefaults(string contents)
        {
            var store = ProgressStore();
            File.WriteAllText(store.FilePath, contents);
            var progress = store.Load(out LoadStatus status);
            Assert.AreEqual(LoadStatus.Invalid, status);
            Assert.AreEqual(0, progress.player1Wins);
            Assert.AreEqual(0, progress.player2Wins);
            // The invalid file is not destroyed merely by reading it.
            Assert.AreEqual(contents, File.ReadAllText(store.FilePath));
        }

        [Test]
        public void SettingsRoundTripDoesNotChangeProgress()
        {
            var progress = ProgressData.Defaults();
            progress.RecordWinner(RoundOutcome.Player1);
            Assert.IsTrue(ProgressStore().TrySave(progress));
            var settings = SettingsData.Defaults();
            settings.CycleRounds();
            settings.ToggleShake();
            Assert.IsTrue(SettingsStore().TrySave(settings));
            var loaded = SettingsStore().Load(out LoadStatus status);
            Assert.AreEqual(LoadStatus.Loaded, status);
            Assert.AreEqual(4, loaded.roundsToWin);
            Assert.IsFalse(loaded.ScreenShakeEnabled);
            Assert.AreEqual(1, ProgressStore().Load(out _).player1Wins);
        }

        [Test]
        public void SettingsWrapAtMaximumAndRejectInvalidValues()
        {
            var store = SettingsStore();
            var settings = SettingsData.Defaults();
            settings.roundsToWin = 5;
            settings.CycleRounds();
            Assert.AreEqual(1, settings.roundsToWin);
            settings.roundsToWin = 6;
            Assert.IsFalse(store.TrySave(settings));
            File.WriteAllText(store.FilePath, "{\"version\":1,\"roundsToWin\":99,\"shakeMode\":1}");
            var recovered = store.Load(out LoadStatus status);
            Assert.AreEqual(LoadStatus.Invalid, status);
            Assert.AreEqual(3, recovered.roundsToWin);
            Assert.IsTrue(recovered.ScreenShakeEnabled);
        }

        [Test]
        public void UnwritableDestinationReturnsFailure()
        {
            string blocker = Path.Combine(directory, "not-a-directory");
            File.WriteAllText(blocker, "file");
            var store = new JsonStore<ProgressData>(Path.Combine(blocker, "progress.json"),
                ProgressData.Defaults, d => d.IsValid());
            Assert.IsFalse(store.TrySave(ProgressData.Defaults()));
        }
    }
}
