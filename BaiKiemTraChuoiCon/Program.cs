using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiKiemTraChuoiCon
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string chuoi1 = "abc";
            string chuoi2 = "abcde";
            bool l = chuoi2.Contains(chuoi1);
            Console.WriteLine(l);
        }
    }
}
