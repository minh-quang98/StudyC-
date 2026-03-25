using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiCopyTo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string chuoi = "123456";
            //char[] lst = new char[6];
            //lst[0] = 'a';
            //lst[1] = 'b';
            //chuoi.CopyTo(2, lst, 2, 4);
            //Console.WriteLine(lst);
            string chuoi;
            int n = 14;
            chuoi = string.Format("n = {0}, can bac 2 laà {1}", n, Math.Sqrt(n)); //Co gan bien
            Console.WriteLine(chuoi);
            Console.WriteLine("n = {0}, can bac 2 laà {1}", n, Math.Sqrt(n));

            string chuoi2 = "haha";
            string chuoi3 = "haha";
            bool kt = chuoi2.Equals(chuoi3); //So sánh nội dung chuỗi

            string chuoi4 = "123";
            string chuoi5 = "Obama";
            chuoi4 = chuoi5.Insert(3, chuoi5);
            // Chèn chuỗi 5 vào chuỗi 4 tại vị trí 3
            Console.WriteLine(chuoi4);

            string[] lst = new string[3];
            // Khởi tạo 1 mảng có 3 phần tử, các phần tử là kiểu string
            lst[0] = "một";
            lst[1] = "hai";
            lst[2] = "ba";
            // gán thành 1 chuỗi
            string chuoi6 = string.Join(", ", lst);
            // Tạo 1 chuooxim nối các phần tử với nhau bằng dấu ,
        }
    }
}
