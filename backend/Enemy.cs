using System;

namespace TaiXuDaLu
{
    public class Enemy
    {
        private readonly ILogger? _logger;
        private int _health;
        private readonly int _maxHealth;
        private readonly int _attack;
        private readonly int _defense;
        private readonly int _experienceReward;

        public string Name { get; }
        public int Health => _health;
        public int MaxHealth => _maxHealth;
        public int Attack => _attack;
        public int Defense => _defense;
        public int ExperienceReward => _experienceReward;
        public bool IsAlive => _health > 0;

        public Enemy(string name, int health, int attack, int defense, ILogger? logger = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("敌人名称不能为空", nameof(name));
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
            _experienceReward = health / 2;

            _logger?.LogInfo($"创建敌人: {name}, 生命值: {health}, 攻击力: {attack}, 防御力: {defense}, 经验奖励: {_experienceReward}");
        }

        public void TakeDamage(int damage)
        {
            if (damage < 0)
            {
                _logger?.LogWarning($"尝试对敌人造成负数伤害: {damage}，已修正为0");
                damage = 0;
            }

            int actualDamage = Math.Max(1, damage - _defense);
            int previousHealth = _health;
            _health = Math.Max(0, _health - actualDamage);

            _logger?.LogDebug($"敌人 {Name} 受到 {actualDamage} 点伤害 (原始伤害: {damage}, 防御: {_defense}), 生命值: {previousHealth} -> {_health}");

            if (_health == 0)
            {
                _logger?.LogInfo($"敌人 {Name} 被击败");
            }
        }
    }
}
