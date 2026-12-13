using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;

namespace Tyuiu.PlotnikovIA.Sprint5.Task0.V7.Lib
{
    public class DataService : ISprint5Task0V7
    {
        public string SaveToFileTextData(int x)
        {
            // Вычисляем значение функции
            double result = -Math.Pow(x, 3) + 4 * Math.Pow(x, 2) - 1.5 * x;

            // Округляем до 3 знаков
            result = Math.Round(result, 3);

            // Формируем путь с помощью Path.Combine() и Path.GetTempPath()
            string tempPath = Path.GetTempPath();
            string fileName = "OutPutFileTask0.txt";
            string fullPath = Path.Combine(tempPath, fileName);

            // Сохраняем результат в файл
            // Используем InvariantCulture, чтобы десятичным разделителем всегда была точка
            File.WriteAllText(fullPath, result.ToString(System.Globalization.CultureInfo.InvariantCulture));

            // Возвращаем путь к файлу
            return fullPath;
        }
    }
}