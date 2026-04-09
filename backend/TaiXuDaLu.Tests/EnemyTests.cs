using Xunit;
using TaiXuDaLu;

namespace TaiXuDaLu.Tests
{
    public class EnemyTests
    {
        [Fact]
        public void Enemy_Constructor_ValidParameters_CreatesEnemy()
        {
            // Arrange & Act
            var logger = new TestLogger();
            var enemy = new Enemy("测试敌人", 50, 15, 5, logger);

            // Assert
            Assert.Equal("测试敌人", enemy.Name);
            Assert.Equal(50, enemy.MaxHealth);
            Assert.Equal(50, enemy.Health);
            Assert.Equal(15, enemy.Attack);
            Assert.Equal(5, enemy.Defense);
            Assert.True(enemy.IsAlive);
            Assert.True(enemy.ExperienceReward > 0);
        }

        [Fact]
        public void Enemy_Constructor_EmptyName_ThrowsException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentException>(() => new Enemy("", 50, 15, 5));
            Assert.Throws<ArgumentException>(() => new Enemy(null, 50, 15, 5));
            Assert.Throws<ArgumentException>(() => new Enemy("   ", 50, 15, 5));
        }

        [Fact]
        public void Enemy_Constructor_InvalidHealth_ThrowsException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentException>(() => new Enemy("敌人", 0, 15, 5));
            Assert.Throws<ArgumentException>(() => new Enemy("敌人", -10, 15, 5));
        }

        [Fact]
        public void Enemy_Constructor_NegativeAttack_ThrowsException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentException>(() => new Enemy("敌人", 50, -5, 5));
        }

        [Fact]
        public void Enemy_Constructor_NegativeDefense_ThrowsException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentException>(() => new Enemy("敌人", 50, 15, -5));
        }

        [Fact]
        public void Enemy_ExperienceReward_IsCalculatedCorrectly()
        {
            // Arrange & Act
            var enemy1 = new Enemy("敌人1", 100, 15, 5);
            var enemy2 = new Enemy("敌人2", 50, 15, 5);

            // Assert
            Assert.Equal(50, enemy1.ExperienceReward); // 100 / 2
            Assert.Equal(25, enemy2.ExperienceReward); // 50 / 2
        }

        [Fact]
        public void Enemy_TakeDamage_ReducesHealth()
        {
            // Arrange
            var enemy = new Enemy("测试敌人", 50, 15, 5);

            // Act
            enemy.TakeDamage(20);

            // Assert
            Assert.Equal(35, enemy.Health); // 50 - (20 - 5) = 35
            Assert.True(enemy.IsAlive);
        }

        [Fact]
        public void Enemy_TakeDamage_WithHighDefense_DealsMinimumDamage()
        {
            // Arrange
            var enemy = new Enemy("测试敌人", 50, 15, 50);

            // Act
            enemy.TakeDamage(30);

            // Assert
            Assert.Equal(49, enemy.Health); // 至少造成1点伤害
        }

        [Fact]
        public void Enemy_TakeDamage_KillsEnemy()
        {
            // Arrange
            var enemy = new Enemy("测试敌人", 50, 15, 5);

            // Act
            enemy.TakeDamage(100);

            // Assert
            Assert.Equal(0, enemy.Health);
            Assert.False(enemy.IsAlive);
        }

        [Fact]
        public void Enemy_TakeDamage_NegativeDamage_LogsWarning()
        {
            // Arrange
            var logger = new TestLogger();
            var enemy = new Enemy("测试敌人", 50, 15, 5, logger);

            // Act
            enemy.TakeDamage(-10);

            // Assert
            Assert.True(logger.HasLog(LogLevel.Warning, "负数伤害"));
        }

        [Fact]
        public void Enemy_IsAlive_ReturnsTrue_WhenHealthGreaterThanZero()
        {
            // Arrange
            var enemy = new Enemy("测试敌人", 50, 15, 5);

            // Act
            enemy.TakeDamage(30);

            // Assert
            Assert.True(enemy.IsAlive);
        }

        [Fact]
        public void Enemy_IsAlive_ReturnsFalse_WhenHealthIsZero()
        {
            // Arrange
            var enemy = new Enemy("测试敌人", 50, 15, 5);

            // Act - 需要足够伤害来击杀敌人（考虑防御减伤）
            enemy.TakeDamage(60); // 实际伤害 = max(1, 60-5) = 55，足以击杀

            // Assert
            Assert.False(enemy.IsAlive);
        }
    }
}
