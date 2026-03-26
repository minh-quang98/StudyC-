using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiDictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            //1. Khai bao dic
            Dictionary<int, string> dic = new Dictionary<int, string>();
            //2. Khởi tạo giá trị
            Dictionary<int, string> dic2 = new Dictionary<int, string>()
            {
                {1, "One" },
                {2, "Two" },
                {3, "Three" }
            };

            //3. Add: thêm phần tử vào dic
            dic2.Add(4, "Four");
            dic2.Add(5, "Five");

            //4.Duyệt dic
            foreach(KeyValuePair<int, string> item in dic2)
            {
                Console.WriteLine("Key: {0} - Value: {1}", item.Key, item.Value);
            }

            //5. Dic.ContainsKey: kiểm tra xem dic có tồn tại key đó hay không
            bool kq = dic2.ContainsKey(3);
            Console.WriteLine("kq = "+ kq);

            //6. dic.ContainsValue: kiểm tra xem dic có tồn tại value đó hay không
            bool kq2 = dic2.ContainsValue("Two");
            Console.WriteLine("kq2 = " + kq2);

            //7. dic[key]: lấy value của key đó
            string value = dic2[2];
            Console.WriteLine("Value của key 2 là: " + value);

            //8. dic.Remove(key): xóa phần tử có key đó
            dic2.Remove(5);
            Console.WriteLine("dic sau khi xóa là: ");
            foreach (KeyValuePair<int, string> item in dic2)
            {
                Console.WriteLine("Key: {0} - Value: {1}", item.Key, item.Value);
            }

            //9. Dic.Clear(): xóa tất cả phần tử trong dic
            dic.Clear();
            Console.WriteLine("Số phần tử của dic2 là: "+ dic2.Count());

            //10. chuyển values dic sang list
            List<string> listValues = dic2.Values.ToList();

            //11. chuyển keys dic sang list
            List<int> listKeys = dic2.Keys.ToList();


            Console.ReadKey();
        }
    }
}
