using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai7._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Write("Nhập số a để tôi tính tổng từ 0 dến a: ");
            int a = int.Parse(Console.ReadLine());
            int KetQua = 0;

            if (a % 2 == 0)
            {
                for (int i = 0; i <= a; i++)
                {
                    KetQua = KetQua + i;
                }
                Console.WriteLine("Tổng từ 0 đến {0} là: {1}", a, KetQua);
            } else
            {
                Console.WriteLine("Tôi không tính số lẻ bye bye");
            }
        }
    }
}
