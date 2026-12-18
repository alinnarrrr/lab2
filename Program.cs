using System;
namespace lab2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Выберите задание для запуска (1, 2 или 3):");
            string choice = Console.ReadLine() ?? "";
            switch (choice)
            {
                case "1":
                    Class1.Run();
                    break;
                case "2":
                    Class2.Run();
                    break;
                case "3":
                    Class3.Run();
                    break;
                default:
                    Console.WriteLine("Неверный выбор.");
                    break;
            }
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}
