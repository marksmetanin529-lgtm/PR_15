using System;
using System.IO;

namespace PR_15
{
    internal class Program
    {
        static void WriteFile(string filepath, int count)
        {
            Random rnd = new Random();
            FileStream F1 = new FileStream(filepath, FileMode.Create);
            StreamWriter writer = new StreamWriter(F1);
            for (int i = 0; i < count; i++)
            {
                writer.Write(rnd.Next(-11, 5) + " ");
            }
            writer.Close();
        }

        static int[] ReadFile(string filepath, int count)
        {
            int[] array = null;
            string tempStr;
            Array.Resize(ref array, count);

            FileStream F2 = new FileStream(filepath, FileMode.Open);
            StreamReader reader = new StreamReader(F2);
            while ((tempStr = reader.ReadLine()) != null)
            {
                tempStr = tempStr.Trim();
                string[] text = tempStr.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < Math.Min(text.Length, array.Length); i++)
                    array[i] = Int32.Parse(text[i]);
            }
            reader.Close();
            return array;
        }

        static void HandleError(Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(ex.Message);
            Console.ForegroundColor = ConsoleColor.Black;
        }

        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Title = "Практическая работа № 15";
            Console.Clear();
            Console.WriteLine("Здравствуйте.");
            string answer;
            do
            {
                string filepath = String.Empty;
                int count = 0;
                double A = 0;
                int result = 0;
                try
                {
                    Console.WriteLine("Укажите путь сохранения файла, \n\tнапример: D:\\Documents\\2ИСП\\PR15.txt");
                    filepath = Console.ReadLine();

                    Console.Write("Введите количество чисел: ");
                    count = Int32.Parse(Console.ReadLine());
                    if (count <= 0)
                    {
                        throw new FormatException("Количество чисел должно быть больше нуля.");
                    }
                    Console.Write("Введите число A: ");
                    A = Convert.ToDouble(Console.ReadLine());

                    WriteFile(filepath, count);

                    int[] array = ReadFile(filepath, count);

                    Console.WriteLine($"\nСодержимое файла {filepath}");
                    for (int i = 0; i < array.Length; i++)
                        Console.WriteLine(array[i]);

                    for (int i = 0; i < array.Length; i++)
                    {
                        if (array[i] > 0 && array[i] <= A)
                        {
                            result++;
                        }
                    }
                    Console.WriteLine("Количество элементов: " + result);
                }
                catch (IOException ioEx)
                {
                    HandleError(ioEx);
                }
                catch (FormatException fEx)
                {
                    HandleError(fEx);
                }
                catch (Exception ex)
                {
                    HandleError(ex);
                }
                Console.Write("Повторить программу? (1 - да, любая другая клавиша - нет): ");
                answer = Console.ReadLine();
            } while (answer == "1");
            Console.ReadKey();
        }
    }
}