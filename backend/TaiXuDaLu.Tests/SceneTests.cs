using System;
using System.IO;
using Xunit;
using TaiXuDaLu;

namespace TaiXuDaLu.Tests
{
    public class SceneTests : IDisposable
    {
        private readonly TextReader _originalIn;

        public SceneTests()
        {
            _originalIn = Console.In;
        }

        public void Dispose()
        {
            Console.SetIn(_originalIn);
        }

        [Fact]
        public void Scene_Constructor_ValidParameters_CreatesScene()
        {
            // Arrange & Act
            var logger = new TestLogger();
            var scene = new Scene("测试场景", "这是一个测试场景", logger);

            // Assert
            Assert.Equal("测试场景", scene.Name);
            Assert.Equal("这是一个测试场景", scene.Description);
        }

        [Fact]
        public void Scene_Constructor_EmptyName_ThrowsException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentException>(() => new Scene("", "描述"));
            Assert.Throws<ArgumentException>(() => new Scene(null!, "描述"));
            Assert.Throws<ArgumentException>(() => new Scene("   ", "描述"));
        }

        [Fact]
        public void Scene_Constructor_EmptyDescription_ThrowsException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentException>(() => new Scene("场景", ""));
            Assert.Throws<ArgumentException>(() => new Scene("场景", null!));
            Assert.Throws<ArgumentException>(() => new Scene("场景", "   "));
        }

        [Fact]
        public void Scene_AddOption_AddsOption()
        {
            // Arrange
            var scene = new Scene("测试场景", "描述");
            var targetScene = new Scene("目标场景", "目标描述");

            // Act
            scene.AddOption("选项1", () => targetScene);

            // Assert - 通过 ProcessChoice 验证选项已添加
            var input = new StringReader("1\n");
            Console.SetIn(input);
            var result = scene.ProcessChoice();
            Assert.Equal(targetScene, result);
        }

        [Fact]
        public void Scene_ProcessChoice_InvalidInput_ReturnsCurrentScene()
        {
            // Arrange
            var scene = new Scene("测试场景", "描述");
            var targetScene = new Scene("目标场景", "目标描述");
            scene.AddOption("选项1", () => targetScene);

            // 模拟无效输入 "999"
            var input = new StringReader("999\n");
            Console.SetIn(input);

            // Act
            var result = scene.ProcessChoice();

            // Assert - 无效输入返回当前场景
            Assert.Equal(scene, result);
        }

        [Fact]
        public void Scene_ProcessChoice_NoOptions_ReturnsCurrentScene()
        {
            // Arrange
            var logger = new TestLogger();
            var sceneWithLogger = new Scene("测试场景", "描述", logger);

            // 模拟输入
            var input = new StringReader("1\n");
            Console.SetIn(input);

            // Act
            var result = sceneWithLogger.ProcessChoice();

            // Assert
            Assert.Equal(sceneWithLogger, result);
            Assert.True(logger.HasLog(LogLevel.Warning, "没有可用的选项"));
        }
    }
}
