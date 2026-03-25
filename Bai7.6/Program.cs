using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai7._6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //VÍ dụ về số hoản hảo: 6 = 1 + 2 + 3 (1,2,3 là ước của 6)
            Console.OutputEncoding = Encoding.UTF8;
            int Tong = 0;
            Console.WriteLine("Các số hoàn hảo từ 1 đến 10000 là: ");
            for (int i = 1; i <= 1000; i++)
            {
                Tong = 0;
                for (int j = 1; j < i; j++)
                {
                    if (i%j == 0)
                    {
                        Tong += j;
                    }
                }
                if (Tong == i)
                {
                    Console.WriteLine(i);
                }
            }
        }
    }
}
