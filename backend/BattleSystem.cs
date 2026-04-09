using System;

namespace TaiXuDaLu
{
    public class BattleSystem
    {
        private readonly Player player;
        private readonly Enemy enemy;
        private readonly Random random;
        private readonly ILogger logger;
        private bool _skipEnemyAttack; // 标记是否跳过本回合敌人攻击

        public BattleSystem(Player player, Enemy enemy, ILogger logger = null)
        {
            this.player = player ?? throw new ArgumentNullException(nameof(player));
            this.enemy = enemy ?? throw new ArgumentNullException(nameof(enemy));
            this.logger = logger;
            this.random = new Random();
            this._skipEnemyAttack = false;

            logger?.LogInfo($"战斗开始: {player.Name} vs {enemy.Name}");
        }

        public bool Start()
        {
            int turnCount = 0;

            while (player.IsAlive && enemy.IsAlive)
            {
                turnCount++;
                _skipEnemyAttack = false;
                logger?.LogDebug($"战斗回合 {turnCount} 开始");

                DisplayBattleStatus();
                Console.WriteLine();
                Console.WriteLine("选择行动:");
                Console.WriteLine("1. 攻击");
                Console.WriteLine("2. 防御");
                Console.WriteLine($"3. 使用药水（恢复{player.PotionHealAmount}点生命，剩余: {player.PotionCount}）");

                bool validChoice = false;
                while (!validChoice)
                {
                    Console.Write("请输入选项 (1-3): ");
                    string choice = Console.ReadLine();
                    logger?.LogDebug($"玩家选择: {choice ?? "null"}");

                    switch (choice)
                    {
                        case "1":
                            PlayerAttack();
                            validChoice = true;
                            break;
                        case "2":
                            PlayerDefend();
                            validChoice = true;
                            break;
                        case "3":
                            PlayerUseItem();
                            validChoice = true;
                            break;
                        default:
                            logger?.LogWarning($"无效的战斗选择: {choice}，请重新输入");
                            Console.WriteLine("无效的选择，请输入 1、2 或 3！");
                            break;
                    }
                }

                if (!enemy.IsAlive)
                {
                    logger?.LogInfo($"战斗结束: {player.Name} 获胜，共进行了 {turnCount} 回合");
                    return true;
                }

                // 只有未在防御中处理过敌人攻击时才执行
                if (!_skipEnemyAttack)
                {
                    EnemyAttack();
                }

                if (!player.IsAlive)
                {
                    logger?.LogInfo($"战斗结束: {enemy.Name} 获胜，共进行了 {turnCount} 回合");
                    break;
                }

                Console.WriteLine();
                Console.WriteLine("按任意键继续...");
                Console.ReadKey();
                Console.Clear();
            }

            bool playerWon = player.IsAlive;
            logger?.LogInfo($"战斗最终结果: {(playerWon ? "玩家胜利" : "敌人胜利")}");
            return playerWon;
        }

        private void DisplayBattleStatus()
        {
            Console.WriteLine($"════════════════════════════════════");
            Console.WriteLine($"{player.Name}: {player.Health}/{player.MaxHealth} HP");
            Console.WriteLine($"{enemy.Name}: {enemy.Health}/{enemy.MaxHealth} HP");
            Console.WriteLine($"════════════════════════════════════");
        }

        private void PlayerAttack()
        {
            int baseDamage = player.Attack;
            int randomModifier = random.Next(-3, 4);
            int damage = Math.Max(1, baseDamage + randomModifier);
            
            logger?.LogDebug($"玩家攻击: 基础伤害 {baseDamage}, 随机修正 {randomModifier}, 最终伤害 {damage}");
            enemy.TakeDamage(damage);
            Console.WriteLine($"你对 {enemy.Name} 造成了 {damage} 点伤害！");
        }

        private void PlayerDefend()
        {
            int defenseBonus = 5;
            player.ModifyDefense(defenseBonus);
            logger?.LogDebug($"玩家防御: 防御力临时提升 +{defenseBonus}");
            Console.WriteLine($"你进入防御姿态，防御力暂时提升 +{defenseBonus}！");
            
            // 在防御状态下承受敌人攻击
            EnemyAttack();
            _skipEnemyAttack = true; // 标记已处理敌人攻击
            
            player.ModifyDefense(-defenseBonus);
            logger?.LogDebug($"玩家防御结束: 防御力恢复");
        }

        private void PlayerUseItem()
        {
            if (player.UsePotion())
            {
                logger?.LogDebug($"玩家使用药水: 恢复 {player.PotionHealAmount} 点生命值, 剩余药水: {player.PotionCount}");
                Console.WriteLine($"你使用了药水，恢复了 {player.PotionHealAmount} 点生命值！剩余药水: {player.PotionCount}");
            }
            else
            {
                logger?.LogWarning("玩家尝试使用药水但没有药水了，请重新选择");
                Console.WriteLine("你没有药水了！请选择其他行动。");
            }
        }

        private void EnemyAttack()
        {
            int baseDamage = enemy.Attack;
            int randomModifier = random.Next(-2, 3);
            int damage = Math.Max(1, baseDamage + randomModifier);
            
            logger?.LogDebug($"敌人攻击: 基础伤害 {baseDamage}, 随机修正 {randomModifier}, 最终伤害 {damage}");
            player.TakeDamage(damage);
            Console.WriteLine($"{enemy.Name} 对你造成了 {damage} 点伤害！");
        }
    }
}
