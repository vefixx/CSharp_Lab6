using Lab6.AnonymousTypes;
using Lab6.CalculatorDelegate;
using Lab6.DecoratorPattern;
using Lab6.ExtensionsMethods;
using Lab6.ProxyPattern;

namespace Lab6;



class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Выберите задание:");
        Console.WriteLine("1) Задание 1");
        Console.WriteLine("2) Задание 2");
        Console.WriteLine("3) Задание 3");
        Console.WriteLine("4) Задание 4");
        Console.WriteLine("5) Задание 5");

        string choice = IoHelper.ReadNotEmptyString("");

        switch (choice)
        {
            case "1":
                Calculator.InitTask();
                break;
            case "2":
                ExtensionsMethodsTask.InitTask();
                break;
            case "3":
                AnonymousTypesTask.InitTask();
                break;
            case "4":
                ProxyPatternTask.InitTask();
                break;
            case "5":
                DecoratorPatternTask.InitTask();
                break;
            default:
                Console.WriteLine("Некорректный номер");
                break;
        }
    }
}