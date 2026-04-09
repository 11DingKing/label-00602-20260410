# Backend - 太虚大路游戏后端

C# 开发的文字冒险游戏后端服务。

## 技术栈

- .NET 8.0
- xUnit (测试框架)
- System.Text.Json (配置解析)

## 本地运行

```bash
# 运行游戏
dotnet run

# 运行测试
dotnet test TaiXuDaLu.Tests/

# 构建项目
dotnet build TaiXuDaLu.csproj
```

## Docker 运行

```bash
# 构建镜像
docker build -t taixudalu-backend .

# 运行容器（交互模式）
docker run -it taixudalu-backend
```

## 项目结构

| 文件/目录 | 说明 |
|------|------|
| Program.cs | 程序入口 |
| Game.cs | 游戏主逻辑（配置驱动） |
| Player.cs | 玩家角色类（封装保护） |
| Enemy.cs | 敌人类（封装保护） |
| BattleSystem.cs | 战斗系统 |
| Scene.cs | 场景系统 |
| gameconfig.json | 游戏配置文件 |
| Data/ | 配置加载模块 |
| Logging/ | 日志组件 |

## 架构设计

### 封装性
- Player 和 Enemy 的核心属性使用私有字段 + 只读属性
- 属性修改必须通过方法：`TakeDamage`、`Heal`、`ModifyAttack`、`ModifyDefense`
- 防止外部代码绑过验证逻辑

### 配置驱动
- 场景、敌人、玩家初始属性从 `gameconfig.json` 加载
- 支持动作类型：`goto`、`battle`、`buff`、`stay`、`end`
- Buff 支持：`attack`、`defense`、`health`、`potion`

## 游戏系统

### 角色属性
- 生命值 (Health) - 只读，通过 TakeDamage/Heal 修改
- 攻击力 (Attack) - 只读，通过 ModifyAttack 修改
- 防御力 (Defense) - 只读，通过 ModifyDefense 修改
- 等级 (Level) - 只读，通过 GainExperience 升级
- 药水数量 (PotionCount) - 只读，通过 UsePotion/AddPotion 修改

### 道具系统
- 玩家初始拥有 3 瓶药水
- 每瓶药水恢复 30 点生命值
- 药水用完后无法继续使用

### 战斗系统
- 回合制战斗，玩家先行动
- 攻击：对敌人造成伤害（基于攻击力 ± 随机修正）
- 防御：本回合防御力 +5，在增益状态下承受攻击
- 使用药水：消耗药水恢复生命
- 无效输入提示重新选择，不浪费回合

## 测试

测试项目位于 `TaiXuDaLu.Tests/` 目录，包含 39 个测试用例：
- PlayerTests.cs - 玩家类测试
- EnemyTests.cs - 敌人类测试
- BattleSystemTests.cs - 战斗系统测试
- SceneTests.cs - 场景系统测试

运行测试：
```bash
dotnet test TaiXuDaLu.Tests/
```
