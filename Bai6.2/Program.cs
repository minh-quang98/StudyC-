using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai6._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Viết chương trình nhập vào số n từ bàn phím
            // n phải nằm trong khoảng 1 - 99
            Console.OutputEncoding = Encoding.UTF8;
            int n;
            Console.Write("Nhập số n từ 1 đên 99 : ");
            n = int.Parse(Console.ReadLine());

            // check điều kiện
            while (n < 1 || n > 99)
            {
                Console.Write   ("n chỉ được nhập n từ 1 đên 99. Vui lòng nhập lại n: ");
                n = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("Bạn đã nhập xong giá trị n, n= " + n);
        }
    }
}
