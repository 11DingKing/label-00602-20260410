using System;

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

                Game game = new Game(logger);
                game.Start();

                logger.LogInfo("程序正常退出");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"程序发生严重错误: {ex.Message}");
                Console.WriteLine($"堆栈跟踪: {ex.StackTrace}");
                Environment.Exit(1);
            }
        }
    }
}
