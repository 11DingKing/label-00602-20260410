using System;
using TaiXuDaLu.Data;

namespace TaiXuDaLu
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8;
                Console.InputEncoding = System.Text.Encoding.UTF8;

                ILogger logger = new ConsoleLogger("game.log", enableFileLogging: true);
                logger.LogInfo("程序启动");

                Game? game = ShowStartMenu(logger);
                
                if (game != null)
                {
                    game.Start();
                    logger.LogInfo("程序正常退出");
                }
                else
                {
                    logger.LogInfo("用户选择退出");
                    Console.WriteLine("再见！");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"程序发生严重错误: {ex.Message}");
                Console.WriteLine($"堆栈跟踪: {ex.StackTrace}");
                Environment.Exit(1);
            }
        }

        private static Game? ShowStartMenu(ILogger logger)
        {
            bool saveExists = SaveManager.SaveExists();
            var saveTime = SaveManager.GetSaveTime();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("╔════════════════════════════════════╗");
                Console.WriteLine("║        欢迎来到太虚大路          ║");
                Console.WriteLine("╚════════════════════════════════════╝");
                Console.WriteLine();
                Console.WriteLine("请选择:");
                Console.WriteLine();
                Console.WriteLine("1. 开始新游戏");
                
                if (saveExists)
                {
                    string timeStr = saveTime.HasValue ? saveTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "未知时间";
                    Console.WriteLine($"2. 继续游戏 (存档时间: {timeStr})");
                }
                
                Console.WriteLine("0. 退出游戏");
                Console.WriteLine();
                Console.Write("请选择 (输入数字): ");

                string? input = Console.ReadLine();
                
                if (input == "1")
                {
                    logger.LogInfo("用户选择开始新游戏");
                    return new Game(logger);
                }
                else if (input == "2" && saveExists)
                {
                    logger.LogInfo("用户选择加载存档");
                    var loadedGame = Game.LoadFromSave("gameconfig.json", logger);
                    if (loadedGame != null)
                    {
                        Console.WriteLine();
                        Console.WriteLine("╔════════════════════════════════════╗");
                        Console.WriteLine("║         存档加载成功！              ║");
                        Console.WriteLine("╚════════════════════════════════════╝");
                        Console.WriteLine();
                        Console.WriteLine("按任意键继续...");
                        Console.ReadKey();
                        return loadedGame;
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.WriteLine("存档加载失败，将开始新游戏...");
                        Console.WriteLine("按任意键继续...");
                        Console.ReadKey();
                        return new Game(logger);
                    }
                }
                else if (input == "0")
                {
                    return null;
                }
                else
                {
                    Console.WriteLine();
                    Console.WriteLine("无效的选择，请重新输入。");
                    Console.WriteLine("按任意键继续...");
                    Console.ReadKey();
                }
            }
        }
    }
}
