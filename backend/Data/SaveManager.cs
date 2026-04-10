using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TaiXuDaLu.Data
{
    public static class SaveManager
    {
        private const string SaveDirectory = "saves";
        private const string SaveFileName = "savegame.json";

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true,
            WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public static string SavePath => Path.Combine(SaveDirectory, SaveFileName);

        public static bool SaveExists()
        {
            return File.Exists(SavePath);
        }

        public static void Save(SaveData data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            data.SaveTime = DateTime.Now;

            if (!Directory.Exists(SaveDirectory))
            {
                Directory.CreateDirectory(SaveDirectory);
            }

            string json = JsonSerializer.Serialize(data, JsonOptions);
            File.WriteAllText(SavePath, json);
        }

        public static SaveData? Load()
        {
            if (!SaveExists())
                return null;

            try
            {
                string json = File.ReadAllText(SavePath);
                return JsonSerializer.Deserialize<SaveData>(json, JsonOptions);
            }
            catch
            {
                return null;
            }
        }

        public static void DeleteSave()
        {
            if (SaveExists())
            {
                File.Delete(SavePath);
            }
        }

        public static DateTime? GetSaveTime()
        {
            if (!SaveExists())
                return null;

            var saveData = Load();
            return saveData?.SaveTime;
        }
    }
}
