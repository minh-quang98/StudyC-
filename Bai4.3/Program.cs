using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai4._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            int Nam;
            Console.Write("Nhập năm: ");
            Nam = int.Parse(Console.ReadLine());
            if ((Nam % 4 == 0 && Nam % 100 != 0) || (Nam % 400 == 0))
            {
                Console.WriteLine("Năm {0} là năm nhuận", Nam);
            } else
            {
                Console.WriteLine("Năm {0} không phải là năm nhuận", Nam);
            }
        }
    }
}
