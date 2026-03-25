using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiArrayVanDung
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            // 1. Viết chương trình tạo 1 mảng 1 chiều gồm các phần tử là số nguyên, có n phần tử ngẫu nhiên, n do người dùng nhập từ bàn phím
            Console.Write("Nhập độ dài của mảng: ");
            int DoDaiMang = int.Parse(Console.ReadLine());
            Console.WriteLine();
            Random rd = new Random();
            int[] mang = new int[DoDaiMang];
            for (int i = 0; i < DoDaiMang; i++)
            {
                mang[i] = rd.Next(DoDaiMang);
            }

            // 2. Xuất các giá trị trong mảng
            Console.WriteLine("Mang mới được tạo là: ");
            for (int i = 0; i < mang.Length; i++)
            {
                Console.Write(mang[i] + " ");
            }
            Console.WriteLine();

            //3.Đảo ngược mảng và xuất mảng sau khi đảo ngược
            int[] mang2 = (int[])mang.Clone();
            Array.Reverse(mang2);
            Console.WriteLine("Mảng sau khi được đảo ngược là: ");
            for (int i = 0; i < mang2.Length; i++)
            {
                Console.Write(mang2[i] + " ");
            }
            Console.WriteLine();

            // 4. Sắp xếp mảng tăng dần
            int[] mang3 = (int[])mang.Clone();
            Array.Sort(mang3);
            Console.WriteLine("Mảng sau khi được sắp xếp là: ");
            for (int i = 0; i < mang3.Length; i++)
            {
                Console.Write(mang3[i] + " ");
            }
            Console.WriteLine();

            // 5. Tính tổng các phần tử trong mảng
            int Tong = 0;
            for (int i = 0; i < mang.Length; i++)
            {
                Tong =+ mang[i];
            }
            Console.WriteLine("Tổng các phần tử trong mảng là: " + Tong);

            // 6. Cho người dùng nhập 1 số bất kỳ, kiểm tra số đó có tồn tại trong mảng hay không, nếu có xuất ra vị trí index của số đó trong mảng
            Console.Write("Nhập 1 số bất kỳ để tìm trong mảng: ");
            int SoBatKy = int.Parse(Console.ReadLine());
            // BinarySearch Chỉ sử dụng được sau khi mảng đã được sort
            int Kq = Array.BinarySearch(mang3, SoBatKy);

            if (Kq < 0)
            {
                Console.WriteLine("Không tìm thấy số này trong mảng");
            } else
            {
                Console.WriteLine("Tìm thấy số tại vị trí: " + Kq);
            }

            // 7. Tìm thông thường, không dùng BinarySearch
            int demkq = 0;
            for (int i = 0; i < mang.Length; i++) {
                if (mang[i] == SoBatKy)
                {
                    Console.WriteLine(" Tìm thấy {0} tại vị trí {1}", SoBatKy, i);
                    demkq++;
                    break;
                }
            }
            if (demkq == 0)
            {
                Console.WriteLine("Không tìm thấy số này trong mảng");
            }


            Console.ReadKey();
        }
    }
}
