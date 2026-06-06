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
            string playerInput=Console.ReadLine();
            if(int.TryParse(playerInput,out int playerChoice))
            {
                //判斷是否是合理數字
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
        }
    }
}
