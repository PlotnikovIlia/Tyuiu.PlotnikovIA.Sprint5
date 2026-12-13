using Tyuiu.PlotnikovIA.Sprint5.Task4.V5.Lib;

namespace Tyuiu.PlotnikovIA.Sprint5.Task4.V5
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
            Console.WriteLine("* Задание #4                                                              *");
            Console.WriteLine("* Вариант #5                                                              *");
            Console.WriteLine("* Выполнил: Плотников Илья Алексеевич | НТм25-1                           *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан файл С:\\DataSprint5\\InPutDataFileTask4V0.txt, в котором есть       *");
            Console.WriteLine("* вещественное значение. Прочитать значение из файла и подставить вместо  *");
            Console.WriteLine("* Х в формуле y = 4.26x / sin(x). Вычислить значение (округлить до трёх   *");
            Console.WriteLine("* знаков после запятой) и вернуть полученный результат на консоль.        *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            // Составляем путь с помощью Path.Combine()
            string directory = Path.Combine("C:", "DataSprint5");
            string fileName = "InPutDataFileTask4V0.txt";
            string fullPath = Path.Combine(directory, fileName);

            Console.WriteLine("Путь к файлу: " + fullPath);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            // Проверка существования файла (на случай, если он не создан)
            if (File.Exists(fullPath))
            {
                double result = ds.LoadFromDataFile(fullPath);
                Console.WriteLine("Значение функции: " + result);
            }
            else
            {
                Console.WriteLine("Файл не найден! Убедитесь, что он лежит по пути: " + fullPath);
            }

            Console.Read();
        }
    }
}