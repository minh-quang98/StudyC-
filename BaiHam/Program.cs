using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiHam
{
    internal class Program
    {
        
        static int Tong(int a, int b, int c) {
            return a + b + c;    
        }

        static int TinhGiaithua(int n) {
            if (n == 0 || n == 1) {
                return 1;
            }
            return n * TinhGiaithua(n - 1);
        }

        static void XinChao(string n)
        {
            if (n == "Nam")
            {
                Console.WriteLine("Xin chào mình là Boy");
            }
            if (n == "Nữ")
            {
                Console.WriteLine("Xin chào mình là girl");
            }
        }

        //Truyền tham trị : không thay đổi sau khi gọi hàm
        static void ThamTri(int a) {
            a +=1;
            Console.WriteLine("Giá trị a trong hàm là: "+ a);
        }

        // ref : Truyền tham chiếu : thay đổi sau khi gọi hàm
        static void ThamChieuRef(ref int a) {
            a += 1;
            Console.WriteLine("Giá trị a trong hàm là: " + a);
        }

        //out : Truyền tham chiếu nhưng không cần khởi tạo trước khi gọi hàm
        static void ThamChieuOut(out int c) {
            c = 10;
            Console.WriteLine("Giá trị c trong hàm là: " + c);
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            int kq = Tong(1, 2, 3);
            Console.WriteLine("kq = " + kq );

            XinChao("Nam");
            XinChao("Nữ");

            //truyền tham trị
            int a = 1;
            Console.WriteLine("a trước gọi hàm: "+ a);
            ThamTri(a);
            Console.WriteLine("a sau gọi hàm: "+ a);

            //truyền tham chiếu ref
            int b = 2;
            Console.WriteLine("b trước gọi hàm: " + b);
            ThamChieuRef(ref b);
            Console.WriteLine("b sau gọi hàm: " + b);

            //truyền tham chiếu out
            int c = 99;
            Console.WriteLine("c trước gọi hàm: " + c);
            ThamChieuOut(out c);
            Console.WriteLine("c sau gọi hàm: " + c);

            Console.ReadKey();
        }
    }
}
