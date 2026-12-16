using UnityEngine;

namespace Main.Games.Domino
{
    public static class DominoSettings
    {
        private const string MODE_KEY = "domino.mode";
        private const string TARGET_KEY = "domino.target";
        private const string BOTS_KEY = "domino.bots";
        private const string LEVEL_KEY = "domino.level";

        private static readonly int[] TARGETS = { 100, 200, 500 };

        public static int ModeIndex
        {
            get => PlayerPrefs.GetInt(MODE_KEY, 0);
            set => Save(MODE_KEY, value);
        }

        public static int TargetIndex
        {
            get => PlayerPrefs.GetInt(TARGET_KEY, 0);
            set => Save(TARGET_KEY, value);
        }

        public static int BotsIndex
        {
            get => PlayerPrefs.GetInt(BOTS_KEY, 0);
            set => Save(BOTS_KEY, value);
        }

        public static int LevelIndex
        {
            get => PlayerPrefs.GetInt(LEVEL_KEY, 0);
            set => Save(LEVEL_KEY, value);
        }

        public static DominoMode Mode => (DominoMode)Mathf.Clamp(ModeIndex, 0, 2);
        public static int Target => TARGETS[Mathf.Clamp(TargetIndex, 0, TARGETS.Length - 1)];
        public static int Bots => Mathf.Clamp(BotsIndex, 0, 2) + 1;
        public static BotLevel Level => (BotLevel)Mathf.Clamp(LevelIndex, 0, 3);

        private static void Save(string key, int value)
        {
            PlayerPrefs.SetInt(key, value);
            PlayerPrefs.Save();
        }
    }
}
