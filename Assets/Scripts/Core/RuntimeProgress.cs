using UnityEngine;

namespace Platformer2D
{
    public static class RuntimeProgress
    {
        private const string SelectedLevelKey = "Platformer.SelectedLevel";
        private const string UnlockedLevelKey = "Platformer.UnlockedLevel";
        private const string BestTimePrefix = "Platformer.BestTime.Level.";

        public const int MinLevel = 1;
        public const int MaxLevel = 3;

        public static int SelectedLevel
        {
            get
            {
                return Mathf.Clamp(PlayerPrefs.GetInt(SelectedLevelKey, MinLevel), MinLevel, MaxLevel);
            }
        }

        public static void SetSelectedLevel(int level)
        {
            int safeLevel = Mathf.Clamp(level, MinLevel, MaxLevel);
            PlayerPrefs.SetInt(SelectedLevelKey, safeLevel);
            PlayerPrefs.Save();
        }

        public static int GetUnlockedLevel()
        {
            return Mathf.Clamp(PlayerPrefs.GetInt(UnlockedLevelKey, MinLevel), MinLevel, MaxLevel);
        }

        public static bool IsLevelUnlocked(int level)
        {
            int safeLevel = Mathf.Clamp(level, MinLevel, MaxLevel);
            return safeLevel <= GetUnlockedLevel();
        }

        public static void MarkLevelCompleted(int level)
        {
            int safeLevel = Mathf.Clamp(level, MinLevel, MaxLevel);
            int unlocked = Mathf.Clamp(safeLevel + 1, MinLevel, MaxLevel);
            int currentUnlocked = GetUnlockedLevel();

            if (unlocked > currentUnlocked)
            {
                PlayerPrefs.SetInt(UnlockedLevelKey, unlocked);
                PlayerPrefs.Save();
            }
        }

        public static string GetBestTimeKey(int level)
        {
            int safeLevel = Mathf.Clamp(level, MinLevel, MaxLevel);
            return BestTimePrefix + safeLevel;
        }

        public static void ClearAllProgress()
        {
            PlayerPrefs.SetInt(SelectedLevelKey, MinLevel);
            PlayerPrefs.SetInt(UnlockedLevelKey, MinLevel);

            for (int level = MinLevel; level <= MaxLevel; level++)
            {
                PlayerPrefs.DeleteKey(GetBestTimeKey(level));
            }

            PlayerPrefs.Save();
        }
    }
}
