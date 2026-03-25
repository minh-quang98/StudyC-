using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai4._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            float ChieuCao;
            float CanNang;
            Console.Write("Nhập chiều cao (m): ");
            ChieuCao = float.Parse(Console.ReadLine());
            Console.Write("Nhập cân nặng (Kg): ");
            CanNang = float.Parse(Console.ReadLine());
            float BMI = CanNang / (float)Math.Pow(ChieuCao, 2);
            Console.WriteLine("BMI của bạn: " + BMI);
            if (BMI < 15)
            {
                Console.WriteLine("Thân hình quá gầy");
            }
            else if (BMI >= 15 && BMI < 16) {
                Console.WriteLine("Thân hình gầy");
            }
            else if (BMI >= 16 && BMI < 18.5)
            {
                Console.WriteLine("Thân hình hơi gầy");
            }
            else if (BMI >= 18.5 && BMI < 25)
            {
                Console.WriteLine("Thân hình bình thường");
            }
            else if (BMI >= 25 && BMI < 30)
            {
                Console.WriteLine("Thân hình hơi béo");
            }
            else if (BMI >= 30 && BMI < 35)
            {
                Console.WriteLine("Thân hình béo");
            }
            else
            {
                Console.WriteLine("Thân hình quá béo");
            }
        }
    }
}
