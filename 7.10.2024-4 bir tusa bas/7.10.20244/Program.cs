using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _7._10._20244
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Bir tuşa basınız");
            System.ConsoleKeyInfo TUS = Console.ReadKey(true);

            if (TUS.Key == ConsoleKey.Escape)
            {
                Console.WriteLine(TUS.Key.ToString() + "tuşuna basınız");
                Console.WriteLine("ADMİN ADM");
            }
        }
    }
}
