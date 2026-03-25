using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai26
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Viết chương trình trả lời kết quả cho các phép tính:
            // quest = {"2 + 5 + 7 =", "5 * 10 =", "sqrt(16) =", "12 % 2 =", "5//2 ="}
            Console.OutputEncoding = Encoding.UTF8;

            string[,] quest = new string[5, 2] { { "2 + 5 + 7 =", (2 + 5 + 7).ToString() }, { "5 * 10 =", (5 * 10).ToString() }, { "sqrt(16) =", (Math.Sqrt(16)).ToString() }, { "12 % 2 =", (12%2).ToString() }, { "5//2 =", (5/2).ToString() } };

            for (int i = 0; i < quest.GetLength(0); i++)
            {
                Console.Write(quest[i, 0] + " ");
                string answer = Console.ReadLine();
                if (answer == quest[i, 1])
                {
                    Console.WriteLine("Đáp án đúng!");
                }
                else
                {
                    Console.WriteLine("Đáp án sai! Đáp án đúng là: " + quest[i, 1]);
                }
            }

            Console.ReadKey();
        }
    }
}
