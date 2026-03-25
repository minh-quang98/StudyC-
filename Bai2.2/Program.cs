using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai2._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            string HoTen;
            float DiemToan;
            float DiemVan;
            Console.Write("Mời bạn nhập họ tên: ");
            HoTen = Console.ReadLine();
            Console.Write("Mời bạn nhập điểm toán: ");
            DiemToan = float.Parse(Console.ReadLine());
            Console.Write("Mời bạn nhập điêm văn: ");
            DiemVan = float.Parse(Console.ReadLine());
            Console.WriteLine("Học sinh tên {0} có điểm toán là {1}, điểm văn là {2}", HoTen, DiemToan, DiemVan);
        }
    }
}
