using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Oop
{
    internal class Pract7
    {
        public void Run()
        {
            Array arr = new() { Data = [1, 2, 3, 4, 5] };
            String addon;
            if (arr is IMath math)
            {
                addon = $"min: {math.Min()}, max: {math.Max()}, avg: {math.Avg()}, includes 3: {math.Search(3)}";
            }
            else addon = " -- END OF MASSAGE -- ";
            if (arr is Ioutput otp)
            {
                otp.Show();
                Console.WriteLine();
                otp.Show(addon);
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("Object does not implement IOutput");
            }

            Console.WriteLine("введіть тип сотування 1 - за заростанням, 2 - за спаданням");
            string choice = Console.ReadLine();
            if (arr is ISort srt)
            {
                bool isAsc = choice == "1";
                srt.SortByParam(isAsc);
                arr.Show(isAsc ? " -- ASC -- " : " -- DESC -- ");
                Console.WriteLine();
            }
        }
    }
    interface Ioutput
    {
        void Show();
        void Show(String addon);
    }
    interface IMath
    {
        int Max();
        int Min();
        float Avg();
        bool Search(int valueToSearch);
    }
    interface ISort
    {
        void SortAsc();
        void SortDesc();
        void SortByParam(bool isAsc);
    }
    class Array : Ioutput, IMath, ISort
    {
        public int[] Data { get; set; } = [];
        public float Avg() => (float)Data.Average();
        public int Max() => Data.Max();
        public int Min() => Data.Min();
        public bool Search(int valueToSearch) => Data.Any(x => x == valueToSearch);
        public void Show()
        {
            Console.Write(String.Join(", ", Data));
        }
        public void Show(string addon)
        {
            Show();
            Console.Write(addon);
        }
        public void SortAsc()
        {
            Data.Sort();
        }
        public void SortByParam(bool isAsc)
        {
            if (isAsc) SortAsc();
            else SortDesc();
        }
        public void SortDesc()
        {
            Data.Sort((a, b) => b.CompareTo(a));
        }
    }
}
