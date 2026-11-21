using System.Text;

namespace C_Sharp_P58
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("Платформа Microsoft .NET та мова програмування C#");
            new Intro.VarsTypes().Run();
        }
    }
}
/*
Платформа Microsoft .NET та мова програмування C#
C# (C-Sharp) - мова 4 покоління (4GL), що базуєься на платформі .NET
Загальна ідея:
програмамовою C# компілюеться (транслюється) до проміжної мови
 MSIL (Microsoft Intermediete Language), схожую на Асемблер
Цей файл з проміжним байт-кодом є виконавчим (.exe) і опрацьовується 
платформую, яка "на льоту" ( just in time, JIT) докомпіловує його
до процесорного коду, який реально виконується.

                      .NET
C# (text) --> MSIL --> JIT ---> CPU

Така схема виконвння дозволяє зробити мову програмування придотною
для різних операційних платформ (Windows, Linux, Mac, Android тощо)
для яких випускаються різні збірки .NET, які приймають однакові програми.
*/
