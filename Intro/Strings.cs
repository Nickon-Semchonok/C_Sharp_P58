using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Intro
{
    internal class Strings
    {
        public void Run()
        {
            String str = "";
            Random rnd = new();
            const int N = 10;
            for(int i = 0; i < N; i++)
            {
                str += (char)rnd.Next(32, 127);
            }
            Console.WriteLine(str);

            StringBuilder sb = new();
            for(int i = 0; i < N; i++)
            {
                sb.Append((char)rnd.Next(32, 127));
            }
            str = sb.ToString();
            Console.WriteLine(str);

            char[] chars = new char[N];
            for (int i = 0; i < N; i++)
            {
                chars[i] = (char)rnd.Next(32, 127);
            }
            str = new String(chars);
            Console.WriteLine(str);
            Console.WriteLine(chars.ToString());
            Console.WriteLine("----------------");
            str = "Hello, world!";
            Console.WriteLine(str[1]);
            Console.WriteLine(str[1..10]);
            Console.WriteLine(str[..10]);
            Console.WriteLine(str[1..]);
            Console.WriteLine(str[..^1]);

            Console.WriteLine($"Випвдкове значення {rnd.Next()}");
            Console.WriteLine($"{str[..10]}{str[11..]}");

            Console.WriteLine($"{str[..10]}**{str[10..]}");

        }
    }
}
