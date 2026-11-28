using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Types
{
    internal class Pract1
    {
        public void Start()
        {
            // Завдання 1
            Console.Write("Task 1: Enter range from: ");
            int rangeFrom = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter range to: ");
            int rangeTo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"Product: {Task1(rangeFrom, rangeTo)}");

            // Завдання 2
            Console.Write("Task 2: Enter number to check: ");
            int number = Convert.ToInt32(Console.ReadLine());
            bool result = IsFibonacci(number);
            Console.WriteLine($"Is Fibonacci: {result}");

            // Завдання 3
            Console.WriteLine("Task 3: Array Sorting");
            Console.Write("Enter array size: ");
            int size = Convert.ToInt32(Console.ReadLine());
            int[] arr = new int[size];
            for (int i = 0; i < size; i++)
            {
                Console.Write("Enter element: ");
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }

            Console.Write("Choose order (1 - Ascending, 2 - Descending): ");
            int choice = Convert.ToInt32(Console.ReadLine());

            SortArray(arr, choice);

            Console.Write("Sorted array: ");
            for (int i = 0; i < size; i++)
            {
                Console.Write(arr[i]);
                Console.Write(" ");
            }
            Console.WriteLine();

            // Завдання 4
            Console.WriteLine("Task 4: City Class Demo");
            City myCity = new City();
            myCity.InputData();
            Console.WriteLine("\nOutputting city data:");
            myCity.OutputData();

            Console.WriteLine($"Accessed via property - City Name: {myCity.CityName}");
        }

        private long Task1(int rangeFrom, int rangeTo)
        {
            long res = 1;
            for (int i = Math.Min(rangeFrom, rangeTo); i <= Math.Max(rangeFrom, rangeTo); ++i)
            {
                res *= i;
            }
            return res;
        }

        private bool IsFibonacci(int n)
        {
            if (n < 0)
            {
                return false;
            }

            int a = 0;
            int b = 1;

            if (n == a)
            {
                return true;
            }
            if (n == b)
            {
                return true;
            }

            int c = a + b;
            for (; c <= n;)
            {
                if (c == n)
                {
                    return true;
                }
                a = b;
                b = c;
                c = a + b;
            }

            return false;
        }

        private void SortArray(int[] arr, int order)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = 0; j < arr.Length - 1 - i; j++)
                {
                    if (order == 1)
                    {
                        if (arr[j] > arr[j + 1])
                        {
                            int temp = arr[j];
                            arr[j] = arr[j + 1];
                            arr[j + 1] = temp;
                        }
                    }
                    else
                    {
                        if (arr[j] < arr[j + 1])
                        {
                            int temp = arr[j];
                            arr[j] = arr[j + 1];
                            arr[j + 1] = temp;
                        }
                    }
                }
            }
        }
    }

    internal class City
    {
        public String CityName { get; set; }
        public String CountryName { get; set; }
        public int Population { get; set; }
        public int PhoneCode { get; set; }
        public String[] Districts { get; set; }

        public City()
        {
            CityName = "";
            CountryName = "";
            Population = 0;
            PhoneCode = 0;
            Districts = new String[0];
        }

        public void InputData()
        {
            Console.Write("Enter city name: ");
            CityName = Console.ReadLine();
            Console.Write("Enter country name: ");
            CountryName = Console.ReadLine();
            Console.Write("Enter population: ");
            Population = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter phone code: ");
            PhoneCode = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter number of districts: ");
            int count = Convert.ToInt32(Console.ReadLine());
            Districts = new String[count];
            for (int i = 0; i < count; i++)
            {
                Console.Write("Enter district name: ");
                Districts[i] = Console.ReadLine();
            }
        }

        public void OutputData()
        {
            Console.WriteLine($"City: {CityName}");
            Console.WriteLine($"Country: {CountryName}");
            Console.WriteLine($"Population: {Population}");
            Console.WriteLine($"Phone Code: {PhoneCode}");
            Console.Write("Districts: ");
            for (int i = 0; i < Districts.Length; i++)
            {
                Console.Write(Districts[i]);
                Console.Write(" ");
            }
            Console.WriteLine();
        }
    }
}