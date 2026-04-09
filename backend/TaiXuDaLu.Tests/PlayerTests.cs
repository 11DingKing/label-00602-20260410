using Xunit;
using TaiXuDaLu;

namespace TaiXuDaLu.Tests
{
    public class PlayerTests
    {
        [Fact]
        public void Player_Constructor_ValidParameters_CreatesPlayer()
        {
            // Arrange & Act
            var logger = new TestLogger();
            var player = new Player("测试玩家", 100, 20, 10, logger);

            // Assert
            Assert.Equal("测试玩家", player.Name);
            Assert.Equal(100, player.MaxHealth);
            Assert.Equal(100, player.Health);
            Assert.Equal(20, player.Attack);
            Assert.Equal(10, player.Defense);
            Assert.Equal(1, player.Level);
            Assert.Equal(0, player.Experience);
            Assert.True(player.IsAlive);
        }

        [Fact]
        public void Player_Constructor_EmptyName_ThrowsException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentException>(() => new Player("", 100, 20, 10));
            Assert.Throws<ArgumentException>(() => new Player(null, 100, 20, 10));
            Assert.Throws<ArgumentException>(() => new Player("   ", 100, 20, 10));
        }

        [Fact]
        public void Player_Constructor_InvalidHealth_ThrowsException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentException>(() => new Player("玩家", 0, 20, 10));
            Assert.Throws<ArgumentException>(() => new Player("玩家", -10, 20, 10));
        }

        [Fact]
        public void Player_Constructor_NegativeAttack_ThrowsException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentException>(() => new Player("玩家", 100, -5, 10));
        }

        [Fact]
        public void Player_Constructor_NegativeDefense_ThrowsException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentException>(() => new Player("玩家", 100, 20, -5));
        }

        [Fact]
        public void Player_TakeDamage_ReducesHealth()
        {
            // Arrange
            var player = new Player("测试玩家", 100, 20, 10);

            // Act
            player.TakeDamage(30);

            // Assert
            Assert.Equal(80, player.Health); // 30 - 10 (防御) = 20伤害，但至少1点伤害
            Assert.True(player.IsAlive);
        }

        [Fact]
        public void Player_TakeDamage_WithHighDefense_DealsMinimumDamage()
        {
            // Arrange
            var player = new Player("测试玩家", 100, 20, 50);

            // Act
            player.TakeDamage(30);

            // Assert
            Assert.Equal(99, player.Health); // 至少造成1点伤害
        }

        [Fact]
        public void Player_TakeDamage_KillsPlayer()
        {
            // Arrange
            var player = new Player("测试玩家", 100, 20, 10);

            // Act
            player.TakeDamage(200);

            // Assert
            Assert.Equal(0, player.Health);
            Assert.False(player.IsAlive);
        }

        [Fact]
        public void Player_TakeDamage_NegativeDamage_LogsWarning()
        {
            // Arrange
            var logger = new TestLogger();
            var player = new Player("测试玩家", 100, 20, 10, logger);

            // Act
            player.TakeDamage(-10);

            // Assert
            Assert.True(logger.HasLog(LogLevel.Warning, "负数伤害"));
        }

        [Fact]
        public void Player_Heal_IncreasesHealth()
        {
            // Arrange
            var player = new Player("测试玩家", 100, 20, 10);
            player.TakeDamage(50); // 实际伤害 = max(1, 50-10) = 40，剩余 60 HP

            // Act
            player.Heal(30);

            // Assert
            Assert.Equal(90, player.Health); // 60 + 30 = 90
        }

        [Fact]
        public void Player_Heal_DoesNotExceedMaxHealth()
        {
            // Arrange
            var player = new Player("测试玩家", 100, 20, 10);
            player.TakeDamage(20);

            // Act
            player.Heal(50);

            // Assert
            Assert.Equal(100, player.Health);
            Assert.Equal(player.MaxHealth, player.Health);
        }

        [Fact]
        public void Player_GainExperience_IncreasesExperience()
        {
            // Arrange
            var player = new Player("测试玩家", 100, 20, 10);

            // Act
            player.GainExperience(50);

            // Assert
            Assert.Equal(50, player.Experience);
            Assert.Equal(1, player.Level);
        }

        [Fact]
        public void Player_GainExperience_LevelsUp_WhenExperienceReachesThreshold()
        {
            // Arrange
            var player = new Player("测试玩家", 100, 20, 10);

            // Act
            player.GainExperience(100);

            // Assert
            Assert.Equal(2, player.Level);
            Assert.True(player.Health == player.MaxHealth);
            Assert.True(player.MaxHealth > 100); // 升级后生命值增加
            Assert.True(player.Attack > 20); // 升级后攻击力增加
            Assert.True(player.Defense > 10); // 升级后防御力增加
        }

        [Fact]
        public void Player_GainExperience_MultipleLevelUps()
        {
            // Arrange
            var player = new Player("测试玩家", 100, 20, 10);

            // Act - 获得足够升到3级的经验
            player.GainExperience(250);

            // Assert
            Assert.True(player.Level >= 2);
        }

        [Fact]
        public void Player_GainExperience_NegativeExperience_LogsWarning()
        {
            // Arrange
            var logger = new TestLogger();
            var player = new Player("测试玩家", 100, 20, 10, logger);

            // Act
            player.GainExperience(-10);

            // Assert
            Assert.True(logger.HasLog(LogLevel.Warning, "负数经验值"));
        }
    }
}
