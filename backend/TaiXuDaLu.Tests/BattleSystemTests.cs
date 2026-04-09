using System;
using System.IO;
using Xunit;
using TaiXuDaLu;

namespace TaiXuDaLu.Tests
{
    public class BattleSystemTests : IDisposable
    {
        private readonly TextReader _originalIn;

        public BattleSystemTests()
        {
            _originalIn = Console.In;
        }

        public void Dispose()
        {
            Console.SetIn(_originalIn);
        }

        [Fact]
        public void BattleSystem_Constructor_NullPlayer_ThrowsException()
        {
            // Arrange
            var enemy = new Enemy("敌人", 50, 15, 5);

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => new BattleSystem(null!, enemy));
        }

        [Fact]
        public void BattleSystem_Constructor_NullEnemy_ThrowsException()
        {
            // Arrange
            var player = new Player("玩家", 100, 20, 10);

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => new BattleSystem(player, null!));
        }

        [Fact]
        public void BattleSystem_Constructor_ValidParameters_CreatesBattleSystem()
        {
            // Arrange
            var player = new Player("玩家", 100, 20, 10);
            var enemy = new Enemy("敌人", 50, 15, 5);
            var logger = new TestLogger();

            // Act
            var battle = new BattleSystem(player, enemy, logger);

            // Assert
            Assert.NotNull(battle);
            Assert.True(logger.HasLog(LogLevel.Info, "战斗开始"));
        }

        [Fact]
        public void BattleSystem_Start_PlayerWins_WhenEnemyDiesFirst()
        {
            // Arrange
            var logger = new TestLogger();
            var player = new Player("玩家", 1000, 100, 0, logger); // 高攻击力，确保快速击败敌人
            var enemy = new Enemy("敌人", 10, 1, 0, logger); // 低生命值

            // 模拟输入 "1" (攻击) - 需要换行符
            var input = new StringReader("1\n");
            Console.SetIn(input);
            var battle = new BattleSystem(player, enemy, logger);

            // Act
            bool result = battle.Start();

            // Assert
            Assert.True(result);
            Assert.True(player.IsAlive);
            Assert.False(enemy.IsAlive);
            Assert.True(logger.HasLog(LogLevel.Info, "战斗结束"));
        }

        [Fact]
        public void BattleSystem_Start_PlayerLoses_WhenPlayerDiesFirst()
        {
            // Arrange
            var logger = new TestLogger();
            var player = new Player("玩家", 10, 1, 0, logger); // 低生命值
            var enemy = new Enemy("敌人", 1000, 100, 0, logger); // 高攻击力

            // 模拟输入 "1" (攻击)
            var input = new StringReader("1\n");
            Console.SetIn(input);
            var battle = new BattleSystem(player, enemy, logger);

            // Act
            bool result = battle.Start();

            // Assert
            Assert.False(result);
            Assert.False(player.IsAlive);
            Assert.True(enemy.IsAlive);
        }

        [Fact]
        public void BattleSystem_Start_InvalidChoice_PromptsForValidInput()
        {
            // Arrange
            var logger = new TestLogger();
            var player = new Player("玩家", 1000, 100, 0, logger);
            var enemy = new Enemy("敌人", 10, 1, 0, logger);

            // 模拟输入：先输入无效选择，再输入有效选择（攻击）
            var input = new StringReader("999\n1\n");
            Console.SetIn(input);
            var battle = new BattleSystem(player, enemy, logger);

            // Act
            bool result = battle.Start();

            // Assert
            Assert.True(result);
            Assert.True(logger.HasLog(LogLevel.Warning, "无效的战斗选择"));
        }
    }
}
