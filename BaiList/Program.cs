using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaiList
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            //1. Khởi tạo list
            List<string> list = new List<string>(); // danh sách các phần tử là string
            List<int> list2 = new List<int>(); // danh sách các phần tử là int

            //2. Khởi tạo danh sách có sẵn một số phần tửm thì các phần tử liệt kê sau {}
            List<int> list3 = new List<int> { 1, 2, 5, 7, 8 };
            foreach (int i in list3)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();
            Console.WriteLine("----------------------");
            Console.WriteLine();

            //3. Phương thức add (Thêm phần tử vào cuối list)
            List<int> list4 = new List<int>() { 1,2,4};
            list4.Add(5);
            Console.WriteLine("List sau khi thêm phần tử 5 vào cuối list: ");
            for (int i = 0; i < list4.Count; i++)
            {
                Console.Write(list4[i] + " ");
            }
            Console.WriteLine();
            Console.WriteLine("----------------------");
            Console.WriteLine();

            //4. Remove (Object) ( Xóa phần tử đầu tiên tìm thấy trong list)
            List<int> list5 = new List<int>() { 1, 2, 3, 4, 5, 6, 7 };
            list5.Remove(1);
            Console.WriteLine("List 5: ");
            for (int i = 0; i < list5.Count; i++)
            {
                Console.Write(list5[i] + " ");
            }
            Console.WriteLine();
            Console.WriteLine("----------------------");
            Console.WriteLine();

            //5. Count : Đếm số phần tử trong danh sách
            List<int> list6 = new List<int>() { 1, 2, 3, 4, 5 };
            Console.WriteLine("Số phần tử trong list6 là: " + list6.Count);
            Console.WriteLine("----------------------");
            Console.WriteLine();

            //6. Clear() : Xóa tất cả phần tử trong list
            List<int> list7 = new List<int>() { 1, 2, 3, 4, 5 };
            list7.Clear();

            //7. AddRange() : Thêm một tập hợp phần tử vào cuối list
            List<int> list8 = new List<int>() { 1, 2, 3 };
            List<int> list9 = new List<int>() { 4, 5, 6 };
            list8.AddRange(list9);
            Console.WriteLine("List8 sau khi thêm list9 vào cuối list8: ");
            for (int i = 0; i < list8.Count; i++)
            {
                Console.Write(list8[i] + " ");
            }
            Console.WriteLine();
            Console.WriteLine("----------------------");
            Console.WriteLine();

            //8. bool <ds>,Contains(object) : Kiểm tra xem phần tử có tồn tại trong list hay không, trả về true nếu tồn tại,
            //ngược lại trả về false
            List<int> list10 = new List<int>() { 1, 2, 3, 4, 5 };
            bool kq = list10.Contains(14);

            //9. GetRange(int index, int count)
            //Trả về một phần của list bắt đầu từ vị trí index và có số phần tử là count
            List<int> list11 = new List<int>() { 1, 2, 3, 4, 5 };
            List<int> list12 = list11.GetRange(1, 3);
            Console.WriteLine("List12: ");
            for (int i = 0; i < list12.Count; i++)
            {
                Console.Write(list12[i] + " ");
            }
            Console.WriteLine();
            Console.WriteLine("----------------------");
            Console.WriteLine();

            //10. int IndexOf(object)
            //Trả về vị trí index của phần tử đầu tiên tìm thấy trong list, nếu không tìm thấy trả về -1
            List<int> list13 = new List<int>() { 1, 2, 3, 4, 5 };
            int checkIndex = list13.IndexOf(4);

            //11. Insert(int index, value): Chèn thêm value vào vị trí index chỉ định
            List<int> list14 = new List<int>() { 100, 299, 330, 444 };
            list14.Insert(0, 1000);
            Console.WriteLine("list14: ");
            for (int i = 0; i < list14.Count; i++)
            {
                Console.Write(list14[i] + " ");
            }
            Console.WriteLine();
            Console.WriteLine("----------------------");
            Console.WriteLine();

            //12. InsertRange(index, <danh sách chèn thêm>)
            //chèn <danh sách chèn thêm> vào vị trí index của list gốc
            List<int> list15 = new List<int>() { 100, 299, 330, 444 };
            List<int> list16 = new List<int>() { 4, 5, 6 };
            list15.InsertRange(3, list16);
            Console.WriteLine("list15: ");
            for (int i = 0; i < list15.Count; i++)
            {
                Console.Write(list15[i] + " ");
            }
            Console.WriteLine();
            Console.WriteLine("----------------------");
            Console.WriteLine();

            //13. RemoveAt(int index): Xóa phần từ tại vị trí index chỉ định
            List<int> list17 = new List<int>() { 100, 299, 330, 444 };
            list17.RemoveAt(2);

            //14. RemoveRange(int index, int count):
            //Xóa một phần của list bắt đầu từ vị trí index và có số phần tử là count
            List<int> list18 = new List<int>() { 100, 299, 330, 444 };
            list18.RemoveRange(1, 2);
            Console.WriteLine("list18: ");
            for (int i = 0; i < list18.Count; i++)
            {
                Console.Write(list18[i] + " ");
            }
            Console.WriteLine();
            Console.WriteLine("----------------------");
            Console.WriteLine();

            //15. Reverse(): Đảo ngược thứ tự phần tử trong list
            List<int> list19 = new List<int>() { 100, 299, 330, 444 };
            list19.Reverse();

            //16. Sort(): sắp xếp tăng dần
            List<int> list20 = new List<int>() { 100, 299, 330, 444 };
            list20.Sort();

            //17. BinarySearch:
            list20.BinarySearch(2);

            //18. Max, Min
            int SoMax = list20.Max();
            int SoMin = list20.Min();

            Console.ReadKey();
        }
    }
}
