using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimGiaTriLonNhatTrongMang
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int size;
            bool checkSize = false;
            do
            {
                Console.Write("Nhap kich thuoc mang (khong vuot qua 20): ");
                checkSize = int.TryParse(Console.ReadLine(), out size);
            }
            while ((size >20)||(size<0)||(checkSize == false));

            int[] mang = new int[size];
            
            
            for (int i = 0; i < size; i++) 
            {
                bool checkMang = false;
                do
                {
                    Console.Write("Nhap gia tri thu " + (i + 1) + " trong mang: ");
                    checkMang = int.TryParse(Console.ReadLine(), out mang[i]);
                }
                while (checkMang==false);
            }
            int maxMang = mang[0];
            int maxIndex = 0;
            Console.WriteLine("Các giá trị trong mang: ");
            for (int i = 0; i < size; i++) 
            {
                Console.WriteLine(mang[i]);
                if (maxMang < mang[i])
                {
                    maxMang = mang[i];
                    maxIndex = i;
                }
            }
            Console.WriteLine("Gia tri lon nhat trong mang la {0} o vi tri thu {1}",maxMang, maxIndex+1);
        }
    }
}
