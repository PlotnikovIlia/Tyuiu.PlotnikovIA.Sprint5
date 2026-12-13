using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;

namespace Tyuiu.PlotnikovIA.Sprint5.Task3.V22.Lib
{
    public class DataService : ISprint5Task3V22
    {
        public string SaveToFileTextData(int x)
        {
            // Вычисляем значение функции
            double result = Math.Pow(1 - x, 2) / (-3.0 * x);

            // Округляем до 3 знаков
            result = Math.Round(result, 3);

            // Формируем путь с помощью Path.Combine() и Path.GetTempPath()
            string tempPath = Path.GetTempPath();
            string fileName = "OutPutFileTask3.bin";
            string fullPath = Path.Combine(tempPath, fileName);

            // Записываем в бинарный файл
            using (BinaryWriter writer = new BinaryWriter(File.Open(fullPath, FileMode.Create)))
            {
                writer.Write(result);
            }

            // Возвращаем путь к файлу
            return fullPath;
        }
    }
}