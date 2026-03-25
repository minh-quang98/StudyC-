using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai7._7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Write("Nhập số a lớn hơn 0: ");
            int a = int.Parse(Console.ReadLine());
            while (a <= 0)
            {
                Console.Write("Số a phải lớn hơn 0! Hãy nhập lại số a: ");
                a = int.Parse(Console.ReadLine());
            }

            int SoUoc = 0;
            for (int i = 1; i <= a; i++)
            {
                if (a % i == 0)
                {
                    SoUoc++;
                }
            }
            string KetQua = SoUoc == 2 ? $"{a} là số nguyên tố" : $"{a} không phỉa là số nguyên tố";
            Console.WriteLine(KetQua);
        }
    }
}
