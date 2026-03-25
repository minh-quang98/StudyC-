using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiKieuChar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            char ch1 = 'a';
            Console.WriteLine(ch1);
            Console.WriteLine(ch1.GetType().ToString());

            // cách 2
            char ch2 = (char)97;
            Console.WriteLine(ch2);
            Console.WriteLine(ch2.GetType().ToString());

            // Ép kiểu char cho dữ liệu nhập vào
            char ch3 = char.Parse("b");
            Console.WriteLine(ch3);
            Console.WriteLine(ch3.GetType().ToString());

            //So sánh 2 ký tự
            char ch7 = 'a';
            char ch8 = 'b';
            char ch9 = 'a';
            char ch10 = 'm';
            Console.WriteLine(ch7.CompareTo(ch8));
            Console.WriteLine(ch8.CompareTo(ch7));
            Console.WriteLine(ch7.CompareTo(ch8  ));
            Console.WriteLine(ch7.CompareTo(ch8));

        }
    }
}
