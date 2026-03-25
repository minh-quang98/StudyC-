using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiString
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string chuoi = "Xin chao";
            //char[] lst = chuoi.ToCharArray();
            //Console.WriteLine(lst);
            Console.OutputEncoding = Encoding.UTF8;
            int DemSo = 0, demChuThuong = 0, DemChuHoa = 0, DemKhoangTrang = 0;
            Console.Write("Nhập chuỗi: ");
            string chuoi = Console.ReadLine();
            char[] lst = chuoi.ToCharArray();
            foreach (char c in lst)
            {
                if (char.IsDigit(c))
                {
                    DemSo++;
                }
                else if (char.IsLower(c))
                {
                    demChuThuong++;
                }
                else if (char.IsUpper(c))
                {
                    DemChuHoa++;
                }
                else if (char.IsWhiteSpace(c))
                {
                    DemKhoangTrang++;
                }
            }
            Console.WriteLine("Số ký tự số: " + DemSo);
            Console.WriteLine("Số ký tự chữ thường: " + demChuThuong);
            Console.WriteLine("Số ký tự chữ hoa: " + DemChuHoa);
            Console.WriteLine("Số ký tự khoảng trắng: " + DemKhoangTrang);
        }
    }
}
