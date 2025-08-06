using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace deneme12
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Adınız Giriniz :");
            string ad = Console.ReadLine();
            Console.WriteLine("Soyadınız Giriniz :");
            string soyad = Console.ReadLine();
            Console.WriteLine("Yaşınız Giriniz :");
            int yas = Convert.ToInt32(Console.ReadLine());


            Console.WriteLine("Hoşgeldiniz: " + ad + "  " + soyad + "  " + yas);    
            Console.Read();


        }
    }
}
