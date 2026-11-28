using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Types
{
    internal class Classes
    {
        private int x;
        protected int y;
        public int w;

        public int X { get; set; }

        private int _y;

        public int Y
        {
            get => _y;
            set
            {
                _y = value;
                Console.WriteLine($"Зафіксована зміна Y = {value}");
            }
        }

        public int A { get; private set; }
        public int B { get => 10; }
        public int C { get; init; }
        public String TypeName { get => this.GetType().Name; }

        public Classes()
        {
            A = 10;
        }
        public Classes(int a)
        {
            A = a;
        }
        private Classes(int a, int c)
        {
            A = a;
            C = c;
        }
        public void Demo()
        {
            Console.WriteLine("Типи даних. Класи");
            Y = 10;
            Console.WriteLine(Y);
            Console.WriteLine("Type of object: " + TypeName);
        }

        class SubClass
        {
            public int Sub { get; set; }
        }
    }
}
/* Типи двних. Класи.
 * Типи даних у C# (.NET) - це об'єкти, які формуються (набираються) із
 * заданого переліку "будівельних блоків". Їх перелік та особливості
 * використання регулюються положення CTS (Common Type System)
 * - є декілька модифікаторів видності: для типів та їх частин
 *    publik, private, internal - для типів, protected - для елементів
*/
