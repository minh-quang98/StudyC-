using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai29
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Viết chương trình sử dụng dict chứa 5 user name và password.
            //Chương trình yêu cầu nhập vào user name và password
            //1. nếu user name không có trong dict chương trình báo user name không tồn tại
            //2. nếu user name có trong dict nhưng password không đúng chương trình báo mật khẩu không đúng
            //3. nếu user name có trong dict và password đúng chương trình báo đăng nhập thành công

            Dictionary<string, string> dic = new Dictionary<string, string>()
            {
                {"user1", "123456" },
                {"user2", "123456" },
                {"user3", "123456" },
            };
            dic.Add("user4", "123456");
            dic.Add("user5", "123456");
            Console.OutputEncoding = Encoding.UTF8;

            Console.Write("Nhập username: ");
            string username = Console.ReadLine();
            Console.WriteLine();
            Console.Write("Nhập password: ");
            string password = Console.ReadLine();
            Console.WriteLine();
            bool checkUserName = dic.ContainsKey(username);
            if (!checkUserName)
            {
                Console.WriteLine("Username không tồn tại");
            }
            else
            {
                bool checkPassword = dic[username] == password;
                if (!checkPassword)
                {
                    Console.WriteLine("Mật khẩu không đúng");
                }
                else
                {
                    Console.WriteLine("Đăng nhập thành công");
                }
            }

            Console.ReadKey();
        }
    }
}
