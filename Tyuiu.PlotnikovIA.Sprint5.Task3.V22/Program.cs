using Tyuiu.PlotnikovIA.Sprint5.Task3.V22.Lib;
using System.IO;

namespace Tyuiu.PlotnikovIA.Sprint5.Task3.V22
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Плотников И. А. | НТм25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Бинарные файлы                                                    *");
            Console.WriteLine("* Задание #3                                                              *");
            Console.WriteLine("* Вариант #22                                                             *");
            Console.WriteLine("* Выполнил: Плотников Илья Алексеевич | НТм25-1                           *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дано выражение y(x) = (1 - x)^2 / (-3x) вычислить его значение при x = 3,*");
            Console.WriteLine("* результат сохранить в бинарный файл OutPutFileTask3.bin и вывести на    *");
            Console.WriteLine("* консоль. Округлить до трёх знаков после запятой.                        *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            int x = 3;
            Console.WriteLine("x = " + x);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            // Вызываем метод, который сохраняет результат и возвращает путь
            string path = ds.SaveToFileTextData(x);

            // Читаем результат из бинарного файла и выводим на консоль
            using (BinaryReader reader = new BinaryReader(File.Open(path, FileMode.Open)))
            {
                double result = reader.ReadDouble();
                Console.WriteLine("Значение функции: " + result);
            }

            Console.WriteLine("Файл сохранен по пути: " + path);

            Console.Read();
        }
    }
}