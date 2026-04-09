# 测试文档

## 测试概述

本项目包含全面的单元测试，使用 xUnit 测试框架，确保代码质量和功能正确性。

## 测试项目结构

```
TaiXuDaLu.Tests/
├── TaiXuDaLu.Tests.csproj  # 测试项目配置
├── TestLogger.cs            # 测试用日志记录器
├── PlayerTests.cs           # Player类测试（15个测试用例）
├── EnemyTests.cs            # Enemy类测试（12个测试用例）
├── BattleSystemTests.cs     # BattleSystem类测试（5个测试用例）
└── SceneTests.cs            # Scene类测试（6个测试用例）
```

## 测试覆盖范围

### Player 类测试 (PlayerTests.cs)

- ✅ 构造函数验证（有效参数）
- ✅ 构造函数异常处理（空名称、无效生命值、负数属性）
- ✅ 伤害计算（正常伤害、高防御、致命伤害）
- ✅ 治疗功能（正常治疗、超过最大生命值）
- ✅ 经验值系统（获得经验、升级、多级升级）
- ✅ 日志记录验证

### Enemy 类测试 (EnemyTests.cs)

- ✅ 构造函数验证（有效参数）
- ✅ 构造函数异常处理（空名称、无效生命值、负数属性）
- ✅ 经验奖励计算
- ✅ 伤害计算（正常伤害、高防御、致命伤害）
- ✅ 存活状态检查
- ✅ 日志记录验证

### BattleSystem 类测试 (BattleSystemTests.cs)

- ✅ 构造函数异常处理（空参数）
- ✅ 战斗流程（玩家胜利、玩家失败）
- ✅ 无效输入处理（默认攻击）
- ✅ 日志记录验证

### Scene 类测试 (SceneTests.cs)

- ✅ 构造函数验证（有效参数）
- ✅ 构造函数异常处理（空名称、空描述）
- ✅ 选项处理（无效输入、无选项场景）
- ✅ 日志记录验证

## 运行测试

### 运行所有测试

```bash
dotnet test
```

### 运行特定测试类

```bash
dotnet test --filter "FullyQualifiedName~PlayerTests"
dotnet test --filter "FullyQualifiedName~EnemyTests"
dotnet test --filter "FullyQualifiedName~BattleSystemTests"
dotnet test --filter "FullyQualifiedName~SceneTests"
```

### 运行测试并查看详细输出

```bash
dotnet test --verbosity normal
```

### 生成测试覆盖率报告

```bash
# 安装 coverlet（如果未安装）
dotnet tool install -g coverlet.console

# 运行测试并生成覆盖率
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

## 测试最佳实践

1. **单元测试**: 每个测试方法只测试一个功能点
2. **命名规范**: 测试方法命名格式为 `类名_方法名_场景_预期结果`
3. **AAA模式**: Arrange（准备）、Act（执行）、Assert（断言）
4. **独立性**: 每个测试都是独立的，不依赖其他测试
5. **可重复性**: 测试结果应该一致，不依赖外部状态

## 测试工具

- **xUnit**: 测试框架
- **Moq**: Mock 对象框架（用于未来扩展）
- **TestLogger**: 自定义测试日志记录器，用于验证日志调用

## 持续集成

建议在 CI/CD 流程中运行测试：

```yaml
# 示例 GitHub Actions 配置
- name: Run tests
  run: dotnet test --verbosity normal
```
