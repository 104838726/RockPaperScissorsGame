using System.Text;

namespace RockPaperScissorsGame
{
    internal class Program

    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("=== 猜拳遊戲 ===");
            Console.WriteLine("請選擇你的出拳：");
            Console.WriteLine("1. 剪刀");
            Console.WriteLine("2. 石頭");
            Console.WriteLine("3. 布");

            Console.Write("請輸入 1-3：");
            //使用者輸入
            string playerInput = Console.ReadLine()!;

            if (int.TryParse(playerInput, out int playerChoice))
            {
                //判斷是否是合理的數字
                if (playerChoice <= 0 || playerChoice >= 4)
                {
                    Console.WriteLine($"輸入錯誤，請輸入1,2,3");
                    return;
                }

                Console.WriteLine($"玩家輸入的是:{playerChoice}");
            }
            else
            {
                Console.WriteLine("輸入不正確，請重新輸入!");
            }

            Random random = new Random();
            //電腦出拳(1,2,3)
            int computerChoice = random.Next(1, 4); //1,2,3
            Console.WriteLine($"電腦選擇的是:{computerChoice}");

        }

        static string GetChoiceName(int choice)
        {
            if (choice == 1) return "剪刀";
            if (choice == 2) return "石頭";
            if (choice == 3) return "布";

            return "未知";


        }

    }

}
