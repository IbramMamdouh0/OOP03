using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_OOP03_Part03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Duration D1 = new Duration(1, 10, 15);
            Console.WriteLine(D1);

            Duration D2 = new Duration(7800);
            Console.WriteLine(D2);

            Duration D3 = new Duration(666);
            Console.WriteLine(D3);

            D3 = D1 + D2;
            Console.WriteLine("D1 + D2 = " + D3);

            D3 = D1 + 7800;
            Console.WriteLine("D1 + 7800 = " + D3);

            D3 = 666 + D3;
            Console.WriteLine("666 + D3 = " + D3);

            D3 = ++D1;
            Console.WriteLine("++D1 = " + D3);

            D3 = --D2;
            Console.WriteLine("--D2 = " + D3);

            Console.WriteLine(D1 > D2 ? "D1 > D2" : "D1 <= D2");

            if (D1) Console.WriteLine("D1 is true (not zero)");

            DateTime dt = (DateTime)D1;
            Console.WriteLine("DateTime from D1: " + dt);
        }
    }
}
