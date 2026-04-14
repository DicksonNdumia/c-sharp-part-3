using System;

namespace MathMethods

{
    class Program
    {
        static void Main(string[] args)
        {

            var x = 3.99;
            var y = 3;

            //Power method
            var z = Math.Pow(x, 3);
            Console.WriteLine(z);
            
            //Square root method
            var a = Math.Sqrt(x);
            Console.WriteLine(a);
            
            //Abstracts Method
            var b = Math.Abs(x);
            Console.WriteLine(b);
            
            //Rounding off
            var c = Math.Round(x);
            Console.WriteLine(c);
            
            
            //Ceiling Method
            var d = Math.Ceiling(x);
            Console.WriteLine(d);
            
            //Floor Method
            var e = Math.Floor(x);
            Console.WriteLine(e);
            //Finding the maximum methods
            var f = Math.Max(x, y);
            Console.WriteLine(f);
            
            //Finding the minimum
            var g = Math.Min(x, y);
            Console.WriteLine(g);
            
            

        }
    }
}