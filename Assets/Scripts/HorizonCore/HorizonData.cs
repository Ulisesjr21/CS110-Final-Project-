using System;
using System.IO;
using UnityEngine;

namespace ProjectHorizon
{
    [Serializable]
    public sealed class ProgressData
    {
        public int version;
        public int player1Wins;
        public int player2Wins;

        public static ProgressData Defaults() => new ProgressData { version = 1 };
        public bool IsValid() => version == 1 && player1Wins >= 0 && player2Wins >= 0;
        public void RecordWinner(RoundOutcome winner)
        {
            if (winner == RoundOutcome.Player1 && player1Wins < int.MaxValue) player1Wins++;
            if (winner == RoundOutcome.Player2 && player2Wins < int.MaxValue) player2Wins++;
        }
    }

    [Serializable]
    public sealed class SettingsData
    {
        public int version;
        public int roundsToWin;
        // 1=enabled, 2=disabled; zero means missing/invalid in a file.
        public int shakeMode;
        public bool ScreenShakeEnabled => shakeMode == 1;

        public static SettingsData Defaults() =>
            new SettingsData { version = 1, roundsToWin = 3, shakeMode = 1 };

        public bool IsValid() => version == 1 && roundsToWin >= 1 && roundsToWin <= 5 &&
            (shakeMode == 1 || shakeMode == 2);

        public void CycleRounds() => roundsToWin = roundsToWin >= 5 ? 1 : roundsToWin + 1;
        public void ToggleShake() => shakeMode = ScreenShakeEnabled ? 2 : 1;
    }

    public enum LoadStatus { Loaded, Missing, Invalid }

    // Both stores share the same file-handling code but keep different data files.
    public sealed class JsonStore<T> where T : class
    {
        public string FilePath { get; }
        readonly Func<T> defaults;
        readonly Func<T, bool> isValid;
        public JsonStore(string path, Func<T> defaults, Func<T, bool> isValid)
        {
            FilePath = path;
            this.defaults = defaults;
            this.isValid = isValid;
        }

        public T Load(out LoadStatus status)
        {
            try
            {
                if (!File.Exists(FilePath))
                {
                    status = LoadStatus.Missing;
                    return defaults();
                }
                T data = JsonUtility.FromJson<T>(File.ReadAllText(FilePath));
                if (data == null || !isValid(data))
                {
                    status = LoadStatus.Invalid;
                    return defaults();
                }
                status = LoadStatus.Loaded;
                return data;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                                       ex is ArgumentException || ex is System.Security.SecurityException)
            {
                status = LoadStatus.Invalid;
                return defaults();
            }
        }

        public bool TrySave(T data)
        {
            if (data == null || !isValid(data)) return false;
            string temp = FilePath + ".tmp";
            try
            {
                string folder = Path.GetDirectoryName(FilePath);
                if (!string.IsNullOrEmpty(folder)) Directory.CreateDirectory(folder);
                File.WriteAllText(temp, JsonUtility.ToJson(data, true));
                // Replace only after the new file is fully written.
                if (File.Exists(FilePath)) File.Replace(temp, FilePath, null);
                else File.Move(temp, FilePath);
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                                       ex is ArgumentException || ex is NotSupportedException ||
                                       ex is System.Security.SecurityException)
            {
                return false;
            }
            finally
            {
                try { if (File.Exists(temp)) File.Delete(temp); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }
    }
}
