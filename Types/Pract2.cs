using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Types
{
    internal class Pract2
    {
        public void Start()
        {
            Console.WriteLine("Практика ч.2");
            StartTask1();
            StartTask2();
            StartTask3();
            StartTask4();
            StartTask5();
        }

        public void StartTask1()
        {
            try
            {
                Task1();
            }
            catch (NullReferenceException ex)
            {
                Console.WriteLine($"Exception error: {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Procession error: {ex.Message}");
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"Evaluation error: {ex.Message}");
            }
        }
        public void Task1()
        {
            Console.Write("Enter number and press Enter: ");
            String? numString = Console.ReadLine();
            if (numString == null)
            {
                throw new NullReferenceException("NULL got as ReadLine");
            }
            if (numString.Length == 0)
            {
                throw new FormatException("Empty string conversion impossible");
            }
            long res = 0;
            foreach (char c in numString)
            {
                int digit = (int)(c - '0');
                if (digit < 0 || digit > 9)
                {
                    throw new FormatException($"Non-Digit Symbol '{c}' (code{(int)c}) detectoin");
                }
                res = res * 10 + digit;
                if (res > int.MaxValue)
                {
                    throw new OverflowException("Intered overflow: number too big");
                }
            }
            Console.WriteLine($"Integer value: {res}");
        }

        public void StartTask2()
        {
            try
            {
                Task2();
            }
            catch (NullReferenceException ex)
            {
                Console.WriteLine($"Exception error: {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Procession error: {ex.Message}");
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"Evaluation error: {ex.Message}");
            }
        }

        public void Task2()
        {
            Console.Write("Enter binary number and press Enter: ");
            String? binString = Console.ReadLine();
            if (binString == null)
            {
                throw new NullReferenceException("NULL got as ReadLine");
            }
            if (binString.Length == 0)
            {
                throw new FormatException("Empty string conversion impossible");
            }
            long res = 0;
            foreach (char c in binString)
            {
                int bit = (int)(c - '0');
                if (bit < 0 || bit > 1)
                {
                    throw new FormatException($"Non-Binary Symbol '{c}' (code{(int)c}) detection");
                }
                res = res * 2 + bit;
                if (res > int.MaxValue)
                {
                    throw new OverflowException("Integer overflow: number too big");
                }
            }
            Console.WriteLine($"Integer value: {res}");
        }

        public void StartTask3()
        {
            try
            {
                Task3();
            }
            catch (NullReferenceException ex)
            {
                Console.WriteLine($"Exception error: {ex.Message}");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"ArgumentOutOfRangeException: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"ArgumentException: {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Procession error: {ex.Message}");
            }
        }

        public void Task3()
        {
            Console.Write("Enter card number: ");
            String? cardNumber = Console.ReadLine();
            Console.Write("Enter owner full name: ");
            String? ownerName = Console.ReadLine();
            Console.Write("Enter CVC: ");
            String? cvcString = Console.ReadLine();
            Console.Write("Enter expiration month (1-12): ");
            String? monthString = Console.ReadLine();
            Console.Write("Enter expiration year: ");
            String? yearString = Console.ReadLine();

            int cvc = ParsePositiveInt(cvcString, nameof(cvcString));
            int month = ParsePositiveInt(monthString, nameof(monthString));
            int year = ParsePositiveInt(yearString, nameof(yearString));

            CreditCard card = new CreditCard(cardNumber, ownerName, cvc, month, year);
            Console.WriteLine($"Card: {card.CardNumber}, Owner: {card.OwnerName}, CVC: {card.Cvc}, Expires: {card.ExpirationMonth}/{card.ExpirationYear}");
        }

        private int ParsePositiveInt(String? input, String argName)
        {
            if (input == null)
            {
                throw new NullReferenceException("NULL got as ReadLine");
            }
            if (input.Length == 0)
            {
                throw new FormatException("Empty string conversion impossible");
            }
            long res = 0;
            foreach (char c in input)
            {
                int digit = (int)(c - '0');
                if (digit < 0 || digit > 9)
                {
                    throw new FormatException($"Non-Digit Symbol '{c}' (code{(int)c}) detection");
                }
                res = res * 10 + digit;
                if (res > int.MaxValue)
                {
                    throw new OverflowException("Integer overflow: number too big");
                }
            }
            if (res <= 0)
            {
                throw new ArgumentOutOfRangeException(argName, $"Argument '{argName}' must be positive");
            }
            return (int)res;
        }

        public void StartTask4()
        {
            try
            {
                Task4();
            }
            catch (NullReferenceException ex)
            {
                Console.WriteLine($"Exception error: {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Procession error: {ex.Message}");
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"Evaluation error: {ex.Message}");
            }
        }

        public void Task4()
        {
            Console.Write("Enter expression (only integers and *): ");
            String? exprString = Console.ReadLine();
            if (exprString == null)
            {
                throw new NullReferenceException("NULL got as ReadLine");
            }
            if (exprString.Length == 0)
            {
                throw new FormatException("Empty string conversion impossible");
            }

            long total = 1;
            long current = 0;
            bool hasCurrentDigit = false;

            foreach (char c in exprString)
            {
                if (c == '*')
                {
                    if (!hasCurrentDigit)
                    {
                        throw new FormatException("Missing number around '*' operator");
                    }
                    total *= current;
                    if (total > int.MaxValue)
                    {
                        throw new OverflowException("Integer overflow: number too big");
                    }
                    current = 0;
                    hasCurrentDigit = false;
                }
                else
                {
                    int digit = (int)(c - '0');
                    if (digit < 0 || digit > 9)
                    {
                        throw new FormatException($"Non-Digit Symbol '{c}' (code{(int)c}) detection");
                    }
                    current = current * 10 + digit;
                    if (current > int.MaxValue)
                    {
                        throw new OverflowException("Integer overflow: number too big");
                    }
                    hasCurrentDigit = true;
                }
            }

            if (!hasCurrentDigit)
            {
                throw new FormatException("Expression cannot end with '*' operator");
            }

            total *= current;
            if (total > int.MaxValue)
            {
                throw new OverflowException("Integer overflow: number too big");
            }

            Console.WriteLine($"Integer value: {(int)total}");
        }

        public void StartTask5()
        {
            try
            {
                Task5();
            }
            catch (NullReferenceException ex)
            {
                Console.WriteLine($"Exception error: {ex.Message}");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"ArgumentOutOfRangeException: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"ArgumentException: {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Procession error: {ex.Message}");
            }
            catch (OverflowException ex)
            {
                Console.WriteLine($"Evaluation error: {ex.Message}");
            }
        }

        public void Task5()
        {
            Console.Write("Enter employee name: ");
            String? name = Console.ReadLine();
            Console.Write("Enter fixed salary: ");
            int fixedSalary = ParsePositiveInt(Console.ReadLine(), nameof(fixedSalary));
            Console.Write("Enter hourly rate: ");
            int hourlyRate = ParsePositiveInt(Console.ReadLine(), nameof(hourlyRate));
            Console.Write("Enter hours worked: ");
            int hoursWorked = ParsePositiveInt(Console.ReadLine(), nameof(hoursWorked));
            Console.Write("Enter bonus: ");
            int bonus = ParsePositiveInt(Console.ReadLine(), nameof(bonus));

            Employee emp = new Employee(name);

            (int Salary, String Note) fixedRes = emp.CalculateSalary(fixedSalary);
            Console.WriteLine($"Employee: {emp.Name}, Salary: {fixedRes.Salary}, Note: {fixedRes.Note}");

            (int Salary, String Note) hourlyRes = emp.CalculateSalary(hourlyRate, hoursWorked);
            Console.WriteLine($"Employee: {emp.Name}, Salary: {hourlyRes.Salary}, Note: {hourlyRes.Note}");

            (int Salary, String Note) bonusRes = emp.CalculateSalary(fixedSalary, bonus, true);
            Console.WriteLine($"Employee: {emp.Name}, Salary: {bonusRes.Salary}, Note: {bonusRes.Note}");
        }
    }

    internal class CreditCard
    {
        public String CardNumber;
        public String OwnerName;
        public int Cvc;
        public int ExpirationMonth;
        public int ExpirationYear;

        public CreditCard(String? cardNumber, String? ownerName, int cvc, int expirationMonth, int expirationYear)
        {
            if (cardNumber == null)
            {
                throw new NullReferenceException("NULL got as ReadLine");
            }
            if (cardNumber.Length != 16)
            {
                throw new FormatException("Card number must be 16 characters long");
            }
            foreach (char c in cardNumber)
            {
                int digit = (int)(c - '0');
                if (digit < 0 || digit > 9)
                {
                    throw new FormatException($"Non-Digit Symbol '{c}' (code{(int)c}) detection");
                }
            }

            if (ownerName == null)
            {
                throw new NullReferenceException("NULL got as ReadLine");
            }
            if (ownerName.Length == 0)
            {
                throw new ArgumentException("Owner name cannot be empty");
            }

            if (cvc < 100 || cvc > 999)
            {
                throw new ArgumentOutOfRangeException(nameof(cvc), "CVC must be between 100 and 999");
            }

            if (expirationMonth < 1 || expirationMonth > 12)
            {
                throw new ArgumentOutOfRangeException(nameof(expirationMonth), "Expiration month must be between 1 and 12");
            }

            if (expirationYear <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(expirationYear), "Expiration year must be positive");
            }

            CardNumber = cardNumber;
            OwnerName = ownerName;
            Cvc = cvc;
            ExpirationMonth = expirationMonth;
            ExpirationYear = expirationYear;
        }
    }

    internal class Employee
    {
        public String Name;

        public Employee(String? name)
        {
            if (name == null)
            {
                throw new NullReferenceException("NULL got as ReadLine");
            }
            if (name.Length == 0)
            {
                throw new ArgumentException("Employee name cannot be empty");
            }
            Name = name;
        }

        public (int Salary, String Note) CalculateSalary(int fixedSalary)
        {
            if (fixedSalary <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(fixedSalary), "Fixed salary must be positive");
            }
            return (fixedSalary, "фіксована ставка");
        }

        public (int Salary, String Note) CalculateSalary(int hourlyRate, int hoursWorked)
        {
            if (hourlyRate <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(hourlyRate), "Hourly rate must be positive");
            }
            if (hoursWorked <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(hoursWorked), "Hours worked must be positive");
            }
            long total = (long)hourlyRate * hoursWorked;
            if (total > int.MaxValue)
            {
                throw new OverflowException("Integer overflow: number too big");
            }
            return ((int)total, "годинний тариф");
        }

        public (int Salary, String Note) CalculateSalary(int baseSalary, int bonus, bool withBonus)
        {
            if (!withBonus)
            {
                return CalculateSalary(baseSalary);
            }
            if (baseSalary <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(baseSalary), "Base salary must be positive");
            }
            if (bonus <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(bonus), "Bonus must be positive");
            }
            long total = (long)baseSalary + bonus;
            if (total > int.MaxValue)
            {
                throw new OverflowException("Integer overflow: number too big");
            }
            return ((int)total, "з урахуванням премій");
        }
    }
}