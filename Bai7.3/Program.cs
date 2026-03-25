using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai7._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            int n;
            Console.Write("Nhập số nguyên n: ");
            n = int.Parse(Console.ReadLine());
            int i = 1;
            int KetQua = 1;
            //while (i <= n)
            //{
            //    KetQua = KetQua * i;
            //    i++;
            //}
            do {
                KetQua = KetQua * i;
                i++; 
            } while (i <= n);
            Console.WriteLine("Kết quả của {0}! là: {1}", n, KetQua);
        }
    }
}
