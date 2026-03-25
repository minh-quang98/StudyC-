using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai5._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("CHƯƠNG TRÌNH TÌM KIẾM");
            Console.ForegroundColor = ConsoleColor.Black;
            Console.BackgroundColor = ConsoleColor.Cyan;
            Console.WriteLine("1. Tìm kiếm a");
            Console.WriteLine("2. Tìm kiếm b");
            Console.WriteLine("3. Tìm kiếm c");
            Console.WriteLine("4. Tìm kiếm d");
            Console.ReadKey();
        }
    }
}
