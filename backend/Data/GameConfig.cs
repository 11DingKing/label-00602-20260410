using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TaiXuDaLu.Data
{
    /// <summary>
    /// 游戏配置数据
    /// </summary>
    public class GameConfig
    {
        [JsonPropertyName("scenes")]
        public List<SceneConfig> Scenes { get; set; } = new();

        [JsonPropertyName("enemies")]
        public List<EnemyConfig> Enemies { get; set; } = new();

        [JsonPropertyName("player")]
        public PlayerConfig Player { get; set; } = new();
    }

    /// <summary>
    /// 场景配置
    /// </summary>
    public class SceneConfig
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        [JsonPropertyName("options")]
        public List<SceneOptionConfig> Options { get; set; } = new();
    }

    /// <summary>
    /// 场景选项配置
    /// </summary>
    public class SceneOptionConfig
    {
        [JsonPropertyName("text")]
        public string Text { get; set; } = string.Empty;

        [JsonPropertyName("action")]
        public string Action { get; set; } = string.Empty; // goto:scene_id, battle:enemy_id, buff:attack:10, end

        [JsonPropertyName("message")]
        public string? Message { get; set; }
    }

    /// <summary>
    /// 敌人配置
    /// </summary>
    public class EnemyConfig
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("health")]
        public int Health { get; set; }

        [JsonPropertyName("attack")]
        public int Attack { get; set; }

        [JsonPropertyName("defense")]
        public int Defense { get; set; }
    }

    /// <summary>
    /// 玩家初始配置
    /// </summary>
    public class PlayerConfig
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = "玩家";

        [JsonPropertyName("health")]
        public int Health { get; set; } = 100;

        [JsonPropertyName("attack")]
        public int Attack { get; set; } = 20;

        [JsonPropertyName("defense")]
        public int Defense { get; set; } = 10;
    }

    /// <summary>
    /// 配置加载器
    /// </summary>
    public static class ConfigLoader
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        };

        public static GameConfig Load(string path)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"配置文件不存在: {path}");
            }

            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<GameConfig>(json, JsonOptions) 
                   ?? throw new InvalidOperationException("配置文件解析失败");
        }

        public static GameConfig LoadOrDefault(string path)
        {
            if (File.Exists(path))
            {
                try
                {
                    return Load(path);
                }
                catch
                {
                    // 加载失败时使用默认配置
                }
            }
            return CreateDefaultConfig();
        }

        public static GameConfig CreateDefaultConfig()
        {
            return new GameConfig
            {
                Player = new PlayerConfig
                {
                    Name = "玩家",
                    Health = 100,
                    Attack = 20,
                    Defense = 10
                },
                Enemies = new List<EnemyConfig>
                {
                    new() { Id = "forest_guard", Name = "森林守卫", Health = 50, Attack = 15, Defense = 5 },
                    new() { Id = "temple_boss", Name = "太虚守护者", Health = 150, Attack = 30, Defense = 15 }
                },
                Scenes = new List<SceneConfig>
                {
                    new()
                    {
                        Id = "entrance",
                        Name = "太虚入口",
                        Description = "你站在太虚大路的入口，前方是一条神秘的道路，通往未知的世界。",
                        Options = new List<SceneOptionConfig>
                        {
                            new() { Text = "向前探索", Action = "goto:forest", Message = "你沿着太虚大路向前走去..." },
                            new() { Text = "查看周围", Action = "stay", Message = "你仔细观察四周，发现路边有一块古老的石碑。" },
                            new() { Text = "保存游戏", Action = "save" }
                        }
                    },
                    new()
                    {
                        Id = "forest",
                        Name = "太虚森林",
                        Description = "你进入了一片神秘的太虚森林，树木高耸入云，散发着奇异的光芒。",
                        Options = new List<SceneOptionConfig>
                        {
                            new() { Text = "深入森林", Action = "goto:temple", Message = "你向森林深处走去..." },
                            new() { Text = "寻找宝物", Action = "battle:forest_guard", Message = "你在寻找宝物时遇到了敌人！" },
                            new() { Text = "保存游戏", Action = "save" }
                        }
                    },
                    new()
                    {
                        Id = "temple",
                        Name = "太虚神殿",
                        Description = "你来到了一座宏伟的神殿，殿内散发着强大的太虚之力。",
                        Options = new List<SceneOptionConfig>
                        {
                            new() { Text = "接受试炼", Action = "battle:temple_boss", Message = "你决定接受神殿的试炼！" },
                            new() { Text = "探索神殿", Action = "buff:attack:10,defense:5", Message = "你在神殿中发现了一本古老的秘籍，获得了新的力量！" },
                            new() { Text = "保存游戏", Action = "save" }
                        }
                    },
                    new()
                    {
                        Id = "peak",
                        Name = "太虚之巅",
                        Description = "你登上了太虚之巅，这里是太虚大路的终点，也是新的开始。",
                        Options = new List<SceneOptionConfig>
                        {
                            new() { Text = "保存游戏", Action = "save" },
                            new() { Text = "结束游戏", Action = "end", Message = "恭喜你完成了太虚大路的冒险！" }
                        }
                    }
                }
            };
        }

        public static void SaveDefault(string path)
        {
            var config = CreateDefaultConfig();
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string json = JsonSerializer.Serialize(config, options);
            
            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
            
            File.WriteAllText(path, json);
        }
    }
}
