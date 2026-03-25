using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai4._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float Tong;
            float Hieu;
            Console.OutputEncoding = Encoding.UTF8;
            Console.Write("Nhập vào tổng 2 số: ");
            Tong = float.Parse(Console.ReadLine());
            Console.Write("Nhập vào hiệu 2 số: ");
            Hieu = float.Parse(Console.ReadLine());
            float x = (Tong + Hieu) / 2;
            float y = (Tong - Hieu) / 2;
            Console.WriteLine("Giá trị x cần tìm là: " + x);
            Console.WriteLine("Giá trị y cần tìm là: " + y);
        }
    }
}
