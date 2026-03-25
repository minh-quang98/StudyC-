using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiMang2Chieu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1. Mảng 2 chiều
            // kieudulieu[,] arr = new kieudulieu[sohang, socot];
            int[,] arr = new int[3, 4];
                Random rd = new Random();
                for (int i = 0; i < arr.GetLength(0); i++)
                {
                    for (int j = 0; j < arr.GetLength(1); j++)
                    {
                        arr[i, j] = rd.Next(10);
                    }
            }

            //2. kt và gán
            int[,] arr2 = new int[2, 3] { { 1, 2, 3 }, { 4, 5, 6 } };

            //3. Nhập giá trị cho mảng dùng 2 vòng for
            int dong = 3;
            int cot = 4;
            int[,] arr3 = new int[dong, cot];
            for (int i = 0; i < dong; i++)
            {
                for (int j = 0; j < cot; j++)
                {
                    arr3[i, j] = rd.Next(50);
                    //Console.Write(i);
                    //Console.Write(j + "\t");
                }
                //Console.WriteLine();
            }

            //4. Xuất mảng bất kỳ
            //GetLength(0) trả về số hàng, GetLength(1) trả về số cột

            for (int i = 0; i < arr3.GetLength(0); i++)
            {
                for (int j = 0; j < arr3.GetLength(1); j++)
                {
                    Console.Write(arr3[i, j] + "\t");
                }
                Console.WriteLine();
            }

            Console.ReadKey();
        }
    }
}
