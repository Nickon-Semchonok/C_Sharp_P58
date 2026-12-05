using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Types
{
    internal class Pract3
    {
        public void Run()
        {
            Task1();
            Console.WriteLine(" ");
            Task2();
            Console.WriteLine(" ");
            Task3();
            Console.WriteLine(" ");
            Task4();
            Console.WriteLine(" ");
            Task5();
        }
        private void Task1()
        {
            Console.Write("How many numbers in series? ");
            int n = Convert.ToInt32(Console.ReadLine()!);
            Console.Write("Odd numbers: ");
            Console.Write(String.Join(' ', Generators.OddNumbers.Generate(n)));
        }
        private void Task2()
        {
            Console.Write("How many numbers in series? ");
            int n = Convert.ToInt32(Console.ReadLine()!);
            Console.Write("Iven numbers: ");
            Console.Write(String.Join(' ', Generators.IvenNumders.Generate(n)));
        }
        private void Task3()
        {
            Console.Write("How many numbers in series? ");
            int n = Convert.ToInt32(Console.ReadLine()!);
            Console.Write("Fibonachi numbers: ");
            Console.Write(String.Join(' ', Generators.FibonachiNumders.Generate(n)));
        }
        private void Task4()
        {
            Console.Write("How many numbers in series? ");
            int n = Convert.ToInt32(Console.ReadLine()!);
            Console.Write("Prime numbers: ");
            Console.Write(String.Join(' ', Generators.PrimeNumbers.Generate(n)));
        }
        private void Task5()
        {
            Console.WriteLine("Triangle:");
            Shapes.Triangle.Draw(4);

            Console.WriteLine("\nRectangle:");
            Shapes.Rectangle.Draw(5, 3);

            Console.WriteLine("\nSquare:");
            Shapes.Square.Draw(4);
        }
    }
}

namespace C_Sharp_P58.Generators
{
    public class OddNumbers
    {
        static public int[] Generate(int count)
        {
            var res = new int[count];
            for (int i = 0; i < count; i++)
            {
                res[i] = 2 * i + 1;
            }
            return res;
        }
    }
    public class IvenNumders
    {
        static public int[] Generate(int count)
        {
            var res = new int[count];
            for (int i = 0; i < count; i++)
            {
                res[i] = 2 * i;
            }
            return res;
        }
    }
    public class FibonachiNumders
    {
        static public int[] Generate(int count)
        {
            var res = new int[count];
            int a = 1, b = 1;
            for (int i = 0; i < count; i++)
            {
                res[i] = a;
                (a, b) = (b, a + b);
            }
            return res;
        }
    }
    public class PrimeNumbers
    {
        static public int[] Generate(int count)
        {
            var res = new int[count];
            int found = 0;
            int candidate = 2;

            while (found < count)
            {
                if (IsPrime(candidate))
                {
                    res[found] = candidate;
                    found++;
                }
                candidate++;
            }

            return res;
        }

        static private bool IsPrime(int number)
        {
            for (int i = 2; i * i <= number; i++)
            {
                if (number % i == 0)
                    return false;
            }
            return true;
        }
    }
}

namespace C_Sharp_P58.Shapes
{
    public class Triangle
    {
        static public void Draw(int height)
        {
            for (int i = 1; i <= height; i++)
            {
                Console.WriteLine(new string('*', i));
            }
        }
    }

    public class Rectangle
    {
        static public void Draw(int width, int height)
        {
            for (int i = 0; i < height; i++)
            {
                Console.WriteLine(new string('*', width));
            }
        }
    }

    public class Square
    {
        static public void Draw(int side)
        {
            for (int i = 0; i < side; i++)
            {
                Console.WriteLine(new string('*', side));
            }
        }
    }
}
