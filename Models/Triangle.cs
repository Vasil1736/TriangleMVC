
using System;
using System.Linq;

namespace TriangleApp.Models
{
    public class Triangle
    {
        public double Side1 { get; set; }
        public double Side2 { get; set; }
        public double Side3 { get; set; }

        public Triangle()
        {
        }

        public Triangle(double side1, double side2, double side3)
        {
            Side1 = side1;
            Side2 = side2;
            Side3 = side3;
        }

        // Перевірка рівності чисел з точністю 0.001%
        public static bool Equal(double a, double b)
        {
            return Math.Abs(a - b) < Math.Abs(a) * 0.00001;
        }

        // Сторони трикутника у порядку зростання
        public double[] SortedSides()
        {
            return new[] { Side1, Side2, Side3 }.OrderBy(x => x).ToArray();
        }

        // Перевірка правильності трикутника
        public bool IsValid()
        {
            if (!double.IsFinite(Side1) ||
                !double.IsFinite(Side2) ||
                !double.IsFinite(Side3))
                return false;

            if (Side1 <= 0 || Side2 <= 0 || Side3 <= 0)
                return false;

            double[] sides = SortedSides();

            return sides[0] + sides[1] > sides[2];
        }

        // Периметр
        public double Perimeter()
        {
            return Side1 + Side2 + Side3;
        }

        // Площа за формулою Герона
        public double Area()
        {
            double p = Perimeter() / 2;

            return Math.Sqrt(
                p * (p - Side1) *
                (p - Side2) * (p - Side3)
            );
        }

        // Перевірка прямокутного трикутника
        public bool IsRightAngled()
        {
            double[] s = SortedSides();

            return Equal(
                s[0] * s[0] + s[1] * s[1],
                s[2] * s[2]
            );
        }

        // Перевірка рівностороннього трикутника
        public bool IsEquilateral()
        {
            return Equal(Side1, Side2) &&
                   Equal(Side2, Side3);
        }

        // Перевірка рівнобедреного трикутника
        public bool IsIsosceles()
        {
            return Equal(Side1, Side2) ||
                   Equal(Side1, Side3) ||
                   Equal(Side2, Side3);
        }

        // Перевірка рівності двох трикутників
        public bool IsCongruent(Triangle other)
        {
            double[] a = SortedSides();
            double[] b = other.SortedSides();

            return Equal(a[0], b[0]) &&
                   Equal(a[1], b[1]) &&
                   Equal(a[2], b[2]);
        }

        // Перевірка подібності двох трикутників
        public bool IsSimilar(Triangle other)
        {
            double[] a = SortedSides();
            double[] b = other.SortedSides();

            return Equal(a[1] / a[0], b[1] / b[0]) &&
                   Equal(a[2] / a[0], b[2] / b[0]);
        }

        // Інформація про трикутник
        public string GetInfo()
        {
            double[] s = SortedSides();
            double p = Perimeter();

            return
                "------------------------------------------------------------\n" +
                "Triangle:\n" +
                $"({Format(s[0])}, {Format(s[1])}, {Format(s[2])})\n" +
                "Reduced:\n" +
                $"({Format(s[0] / p)}, {Format(s[1] / p)}, {Format(s[2] / p)})\n\n" +
                $"Area = {Format(Area())}\n" +
                $"Perimeter = {Format(p)}\n" +
                "------------------------------------------------------------";
        }

        // Форматування чисел
        public static string Format(double value)
        {
            return value.ToString("0.####",
                System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}