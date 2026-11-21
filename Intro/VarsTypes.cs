using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Intro
{
    internal class VarsTypes // CapitalCamelCase - рекомендований стиль
    {
        public void Run() // public - повторюється з кожним методом
        {
            Console.WriteLine("Змінні та типи даних");

            int x = 10;
            System.Int32 y = x;

            int w;
            int v = default;

            Object obj1 = new object();
            Object obj2 = obj1;

            object obj3 = default;
            object obj4 = null;
            object obj5;
            obj1 = new object();
            obj2 = obj1;
        }
    }
}
