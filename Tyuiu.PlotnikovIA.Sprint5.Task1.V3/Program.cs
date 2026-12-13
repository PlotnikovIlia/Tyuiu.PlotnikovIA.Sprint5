using Tyuiu.PlotnikovIA.Sprint5.Task1.V3.Lib;

namespace Tyuiu.PlotnikovIA.Sprint5.Task1.V3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Плотников И. А. | НТм25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Файловые операции (табулирование)                                 *");
            Console.WriteLine("* Задание #1                                                              *");
            Console.WriteLine("* Вариант #3                                                              *");
            Console.WriteLine("* Выполнил: Плотников Илья Алексеевич | НТм25-1                           *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дана функция F(x) = cos(2x) + sin(x) / (x + 2,5) + 2x.                  *");
            Console.WriteLine("* Произвести табулирование на диапазоне [-5; 5] с шагом 1.                *");
            Console.WriteLine("* Проверить деление на ноль. Результат сохранить в текстовый файл         *");
            Console.WriteLine("* OutPutFileTask1.txt и вывести на консоль в таблицу.                     *");
            Console.WriteLine("* Значения округлить до двух знаков после запятой.                        *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            int startValue = -5;
            int stopValue = 5;

            Console.WriteLine($"Начало отрезка: {startValue}");
            Console.WriteLine($"Конец отрезка: {stopValue}");
            Console.WriteLine($"Шаг: 1");

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            // Вызываем метод, который возвращает путь к сохраненному файлу
            string path = ds.SaveToFileTextData(startValue, stopValue);

            // Читаем файл и выводим его содержимое (таблицу) на консоль
            string tableContent = System.IO.File.ReadAllText(path);
            Console.WriteLine(tableContent);

            Console.WriteLine("Файл сохранен по пути: " + path);

            Console.Read();
        }
    }
}