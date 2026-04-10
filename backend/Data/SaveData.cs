using System;
using System.Text.Json.Serialization;

namespace TaiXuDaLu.Data
{
    public class SaveData
    {
        [JsonPropertyName("saveTime")]
        public DateTime SaveTime { get; set; }

        [JsonPropertyName("currentSceneId")]
        public string CurrentSceneId { get; set; } = string.Empty;

        [JsonPropertyName("player")]
        public PlayerSaveData Player { get; set; } = new();
    }

    public class PlayerSaveData
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("health")]
        public int Health { get; set; }

        [JsonPropertyName("maxHealth")]
        public int MaxHealth { get; set; }

        [JsonPropertyName("attack")]
        public int Attack { get; set; }

        [JsonPropertyName("defense")]
        public int Defense { get; set; }

        [JsonPropertyName("level")]
        public int Level { get; set; }

        [JsonPropertyName("experience")]
        public int Experience { get; set; }

        [JsonPropertyName("experienceToNextLevel")]
        public int ExperienceToNextLevel { get; set; }

        [JsonPropertyName("potionCount")]
        public int PotionCount { get; set; }
    }
}
