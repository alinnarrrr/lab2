using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace lab2
{
    internal class Class1
    {
        public static void Run()
        {
            Console.Write("Введите количество контактов (n): ");
            int n;
            if (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
            {
                Console.WriteLine("Ошибка: введите положительное целое число.");
                return;
            }
            string filePath = "contacts.csv";
            using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.WriteLine("name;contact");
                for (int i = 1; i <= n; i++)
                {
                    Console.WriteLine("\nКонтакт #" + i + ":");
                    Console.Write("Введите имя контакта: ");
                    string name = Console.ReadLine() ?? "";
                    Console.Write("Введите контакт (телефон, email и т.д.): ");
                    string contact = Console.ReadLine() ?? "";
                    writer.WriteLine(name + ";" + contact);
                }
            }
            Console.WriteLine("\nДанные успешно сохранены в файл " + filePath);
        }
    }
}
