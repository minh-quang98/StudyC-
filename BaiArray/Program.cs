using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            //1.Khai báo mảng
            int[] stt;
            char[] str;

            //2. Khởi tạo mảng
            // tenMang = new Kieudulieu[Số phần tử]
            stt = new int[5];
            foreach (int i in stt) { 
                Console.Write(i + " ");
            }
            Console.WriteLine();
            Console.WriteLine("Stt là 2: ");
            int[] stt2 = new int[7];
            foreach (int i in stt2)
            {
                Console.Write(i + " ");
            }

            // 3. Khởi tạo và gán luôn giá trị
            int[] mang2 = new int[5] { 1, 2, 3, 4, 5 };
            int[] mang3 = { 1, 2, 3, 4, 5, 6, 7, 8 };

            // 4.Khởi tạo 1 mảng ngẫu nhiên
            Random r = new Random();
            int[] mang4 = { r.Next(50), r.Next(60) };
            Console.WriteLine();
            Console.WriteLine("mảng 3 là : ");
            foreach (int i in mang4)
            {
                Console.Write(i + " ");
            }

            // 5.Length kiểm tra độ dài
            int dai = mang4.Length;
            Console.WriteLine();
            Console.WriteLine(dai);

            //6.Truy xuất phần tử qua index
            int[] mang5 = { 1, 3, 5 };
            Console.WriteLine(mang5[0]);
            Console.WriteLine(mang5[mang5.Length - 1]);


            //7. Thay đổi giá trị phần tử của mảng bằng cách gọi index
            int[] mang6 = { 1, 3, 4, 5, 6, 7 };
            mang6[1] = 100;
            Console.WriteLine("mảng 6 là : ");
            foreach (int i in mang6)
            {
                Console.Write(i + " ");
            }

            //8.Duyệt mảng for (duyệt theo index)
            int[] mang7 = { 1, 3, 4, 56, 63, 61 };
            Console.WriteLine();
            Console.WriteLine("mảng 7 là : ");
            for (int i = 0; i < mang7.Length; i++)
            {
                Console.Write(mang7[i] + " ");
            }

            // 9. Phép gán mảng: gán mảng mới = mảng đã tồn tại (tham chiếu cùng vùng nhớ)
            int[] mang8 = { 1, 2, 3, 4, 5, 6, 7 };
            int[] mang9 = mang8;

            mang8[0] = 100;
            Console.WriteLine() ;
            Console.WriteLine("Mảng 8 sau đổi: " + mang8[0]);
            Console.WriteLine("Mảng 9 sau đổi: " + mang9[0]);

            //10. Copy to (copy đè giá trị vào mảng đã có)
            int[] mang10 = { 100, 200, 300, 400, 500 };
            int[] mang11 = { 1, 2, 3, 4, 5, 6, 7 };

            mang10.CopyTo(mang11, 2);
            Console.WriteLine("mảng 11 là: ");
            foreach (int i in mang11)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();

            //11. Copy(Array_nguồn. Array_đích, Int32) (int32 số phần tử muốn copy)
            int[] mang12 = { 100, 200, 300, 400 };
            int[] mang13 = new int[4];
            Array.Copy(mang12, mang13, 3);
            Console.WriteLine("mảng 13 là: ");
            foreach (int i in mang13)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();

            //12. Clone (tạo ra mảng mới trên vùng nhớ mới) Copy tất cả các phần tử cũ của mảng cũ sang mảng mới
            int[] mang14 = { 1, 2, 3, 4, 5, 6, 7, 8 };
            int[] mang15 = (int[])mang14.Clone();
            Console.WriteLine("mảng 15 là: ");
            foreach (int i in mang15)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();

            //13. Reverse: đảo ngược mảng
            int[] mang16 = { 1, 2, 3, 4, 5 };
            Array.Reverse(mang16);
            Console.WriteLine("mảng 16 là: ");
            foreach (int i in mang16)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();

            //14. Array.Sort (Săp xếp mảng tăng dần)
            int[] mang17 = { 10, 2, 34, 5, 623, 54, 67, 45 };
            Array.Sort(mang17);
            Console.WriteLine("mảng 17 là: ");
            foreach (int i in mang17)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();


            Console.ReadLine();
        }
    }
}
