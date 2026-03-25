using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai27
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Viết chương trình nhập vào 1 list
            //1, In ra có bao nhiêu số nhỏ hơn 5
            //2. in ra vị trí index của các số đó
            Console.OutputEncoding = Encoding.UTF8;

            Console.Write("Nhập số phần tử có trong list: ");
            int SoPhanTu = int.Parse(Console.ReadLine());
            Console.WriteLine();
            List<int> DanhSach = new List<int>();
            int Dem = 0;
            List<int> ListIndex = new List<int>();
            for (int i = 0; i < SoPhanTu; i++)
            {
                Console.Write("Nhập phần tử thứ " + (i + 1) + ": ");
                int PhanTu = int.Parse(Console.ReadLine());
                DanhSach.Add(PhanTu);
                if (PhanTu < 5)
                {
                    Dem++;
                    ListIndex.Add(i);
                }
            }
            Console.WriteLine("Số phần tử nhỏ hơn 5 là: " + Dem);
            Console.WriteLine("Vị trí index của các số nhỏ hơn 5 là: ");
            foreach (int i in ListIndex)
            {
                Console.Write(i + " ");
            }

            Console.ReadKey();
        }
    }
}
