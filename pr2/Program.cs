using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr2
{

    class Complex
    {
        public double Real { get; set; }
        public double Imag { get; set; }

        public Complex(double r, double i)
        {
            Real = r;
            Imag = i;
        }

        public static Complex Add(Complex a, Complex b) =>
            new Complex(a.Real + b.Real, a.Imag + b.Imag);

        public static Complex Sub(Complex a, Complex b) =>
            new Complex(a.Real - b.Real, a.Imag - b.Imag);

        public static Complex Mul(Complex a, Complex b) =>
            new Complex(
                a.Real * b.Real - a.Imag * b.Imag,
                a.Real * b.Imag + a.Imag * b.Real
            );

        public override string ToString() => $"{Real} + {Imag}i";
    }

    class Program
    {
        static void Main()
        {
            var list = new List<Complex>
        {
            new Complex(1,2),
            new Complex(3,4),
            new Complex(5,6)
        };

           
            var sum = list.Aggregate((a, b) => Complex.Add(a, b));

            Console.WriteLine("Список чисел:");
            list.ForEach(x => Console.WriteLine(x));

            Console.WriteLine("\nСумма всех чисел: " + sum);

            var multiplied = list.Select(x => Complex.Mul(x, new Complex(2, 0)));
            Console.WriteLine("\nУмножение на 2:");
            foreach (var c in multiplied)
                Console.WriteLine(c);
        }
    }
}
