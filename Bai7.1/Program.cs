using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai7._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Viết chương trình nhập số điểm trung bình trả ra xếp loại học sinh
            // điểm >= 8 : Giỏi
            // 6.5 <= điểm < 8 : khá
            // 5 <= điểm < 6 : trung bình
            // điểm < 5: yếu
            Console.OutputEncoding = Encoding.UTF8;
            Console.Write("Nhập điểm trung bình của học sinh: ");
            float Diem;
            Diem = float.Parse(Console.ReadLine());
            string XepLoaiHocSinh = Diem >= 8 ? "Học sinh giỏi" : (Diem >= 6.5 ? "Học sinh khá" : (Diem >= 5 ? "Học sinh trung bình" : "Học sinh yếu"));
            Console.WriteLine(XepLoaiHocSinh);
        }
    }
}
