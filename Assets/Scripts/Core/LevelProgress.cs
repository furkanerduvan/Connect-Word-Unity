using UnityEngine;

namespace ConnectWord
{
    /// <summary>Remembers the current level between sessions.</summary>
    public static class LevelProgress
    {
        private const string LevelKey = "CurrentLevel";

        public static int Load(int levelCount) => Mathf.Clamp(PlayerPrefs.GetInt(LevelKey, 0), 0, levelCount - 1);

        public static void Save(int levelIndex)
        {
            PlayerPrefs.SetInt(LevelKey, levelIndex);
            PlayerPrefs.Save();
        }
    }
}
