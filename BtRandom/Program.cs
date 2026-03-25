using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BtRandom
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Random random = new Random();
            int NgauNhien = random.Next(1000);
            Console.WriteLine("Số ngẫu nhiên là: " + NgauNhien);

            double k2 = random.NextDouble();
            Console.WriteLine("Số ngẫu nhiên 2 là: " + k2);
        }
    }
}
