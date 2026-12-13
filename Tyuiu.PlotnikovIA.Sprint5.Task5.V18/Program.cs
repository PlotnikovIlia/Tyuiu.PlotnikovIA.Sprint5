using Tyuiu.PlotnikovIA.Sprint5.Task5.V18.Lib;

namespace Tyuiu.PlotnikovIA.Sprint5.Task5.V18
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Плотников И. А. | НТм25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Чтение данных из файла                                            *");
            Console.WriteLine("* Задание #5                                                              *");
            Console.WriteLine("* Вариант #18                                                             *");
            Console.WriteLine("* Выполнил: Плотников Илья Алексеевич | НТм25-1                           *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан файл С:\\DataSprint5\\InPutDataFileTask5V18.txt в котором есть набор  *");
            Console.WriteLine("* значений. Найти произведение всех двузначных чисел в файле.             *");
            Console.WriteLine("* Полученный результат вывести на консоль.                                *");
            Console.WriteLine("* У вещественных значений округлить до трёх знаков после запятой.         *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            // Составляем путь с помощью Path.Combine()
            string directory = Path.Combine("C:\\", "DataSprint5");
            string fileName = "InPutDataFileTask5V18.txt";
            string fullPath = Path.Combine(directory, fileName);

            Console.WriteLine("Путь к файлу: " + fullPath);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            if (File.Exists(fullPath))
            {
                double result = ds.LoadFromDataFile(fullPath);
                Console.WriteLine("Произведение двузначных чисел: " + result);
            }
            else
            {
                Console.WriteLine("Файл не найден! Убедитесь, что он лежит по пути: " + fullPath);
            }

            Console.Read();
        }
    }
}