using System;
using System.IO;
using UnityEngine;

namespace ChickenShooter
{
    // Reads and writes the save file in Application.persistentDataPath.
    public static class SaveSystem
    {
        // Tests use another name so they never touch a real save.
        public static string FileName { get; set; } = "savegame.json";

        public static string FilePath => Path.Combine(Application.persistentDataPath, FileName);

        public static void Write(SaveData data)
        {
            try
            {
                // Written next to the real file first, so a crash cannot leave half a save behind.
                string temporary = FilePath + ".tmp";
                File.WriteAllText(temporary, JsonUtility.ToJson(data, true));
                if (File.Exists(FilePath)) File.Replace(temporary, FilePath, null);
                else File.Move(temporary, FilePath);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                Debug.LogWarning($"Could not save the game: {e.Message}");
            }
        }

        // False when there is no save or the file cannot be understood.
        public static bool TryRead(out SaveData data)
        {
            data = null;
            if (!File.Exists(FilePath)) return false;

            try
            {
                data = JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath));
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is ArgumentException)
            {
                Debug.LogWarning($"Ignoring an unreadable save: {e.Message}");
                return false;
            }

            return data != null && data.levelIndex >= 1 && data.roundIndex >= 1 && data.lives >= 1;
        }

        public static void Delete()
        {
            if (File.Exists(FilePath)) File.Delete(FilePath);
        }
    }
}
