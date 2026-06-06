using System.Text;

namespace RockPaperScissorsGame
{
    internal class Program

    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            while (true)
            {
                Console.WriteLine("=== 猜拳遊戲 ===");
                Console.WriteLine("請選擇你的出拳：");
                Console.WriteLine("1. 剪刀");
                Console.WriteLine("2. 石頭");
                Console.WriteLine("3. 布");
                Console.WriteLine("Q. 離開");

                Console.Write("請輸入 1-3：");
                //使用者輸入
                string playerInput = Console.ReadLine()!;

                if(playerInput == "Q")
                {
                    break;
                }

                if (int.TryParse(playerInput, out int playerChoice))
                {
                    //判斷是否是合理的數字
                    if (playerChoice <= 0 || playerChoice >= 4)
                    {
                        Console.WriteLine($"輸入錯誤，請輸入1,2,3");
                        continue;
                    }

                    Console.WriteLine($"玩家輸入的是:{GetChoiceName(playerChoice)}");
                }
                else
                {
                    Console.WriteLine("輸入不正確，請重新輸入!");
                    continue;
                }

                Random random = new Random();

                //電腦出拳(1,2,3)
                int computerChoice = random.Next(1, 4); //1,2,3
                Console.WriteLine($"電腦選擇的是:{GetChoiceName(computerChoice)}");

                //比對結果
                Console.WriteLine($"結果:{GetResult(playerChoice, computerChoice)}");
                Console.WriteLine("===================");
                Thread.Sleep(1000);

            }
            //回傳實際出拳類型
            static string GetChoiceName(int choice)
            {
                if (choice == 1) return "剪刀";
                if (choice == 2) return "石頭";
                if (choice == 3) return "布";

                return "未知";


            }
            static string GetResult(int player, int computer)
            {
                if (player == computer)
                {
                    return "平手";
                }

                //1=>剪刀 2=>石頭 3=>布
                else if ((player == 1 && computer == 3) ||
                         (player == 2 && computer == 1) ||
                         (player == 3 && computer == 2))
                {
                    return "玩家勝利";
                }
                else
                {
                    return "電腦勝利";
                }
            }
            


        }
    }

}
