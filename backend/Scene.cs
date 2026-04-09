using System;
using System.Collections.Generic;

namespace TaiXuDaLu
{
    public class Scene
    {
        private readonly ILogger logger;

        public string Name { get; set; }
        public string Description { get; set; }
        private List<SceneOption> options;

        public Scene(string name, string description, ILogger logger = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("场景名称不能为空", nameof(name));
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("场景描述不能为空", nameof(description));

            this.logger = logger;
            Name = name;
            Description = description;
            options = new List<SceneOption>();

            logger?.LogDebug($"创建场景: {name}");
        }

        public void AddOption(string text, Func<Scene> action)
        {
            options.Add(new SceneOption(text, action));
        }

        public void Display()
        {
            Console.WriteLine($"════════════════════════════════════");
            Console.WriteLine($"场景: {Name}");
            Console.WriteLine($"════════════════════════════════════");
            Console.WriteLine(Description);
            Console.WriteLine();
            Console.WriteLine("可选择的行动:");

            for (int i = 0; i < options.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {options[i].Text}");
            }
        }

        public Scene ProcessChoice()
        {
            if (options.Count == 0)
            {
                logger?.LogWarning($"场景 {Name} 没有可用的选项");
                Console.WriteLine("该场景没有可用的选项。");
                return this;
            }

            Console.Write("请选择 (输入数字): ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int choice) && choice > 0 && choice <= options.Count)
            {
                logger?.LogDebug($"场景 {Name}: 玩家选择选项 {choice} - {options[choice - 1].Text}");
                try
                {
                    return options[choice - 1].Action();
                }
                catch (Exception ex)
                {
                    logger?.LogError($"执行场景选项时发生错误: {ex.Message}");
                    Console.WriteLine($"执行选项时发生错误: {ex.Message}");
                    return this;
                }
            }
            else
            {
                logger?.LogWarning($"场景 {Name}: 无效的选择 '{input}'");
                Console.WriteLine("无效的选择，请重新输入！");
                return this;
            }
        }
    }

    public class SceneOption
    {
        public string Text { get; set; }
        public Func<Scene> Action { get; set; }

        public SceneOption(string text, Func<Scene> action)
        {
            Text = text;
            Action = action;
        }
    }
}
