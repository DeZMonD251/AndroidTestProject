using UnityEngine;

namespace Main.App
{
    public static class AppSettings
    {
        private const string SOUND_KEY = "app.sound";

        public static bool SoundOn
        {
            get => PlayerPrefs.GetInt(SOUND_KEY, 1) == 1;
            set
            {
                PlayerPrefs.SetInt(SOUND_KEY, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }
    }
}
