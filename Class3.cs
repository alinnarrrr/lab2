using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace lab2
{
    internal class Class3
    {
        public static void Run()
        {
            Console.Write("Введите имя исходного CSV-файла (например, contacts.csv): ");
            string sourceFile = Console.ReadLine() ?? "";
            if (!File.Exists(sourceFile))
            {
                Console.WriteLine("Исходный файл не найден.");
                return;
            }
            Console.Write("Введите новую кодировку (например, utf-8, windows-1251, utf-16): ");
            string encodingName = Console.ReadLine() ?? "utf-8";
            Console.Write("Введите новый разделитель (например, , или |): ");
            string newDelimiter = Console.ReadLine() ?? ",";
            Console.Write("Введите имя нового файла (например, output.csv): ");
            string destFile = Console.ReadLine() ?? "output.csv";
            try
            {
                Encoding targetEncoding = Encoding.GetEncoding(encodingName);
                string[] lines = File.ReadAllLines(sourceFile, Encoding.UTF8);
                char oldDelimiter = (lines.Length > 0 && lines[0].Contains(";")) ? ';' : ',';
                using (StreamWriter writer = new StreamWriter(destFile, false, targetEncoding))
                {
                    foreach (string line in lines)
                    {
                        string updatedLine = line.Replace(oldDelimiter.ToString(), newDelimiter);
                        writer.WriteLine(updatedLine);
                    }
                }
                Console.WriteLine("\nФайл успешно перезаписан в " + destFile + " (кодировка: " + targetEncoding.WebName + ").");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка при обработке файла: " + ex.Message);
            }
        }
    }
}
