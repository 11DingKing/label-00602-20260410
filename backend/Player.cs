using System;
using TaiXuDaLu.Data;

namespace TaiXuDaLu
{
    public class Player
    {
        private readonly ILogger? _logger;
        private int _health;
        private int _maxHealth;
        private int _attack;
        private int _defense;
        private int _level;
        private int _experience;
        private int _experienceToNextLevel;
        private int _potionCount;

        public string Name { get; }
        public int PotionHealAmount { get; } = 30;

        public int Health => _health;
        public int MaxHealth => _maxHealth;
        public int Attack => _attack;
        public int Defense => _defense;
        public int Level => _level;
        public int Experience => _experience;
        public int ExperienceToNextLevel => _experienceToNextLevel;
        public int PotionCount => _potionCount;
        public bool IsAlive => _health > 0;

        public Player(string name, int health, int attack, int defense, ILogger? logger = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("玩家名称不能为空", nameof(name));
            if (health <= 0)
                throw new ArgumentException("生命值必须大于0", nameof(health));
            if (attack < 0)
                throw new ArgumentException("攻击力不能为负数", nameof(attack));
            if (defense < 0)
                throw new ArgumentException("防御力不能为负数", nameof(defense));

            _logger = logger;
            Name = name;
            _maxHealth = health;
            _health = health;
            _attack = attack;
            _defense = defense;
            _level = 1;
            _experience = 0;
            _experienceToNextLevel = 100;
            _potionCount = 3;

            _logger?.LogInfo($"创建玩家: {name}, 生命值: {health}, 攻击力: {attack}, 防御力: {defense}, 药水: {_potionCount}");
        }

        public Player(PlayerSaveData saveData, ILogger? logger = null)
        {
            if (saveData == null)
                throw new ArgumentNullException(nameof(saveData));
            if (string.IsNullOrWhiteSpace(saveData.Name))
                throw new ArgumentException("玩家名称不能为空", nameof(saveData.Name));

            _logger = logger;
            Name = saveData.Name;
            _maxHealth = saveData.MaxHealth;
            _health = saveData.Health;
            _attack = saveData.Attack;
            _defense = saveData.Defense;
            _level = saveData.Level;
            _experience = saveData.Experience;
            _experienceToNextLevel = saveData.ExperienceToNextLevel;
            _potionCount = saveData.PotionCount;

            _logger?.LogInfo($"从存档恢复玩家: {saveData.Name}, 等级: {saveData.Level}, 生命值: {saveData.Health}/{saveData.MaxHealth}");
        }

        public PlayerSaveData GetSaveData()
        {
            return new PlayerSaveData
            {
                Name = Name,
                Health = _health,
                MaxHealth = _maxHealth,
                Attack = _attack,
                Defense = _defense,
                Level = _level,
                Experience = _experience,
                ExperienceToNextLevel = _experienceToNextLevel,
                PotionCount = _potionCount
            };
        }

        public void TakeDamage(int damage)
        {
            if (damage < 0)
            {
                _logger?.LogWarning($"尝试造成负数伤害: {damage}，已修正为0");
                damage = 0;
            }

            int actualDamage = Math.Max(1, damage - _defense);
            int previousHealth = _health;
            _health = Math.Max(0, _health - actualDamage);
            
            _logger?.LogDebug($"玩家 {Name} 受到 {actualDamage} 点伤害 (原始伤害: {damage}, 防御: {_defense}), 生命值: {previousHealth} -> {_health}");

            if (_health == 0)
            {
                _logger?.LogWarning($"玩家 {Name} 生命值归零");
            }
        }

        public void Heal(int amount)
        {
            if (amount < 0)
            {
                _logger?.LogWarning($"尝试恢复负数生命值: {amount}，已修正为0");
                amount = 0;
            }

            int previousHealth = _health;
            _health = Math.Min(_maxHealth, _health + amount);
            int actualHeal = _health - previousHealth;
            
            _logger?.LogDebug($"玩家 {Name} 恢复 {actualHeal} 点生命值, 生命值: {previousHealth} -> {_health}/{_maxHealth}");
        }

        /// <summary>
        /// 使用药水恢复生命值
        /// </summary>
        public bool UsePotion()
        {
            if (_potionCount <= 0)
            {
                _logger?.LogWarning($"玩家 {Name} 尝试使用药水但没有药水了");
                return false;
            }

            _potionCount--;
            int previousHealth = _health;
            _health = Math.Min(_maxHealth, _health + PotionHealAmount);
            int actualHeal = _health - previousHealth;
            
            _logger?.LogInfo($"玩家 {Name} 使用药水, 恢复 {actualHeal} 点生命值, 剩余药水: {_potionCount}");
            return true;
        }

        /// <summary>
        /// 添加药水
        /// </summary>
        public void AddPotion(int count = 1)
        {
            if (count > 0)
            {
                _potionCount += count;
                _logger?.LogInfo($"玩家 {Name} 获得 {count} 瓶药水, 当前药水: {_potionCount}");
            }
        }

        /// <summary>
        /// 修改攻击力
        /// </summary>
        public void ModifyAttack(int amount)
        {
            int previousAttack = _attack;
            _attack = Math.Max(0, _attack + amount);
            _logger?.LogDebug($"玩家 {Name} 攻击力变化: {previousAttack} -> {_attack}");
        }

        /// <summary>
        /// 修改防御力
        /// </summary>
        public void ModifyDefense(int amount)
        {
            int previousDefense = _defense;
            _defense = Math.Max(0, _defense + amount);
            _logger?.LogDebug($"玩家 {Name} 防御力变化: {previousDefense} -> {_defense}");
        }

        public void GainExperience(int exp)
        {
            if (exp < 0)
            {
                _logger?.LogWarning($"尝试获得负数经验值: {exp}，已修正为0");
                exp = 0;
            }

            int previousLevel = _level;
            _experience += exp;
            _logger?.LogInfo($"玩家 {Name} 获得 {exp} 点经验值，当前经验: {_experience}/{_experienceToNextLevel}");
            Console.WriteLine($"获得 {exp} 点经验值！");

            while (_experience >= _experienceToNextLevel)
            {
                LevelUp();
            }

            if (_level > previousLevel)
            {
                _logger?.LogInfo($"玩家 {Name} 从 {previousLevel} 级提升到 {_level} 级");
            }
        }

        private void LevelUp()
        {
            int previousLevel = _level;
            _experience -= _experienceToNextLevel;
            _level++;
            _maxHealth += 20;
            _health = _maxHealth;
            _attack += 5;
            _defense += 3;
            _experienceToNextLevel = (int)(_experienceToNextLevel * 1.5);

            _logger?.LogInfo($"玩家 {Name} 升级: {previousLevel} -> {_level}, 新属性 - 生命值: {_maxHealth}, 攻击力: {_attack}, 防御力: {_defense}");

            Console.WriteLine();
            Console.WriteLine("╔════════════════════════════════════╗");
            Console.WriteLine($"║         等级提升到 {_level} 级！        ║");
            Console.WriteLine("╚════════════════════════════════════╝");
            Console.WriteLine($"生命值: {_maxHealth}");
            Console.WriteLine($"攻击力: {_attack}");
            Console.WriteLine($"防御力: {_defense}");
            Console.WriteLine();
        }
    }
}
