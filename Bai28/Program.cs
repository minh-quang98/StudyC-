using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai28
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Viết chương trình in số lớn thứ 2 và số nhỏ thứ 2 trong list
            //in ra vị trí index của số đó
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("Nhập vào số lượng phần tử của list: ");
            int n = int.Parse(Console.ReadLine());
            List<int> list = new List<int>();

            while (n < 2)
            {
                Console.WriteLine("Số lượng phần tử phải lớn hơn hoặc bằng 2. Vui lòng nhập lại: ");
                n = int.Parse(Console.ReadLine());
            }

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Nhập vào phần tử thứ {0}: ", i + 1);
                int x = int.Parse(Console.ReadLine());
                list.Add(x);
            }

            int SoNhoNhat = list[0];
            int SoNhoThuHai = list[0];
            int SoLonNhat = list[0];
            int SoLonThuHai = list[0];
            Console.WriteLine("List vừa nhập là: ");
            for (int i = 0; i < list.Count; i++)
            {
                Console.Write(list[i] + " ");
                if (i == 0)
                {
                    continue;
                }
                if (list[i] < SoNhoNhat)
                {
                    SoNhoThuHai = SoNhoNhat;
                    SoNhoNhat = list[i];
                }
                else if (list[i] < SoNhoThuHai && list[i] != SoNhoNhat)
                {
                    SoNhoThuHai = list[i];
                }
                if (list[i] > SoLonNhat)
                {
                    SoLonThuHai = SoLonNhat;
                    SoLonNhat = list[i];
                }
                else if (list[i] > SoLonThuHai && list[i] != SoLonNhat)
                {
                    SoLonThuHai = list[i];
                }
            }
            Console.WriteLine();
            Console.WriteLine("Số nhỏ thứ 2 trong list là: " + SoNhoThuHai);
            Console.WriteLine("Index của số nhỏ thứ 2 là: " + list.IndexOf(SoNhoThuHai));
            Console.WriteLine("Số lớn thứ 2 trong list là: " + SoLonThuHai);
            Console.WriteLine("Index của số lớn thứ 2 là: " + list.IndexOf(SoLonThuHai));
            Console.ReadLine();
        }
    }
}
