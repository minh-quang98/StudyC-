using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai30
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Dictionary<string, int> dic = new Dictionary<string, int>() { { "A", 1 }, { "B", 2 }, { "C", 3 }, { "D", 2 }, { "E", 1 }, { "F", 4 }, { "G", 2 }, { "H", 4 }, { "I", 1 }, { "J", 8 }, { "K", 5 }, { "L", 1 }, { "M", 3 }, { "N", 1 }, { "O", 1 }, { "P", 3 }, { "Q", 10 }, { "R", 1 }, { "S", 1 }, { "T", 1 }, { "U", 1 }, { "V", 4 }, { "W", 4 }, { "X", 8 }, { "Y", 4 }, { "Z", 10 } };

            //1: Tách số và chữ, hiển thị lên màn hình
            List<string> listKeys = dic.Keys.ToList();
            List<int> listValues = dic.Values.ToList();
            Console.Write("Chuỗi ký tự sau tách là: ");
            foreach(string item in listKeys)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();
            Console.Write("Các số sau tách là: ");
            int Tong = 0;
            foreach (int item in listValues)
            {
                Tong += item;
                Console.Write(item + " ");
            }
            Console.WriteLine();

            //2: tính tổng các số
            Console.Write("Tổng các số là: " + Tong);
            Console.WriteLine();

            //3: chuyển đổi chuỗi: "University of Technology and Education" sang số
            string chuoi = "University of Technology and Education".ToUpper();
            Console.WriteLine(chuoi);
            char[] lst = chuoi.ToCharArray();
            List<string> listSo = new List<string>();
            for (int i = 0; i < lst.Length; i++)
            {
                if (dic.ContainsKey(lst[i].ToString()))
                {
                    listSo.Add(dic[lst[i].ToString()].ToString());
                } else
                {
                    listSo.Add(lst[i].ToString());
                }
            }
            foreach (string item in listSo)
            {
                Console.Write(item);
            }

            Console.ReadKey();
        }
    }
}
