using Tyuiu.PlotnikovIA.Sprint5.Task6.V4.Lib;

namespace Tyuiu.PlotnikovIA.Sprint5.Task6.V4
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
            Console.WriteLine("* Задание #6                                                              *");
            Console.WriteLine("* Вариант #4                                                              *");
            Console.WriteLine("* Выполнил: Плотников Илья Алексеевич | НТм25-1                           *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан файл С:\\DataSprint5\\InPutDataFileTask6V4.txt в котором есть набор   *");
            Console.WriteLine("* символьных данных. Найти количество заглавных русских букв в заданной   *");
            Console.WriteLine("* строке.                                                                 *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            // Составляем путь с помощью Path.Combine()
            string directory = Path.Combine("C:\\", "DataSprint5");
            string fileName = "InPutDataFileTask6V4.txt";
            string fullPath = Path.Combine(directory, fileName);

            Console.WriteLine("Путь к файлу: " + fullPath);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            if (File.Exists(fullPath))
            {
                // Читаем текст для наглядности (первые 100 символов)
                string content = File.ReadAllText(fullPath);
                if (content.Length > 100)
                    Console.WriteLine("Текст в файле (начало): " + content.Substring(0, 100) + "...");
                else
                    Console.WriteLine("Текст в файле: " + content);

                // Вызываем метод
                int result = ds.LoadFromDataFile(fullPath);
                Console.WriteLine("\nКоличество заглавных русских букв: " + result);
            }
            else
            {
                Console.WriteLine("Файл не найден! Убедитесь, что он лежит по пути: " + fullPath);
            }

            Console.Read();
        }
    }
}