using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiXulyngoaile
{
    internal class Program
    {
        static void NgoaiLe()
        {
            try
            {
                Console.WriteLine("Nhập vào ngày tháng năm sinh: ");
                string s = Console.ReadLine();
                DateTime birthDay = DateTime.Parse(s);
                Console.WriteLine("Ngày sinh của bạn là: " + birthDay.ToString("dd/MM/yyy"));
            } catch (Exception ex)
            {
                Console.WriteLine("Lỗi: " + ex.Message);
            } finally
            {
                Console.WriteLine("Cảm ơn bạn đã sử dụng chương trình");
            }
        }

        static void NgoaiLe2()
        {
            Console.WriteLine("Mời nhập vào tử số: ");
            int tu = int.Parse(Console.ReadLine());
            Console.WriteLine("Mời nhập vào mẫu số: ");
            int mau = int.Parse(Console.ReadLine());
            if (mau == 0)
            {
                throw new ArithmeticException("Lỗi mẫu bằng 0 rồi nhé");
            } else
            {
                int kq = tu / mau;
                Console.WriteLine("Kết quả: " + kq);
            }
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            //NgoaiLe();
            try
            {
                NgoaiLe2();
            } catch (ArithmeticException ex)
            {
                Console.WriteLine("Lỗi: " + ex.Message);
            }
            Console.ReadKey();
        }
    }
}
