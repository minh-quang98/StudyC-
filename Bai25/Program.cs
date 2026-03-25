using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai25
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Viết chương trình nhập vào 1 danh sách list sau đó:
            Console.OutputEncoding = Encoding.UTF8;
            Console.Write("Nhập số phần tử có trong list: ");
            int SoPhanTu = int.Parse(Console.ReadLine());
            Console.WriteLine();
            List<int> DanhSach = new List<int>();
            for (int i = 0; i < SoPhanTu; i++)
            {
                Console.Write("Nhập phần tử thứ " + (i + 1) + ": ");
                int PhanTu = int.Parse(Console.ReadLine());
                DanhSach.Add(PhanTu);
            }
            Console.WriteLine("Danh sách vừa nhập là: ");
            for (int i = 0; i < DanhSach.Count; i++)
            {
                Console.Write(DanhSach[i] + " ");
            }
            Console.WriteLine();

            //1. Tạo ra 1 list mới bình phương các phần tử
            List<int> ListBinhPhuong = new List<int>();
            for (int i = 0; i < DanhSach.Count; i++)
            {
                ListBinhPhuong.Add(DanhSach[i] * DanhSach[i]);
            }
            Console.WriteLine("Danh sách item bình phương là: ");
            foreach(int i in ListBinhPhuong)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();

            //2. Xác định bao nhiêu phần tử lớn hơn 50
            int Dem = 0;
            for (int i = 0; i < ListBinhPhuong.Count; i++)
            {
                if (ListBinhPhuong[i] > 50)
                {
                    Dem++;
                }
            }
            Console.WriteLine("Số phần tử trong list bình phương lớn hơn 50 là: " + Dem);

            Console.ReadKey();
        }
    }
}
