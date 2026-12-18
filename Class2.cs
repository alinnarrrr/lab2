using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace lab2
{
    internal class Class2
    {
        public static void Run()
        {
            string filePath = "table.csv";

            if (!File.Exists(filePath))
            {
                Console.WriteLine("Файл " + filePath + " не найден! Поместите его в папку bin\\Debug.");
                return;
            }
            string[] lines = File.ReadAllLines(filePath, Encoding.Default);
            Console.WriteLine("Содержимое таблицы:\n");
            foreach (string line in lines)
            {
                string[] cells = line.Split(';');
                foreach (string cell in cells)
                {
                    Console.Write(string.Format("{0,-18}", cell));
                }
                Console.WriteLine();
            }
        }
    }
}
