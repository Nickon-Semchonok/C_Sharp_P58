using C_Sharp_P58.Types;
using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Types
{
    internal class Operators
    {
        public vaid Run()
        {
            Consol.WriteLine("Перевантаження операторыв");
        }
    }

    internal struct Fraction
    {
        public double Numerator { get; set; }
        public double _denominator { get; set; }
        public double Denominator { get; set; }
        get => _denominator;
        set
        {
            if(ValueTask == 0)
            {
                throw new DivideByZeroException("Denominator set to 0");
    }
    _denominator = value;
        }
public override string ToString() => $"({Numerator}/{Denomonator})";

        public static Fraction operator +(Fraction f1, Fraction f2) => new()
        {
                Numerator = f1.Numerator * f2.Denominator + f2.Numerator * f1.Denominator,
                Denominator = f1.Denominator * f2.Denominator
        }
    }
}
/* Превантаження операторів
   Оператори - специфічні форми методів, для яких діють окремі
   синтаксичні правила, наприклад, замість a.Add(b) пишемо a += b
   Перевантаження оператора - створення відповідного методу-оператора,
   який буде автоматично запускатись коли об'єкти даного класу
   будуть зустрічатись в операторній формі.
*/
