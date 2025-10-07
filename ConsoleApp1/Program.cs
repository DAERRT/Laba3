using System;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            polovinnoe_delenie1(-3, -2.5, 0.001);
            Xordi1(-3, -2.5, 0.001);
            polovinnoe_delenie2(-3, -2, 0.001);
            Xordi2(-3, -2, 0.001);
        }

        static void polovinnoe_delenie1(double a, double b, double preblighenie)
        {
            Console.WriteLine("Метод половинного деления задание 1");
            double xk, fxk, fa, fafxk;
            for (int i = 0; i <= 100; i++)
            {
                xk = (a + b) / 2;
                fxk = 3 * Math.Pow(xk, 4) + 4 * Math.Pow(xk, 3) - 12 * Math.Pow(xk, 2) - 5;
                fa = 3 * Math.Pow(a, 4) + 4 * Math.Pow(a, 3) - 12 * Math.Pow(a, 2) - 5;
                fafxk = fa * fxk;
                if (Math.Abs(a - b) < 2 * preblighenie)
                {
                    Console.WriteLine($"Ответ: {xk} за {i} итераций");
                    break;
                }
                else
                {
                    if (fafxk > 0)
                    {
                        a = xk;
                    }
                    else
                    {
                        b = xk;
                    }
                }
            }
        }
        static void polovinnoe_delenie2(double a, double b, double preblighenie)
        {
            Console.WriteLine("Метод половинного деления задание 2");
            double xk, fxk, fa, fafxk;
            for (int i = 0; i <= 100; i++)
            {
                xk = (a + b) / 2;
                fxk = 5 * Math.Sin(xk) - xk;
                fa = 5 * Math.Sin(a) - a;
                fafxk = fa * fxk;
                if (Math.Abs(a - b) < 2 * preblighenie)
                {
                    Console.WriteLine($"Ответ: {xk} за {i} итераций");
                    break;
                }
                else
                {
                    if (fafxk > 0)
                    {
                        a = xk;
                    }
                    else
                    {
                        b = xk;
                    }
                }
            }
        }

        static void Xordi1(double a, double b, double preblighenie)
        {
            Console.WriteLine("Метод хорд задание 1");
            double xk, fxk, fa, fb, fafxk;
            for (int i = 0; i <= 100; i++)
            {
                fa = 3 * Math.Pow(a, 4) + 4 * Math.Pow(a, 3) - 12 * Math.Pow(a, 2) - 5;
                fb = 3 * Math.Pow(b, 4) + 4 * Math.Pow(b, 3) - 12 * Math.Pow(b, 2) - 5;
                xk = a - ((fa * (b - a)) / (fb - fa));
                fxk = 3 * Math.Pow(xk, 4) + 4 * Math.Pow(xk, 3) - 12 * Math.Pow(xk, 2) - 5;
                fafxk = fa * fxk;
                if (Math.Abs(fxk) < preblighenie)
                {
                    Console.WriteLine($"Ответ: {xk} за {i} итераций");
                    break;
                }
                else
                {
                    if (fafxk > 0)
                    {
                        a = xk;
                    }
                    else
                    {
                        b = xk;
                    }
                }
            }
        }

        static void Xordi2(double a, double b, double preblighenie)
        {
            Console.WriteLine("Метод хорд задание 2");
            double xk, fxk, fa, fb, fafxk;
            for (int i = 0; i <= 100; i++)
            {
                fa = 5 * Math.Sin(a) - a;
                fb = 5 * Math.Sin(b) - b;
                xk = a - ((fa * (b - a)) / (fb - fa));
                fxk = 5 * Math.Sin(xk) - xk;
                fafxk = fa * fxk;
                if (Math.Abs(fxk) < preblighenie)
                {
                    Console.WriteLine($"Ответ: {xk} за {i} итераций");
                    break;
                }
                else
                {
                    if (fafxk > 0)
                    {
                        a = xk;
                    }
                    else
                    {
                        b = xk;
                    }
                }

            }
        }
    }
}
