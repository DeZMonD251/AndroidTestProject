using System;
using System.IO;
using UnityEngine;

namespace Main.Games
{
    public static class GameSaveStorage
    {
        private const string EXTENSION = ".json";

        public static bool Exists(string id) => File.Exists(PathOf(id));

        public static void Save<T>(string id, T data)
        {
            try
            {
                File.WriteAllText(PathOf(id), JsonUtility.ToJson(data));
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }

        public static bool TryLoad<T>(string id, out T data)
        {
            data = default;
            string path = PathOf(id);
            if (!File.Exists(path))
                return false;
            try
            {
                data = JsonUtility.FromJson<T>(File.ReadAllText(path));
                return data != null;
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                return false;
            }
        }

        public static void Delete(string id)
        {
            string path = PathOf(id);
            if (File.Exists(path))
                File.Delete(path);
        }

        private static string PathOf(string id) => Path.Combine(Application.persistentDataPath, id + EXTENSION);
    }
}
