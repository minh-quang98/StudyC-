using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai24
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Viết chương trình tạo ra 1 list có n phần từ, n nhập từ bàn phím
            // Các phần tử là số ngẫu nhiên từ 1 đến 100
            Console.OutputEncoding = Encoding.UTF8;

            Console.Write("Nhập số phần tử có trong list: ");
            int SoPhanTu = int.Parse(Console.ReadLine());
            Console.WriteLine();
            List<int> list = new List<int>();
            Random r = new Random();
            for (int i = 0; i < SoPhanTu; i++) {
                list.Add(r.Next(1, 100));
                Console.Write(list[i] + " ");
            }

            Console.ReadLine();
        }
    }
}
