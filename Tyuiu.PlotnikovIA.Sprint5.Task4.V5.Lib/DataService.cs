using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;
using System.Globalization;

namespace Tyuiu.PlotnikovIA.Sprint5.Task4.V5.Lib
{
    public class DataService : ISprint5Task4V5
    {
        public double LoadFromDataFile(string path)
        {
            // Читаем значение из файла
            string content = File.ReadAllText(path).Trim();

            // Парсим число (заменяем запятую на точку для надежности парсинга)
            double x = double.Parse(content.Replace(",", "."), CultureInfo.InvariantCulture);

            // Вычисляем по формуле: y = 4.26 * x / sin(x)
            double y = 4.26 * x / Math.Sin(x);

            // Округляем до 3 знаков
            return Math.Round(y, 3);
        }
    }
}