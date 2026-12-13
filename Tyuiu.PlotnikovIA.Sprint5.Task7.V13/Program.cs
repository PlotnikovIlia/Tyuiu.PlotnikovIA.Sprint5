using Tyuiu.PlotnikovIA.Sprint5.Task7.V13.Lib;

namespace Tyuiu.PlotnikovIA.Sprint5.Task7.V13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Плотников И. А. | НТм25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Обработка текстовых файлов                                        *");
            Console.WriteLine("* Задание #7                                                              *");
            Console.WriteLine("* Вариант #13                                                             *");
            Console.WriteLine("* Выполнил: Плотников Илья Алексеевич | НТм25-1                           *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан файл С:\\DataSprint5\\InPutDataFileTask7V13.txt в котором есть набор  *");
            Console.WriteLine("* символьных данных. Удалить все строчные латинские буквы из файла.       *");
            Console.WriteLine("* Полученный результат сохранить в файл OutPutDataFileTask7V13.txt.       *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            // Составляем путь к исходному файлу
            string directory = Path.Combine("C:\\", "DataSprint5");
            string fileName = "InPutDataFileTask7V13.txt";
            string inputPath = Path.Combine(directory, fileName);

            Console.WriteLine("Путь к исходному файлу: " + inputPath);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            if (File.Exists(inputPath))
            {
                string outputPath = ds.LoadDataAndSave(inputPath);

                // Читаем и выводим исходный текст
                string inputContent = File.ReadAllText(inputPath);
                Console.WriteLine("Исходный текст:\n" + inputContent);

                // Читаем и выводим обработанный текст
                string outputContent = File.ReadAllText(outputPath);
                Console.WriteLine("\nТекст после удаления строчных латинских букв:\n" + outputContent);

                Console.WriteLine("\nФайл сохранен по пути: " + outputPath);
            }
            else
            {
                Console.WriteLine("Файл не найден! Убедитесь, что он лежит по пути: " + inputPath);
            }

            Console.Read();
        }
    }
}