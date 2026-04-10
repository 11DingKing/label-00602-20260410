using System;
using System.Collections.Generic;
using System.Linq;
using TaiXuDaLu.Data;

namespace TaiXuDaLu
{
    public class Game
    {
        private const string DefaultConfigPath = "gameconfig.json";
        
        private readonly Player _player;
        private readonly Dictionary<string, Scene> _scenes;
        private readonly Dictionary<string, EnemyConfig> _enemies;
        private readonly ILogger? _logger;
        private Scene _currentScene;
        private bool _isRunning;
        private string _currentSceneId;

        public Game(ILogger? logger = null) : this(DefaultConfigPath, logger)
        {
        }

        public Game(string configPath, ILogger? logger = null)
        {
            _logger = logger ?? new ConsoleLogger();
            _logger?.LogInfo("初始化游戏: 太虚大路");

            var config = ConfigLoader.LoadOrDefault(configPath);
            
            _player = new Player(
                config.Player.Name,
                config.Player.Health,
                config.Player.Attack,
                config.Player.Defense,
                _logger
            );

            _enemies = config.Enemies.ToDictionary(e => e.Id);

            _scenes = new Dictionary<string, Scene>();
            InitializeScenesFromConfig(config);

            var firstSceneId = config.Scenes.FirstOrDefault()?.Id ?? "entrance";
            _currentScene = _scenes.GetValueOrDefault(firstSceneId) ?? _scenes.Values.First();
            _currentSceneId = firstSceneId;
            _isRunning = true;

            _logger?.LogInfo("游戏初始化完成");
        }

        private Game(SaveData saveData, string configPath, ILogger? logger = null)
        {
            _logger = logger ?? new ConsoleLogger();
            _logger?.LogInfo("从存档加载游戏: 太虚大路");

            var config = ConfigLoader.LoadOrDefault(configPath);
            
            _player = new Player(saveData.Player, _logger);

            _enemies = config.Enemies.ToDictionary(e => e.Id);

            _scenes = new Dictionary<string, Scene>();
            InitializeScenesFromConfig(config);

            _currentSceneId = saveData.CurrentSceneId;
            _currentScene = _scenes.GetValueOrDefault(_currentSceneId) ?? _scenes.Values.First();
            _isRunning = true;

            _logger?.LogInfo($"游戏从存档加载完成，当前场景: {_currentScene.Name}");
        }

        public static Game? LoadFromSave(string configPath, ILogger? logger = null)
        {
            var saveData = SaveManager.Load();
            if (saveData == null)
                return null;

            return new Game(saveData, configPath, logger);
        }

        private void InitializeScenesFromConfig(GameConfig config)
        {
            _logger?.LogInfo("从配置文件初始化游戏场景");

            foreach (var sceneConfig in config.Scenes)
            {
                var scene = new Scene(sceneConfig.Name, sceneConfig.Description, _logger);
                _scenes[sceneConfig.Id] = scene;
            }

            foreach (var sceneConfig in config.Scenes)
            {
                var scene = _scenes[sceneConfig.Id];
                foreach (var optionConfig in sceneConfig.Options)
                {
                    var capturedSceneId = sceneConfig.Id;
                    scene.AddOption(optionConfig.Text, () => ProcessAction(optionConfig, capturedSceneId));
                }
            }

            _logger?.LogInfo($"场景初始化完成，共创建 {_scenes.Count} 个场景");
        }

        private Scene? ProcessAction(SceneOptionConfig option, string currentSceneId)
        {
            var action = option.Action;
            
            if (!string.IsNullOrEmpty(option.Message))
            {
                Console.WriteLine(option.Message);
            }

            if (action.StartsWith("goto:"))
            {
                var targetId = action.Substring(5);
                _logger?.LogInfo($"玩家选择前往: {targetId}");
                _currentSceneId = targetId;
                return _scenes.GetValueOrDefault(targetId) ?? _currentScene;
            }
            else if (action.StartsWith("battle:"))
            {
                var enemyId = action.Substring(7);
                _logger?.LogInfo($"玩家触发战斗: {enemyId}");
                
                if (_enemies.TryGetValue(enemyId, out var enemyConfig))
                {
                    var enemy = new Enemy(enemyConfig.Name, enemyConfig.Health, enemyConfig.Attack, enemyConfig.Defense, _logger);
                    var nextSceneId = GetNextSceneId(currentSceneId);
                    var result = StartBattle(enemy);
                    if (result)
                    {
                        _currentSceneId = nextSceneId;
                        return _scenes.GetValueOrDefault(nextSceneId);
                    }
                    return null;
                }
                return _currentScene;
            }
            else if (action.StartsWith("buff:"))
            {
                var buffs = action.Substring(5).Split(',');
                foreach (var buff in buffs)
                {
                    var parts = buff.Split(':');
                    if (parts.Length == 2 && int.TryParse(parts[1], out var value))
                    {
                        ApplyBuff(parts[0], value);
                    }
                }
                return _currentScene;
            }
            else if (action == "save")
            {
                SaveGame();
                return _currentScene;
            }
            else if (action == "stay")
            {
                _logger?.LogInfo("玩家选择留在当前场景");
                return _currentScene;
            }
            else if (action == "end")
            {
                _logger?.LogInfo("玩家选择结束游戏");
                _isRunning = false;
                return null;
            }

            return _currentScene;
        }

        private void SaveGame()
        {
            try
            {
                var saveData = new SaveData
                {
                    CurrentSceneId = _currentSceneId,
                    Player = _player.GetSaveData()
                };

                SaveManager.Save(saveData);
                _logger?.LogInfo($"游戏已保存到: {SaveManager.SavePath}");
                Console.WriteLine();
                Console.WriteLine("╔════════════════════════════════════╗");
                Console.WriteLine("║           游戏已保存！              ║");
                Console.WriteLine("╚════════════════════════════════════╝");
                Console.WriteLine($"保存时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                Console.WriteLine($"当前场景: {_currentScene.Name}");
                Console.WriteLine($"角色等级: {_player.Level}");
            }
            catch (Exception ex)
            {
                _logger?.LogError($"保存游戏失败: {ex.Message}");
                Console.WriteLine($"保存失败: {ex.Message}");
            }
        }

        private void ApplyBuff(string stat, int value)
        {
            switch (stat.ToLower())
            {
                case "attack":
                    _player.ModifyAttack(value);
                    _logger?.LogInfo($"玩家攻击力提升: +{value}，当前攻击力: {_player.Attack}");
                    Console.WriteLine($"你的攻击力提升了 {value} 点！当前攻击力: {_player.Attack}");
                    break;
                case "defense":
                    _player.ModifyDefense(value);
                    _logger?.LogInfo($"玩家防御力提升: +{value}，当前防御力: {_player.Defense}");
                    Console.WriteLine($"你的防御力提升了 {value} 点！当前防御力: {_player.Defense}");
                    break;
                case "health":
                    _player.Heal(value);
                    _logger?.LogInfo($"玩家生命值恢复: +{value}，当前生命值: {_player.Health}");
                    Console.WriteLine($"你恢复了 {value} 点生命值！当前生命值: {_player.Health}");
                    break;
                case "potion":
                    _player.AddPotion(value);
                    Console.WriteLine($"你获得了 {value} 瓶药水！当前药水: {_player.PotionCount}");
                    break;
            }
        }

        private string GetNextSceneId(string currentId)
        {
            var sceneIds = _scenes.Keys.ToList();
            var currentIndex = sceneIds.IndexOf(currentId);
            return currentIndex >= 0 && currentIndex < sceneIds.Count - 1 
                ? sceneIds[currentIndex + 1] 
                : currentId;
        }

        public void Start()
        {
            _logger?.LogInfo("游戏开始");
            Console.WriteLine("╔════════════════════════════════════╗");
            Console.WriteLine("║        欢迎来到太虚大路          ║");
            Console.WriteLine("╚════════════════════════════════════╝");
            Console.WriteLine();

            while (_isRunning)
            {
                _logger?.LogDebug($"当前场景: {_currentScene.Name}");
                DisplayStatus();
                Console.WriteLine();
                _currentScene.Display();
                Console.WriteLine();

                try
                {
                    var nextScene = _currentScene.ProcessChoice();
                    if (nextScene != null)
                    {
                        _logger?.LogInfo($"场景切换: {_currentScene.Name} -> {nextScene.Name}");
                        _currentScene = nextScene;
                    }
                    else if (_isRunning)
                    {
                        _logger?.LogInfo("玩家选择退出游戏或游戏结束");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    _logger?.LogError($"处理场景选择时发生错误: {ex.Message}");
                    Console.WriteLine($"发生错误: {ex.Message}");
                }

                Console.WriteLine();
                Console.WriteLine("按任意键继续...");
                Console.ReadKey();
                Console.Clear();
            }

            _logger?.LogInfo("游戏结束");
            Console.WriteLine("感谢游玩太虚大路！");
        }

        private void DisplayStatus()
        {
            Console.WriteLine($"════════════════════════════════════");
            Console.WriteLine($"角色: {_player.Name}");
            Console.WriteLine($"等级: {_player.Level}");
            Console.WriteLine($"经验: {_player.Experience}/{_player.ExperienceToNextLevel}");
            Console.WriteLine($"生命值: {_player.Health}/{_player.MaxHealth}");
            Console.WriteLine($"攻击力: {_player.Attack}");
            Console.WriteLine($"防御力: {_player.Defense}");
            Console.WriteLine($"药水: {_player.PotionCount}");
            Console.WriteLine($"════════════════════════════════════");
        }

        private bool StartBattle(Enemy enemy)
        {
            _logger?.LogInfo($"遭遇敌人: {enemy.Name}");
            Console.Clear();
            Console.WriteLine($"════════════════════════════════════");
            Console.WriteLine($"遭遇敌人: {enemy.Name}");
            Console.WriteLine($"════════════════════════════════════");
            Console.WriteLine();

            try
            {
                BattleSystem battle = new BattleSystem(_player, enemy, _logger);
                bool victory = battle.Start();

                if (victory)
                {
                    _logger?.LogInfo($"玩家击败敌人: {enemy.Name}，获得 {enemy.ExperienceReward} 点经验值");
                    Console.WriteLine($"你击败了 {enemy.Name}！");
                    _player.GainExperience(enemy.ExperienceReward);
                    return true;
                }
                else
                {
                    _logger?.LogWarning("玩家被击败，游戏结束");
                    Console.WriteLine("你被击败了...游戏结束。");
                    _isRunning = false;
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError($"战斗过程中发生错误: {ex.Message}\n{ex.StackTrace}");
                Console.WriteLine($"战斗过程中发生错误: {ex.Message}");
                return false;
            }
        }
    }
}
