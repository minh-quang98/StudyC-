using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiDateTime
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            DateTime birthDay = new DateTime(1998, 10, 10);
            Console.WriteLine("Ngày tháng năm sinh của bạn là: " + birthDay.ToString("dd/MM/yyyy"));

            DateTime birthDay2 = DateTime.Parse("24/11/2000");
            Console.WriteLine("Ngày tháng năm sinh 2 của bạn là: " + birthDay2.ToString("dd/MM/yyyy"));

            Console.Write("Nhập ngày tháng năm sinh của bạn (Ngày/tháng/năm): ");
            DateTime birthDay3 = DateTime.Parse(Console.ReadLine());
            Console.WriteLine("Ngày tháng năm sinh 3 của bạn là: " + birthDay3.ToString("dd/MM/yyyy"));
        }
    }
}
