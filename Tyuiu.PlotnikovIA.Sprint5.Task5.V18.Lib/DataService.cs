using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;
using System.Globalization;

namespace Tyuiu.PlotnikovIA.Sprint5.Task5.V18.Lib
{
    public class DataService : ISprint5Task5V18
    {
        // Точное имя метода из интерфейса
        public double LoadFromDataFile(string path)
        {
            string content = File.ReadAllText(path);

            // Разбиваем текст на токены
            string[] tokens = content.Split(new char[] { ' ', '\n', '\r', '\t', ';' }, StringSplitOptions.RemoveEmptyEntries);

            double product = 1;
            bool found = false;

            foreach (string token in tokens)
            {
                string normalized = token.Replace(",", ".");

                if (double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out double val))
                {
                    // Округляем до 3 знаков
                    val = Math.Round(val, 3);

                    // Берем модуль числа, чтобы проверять отрицательные значения (-15 тоже двузначное)
                    double absVal = Math.Abs(val);

                    // Условие "двузначности": от 10 до 99.999...
                    // (Если число 100, то целая часть уже трехзначная)
                    if (absVal >= 10.0 && absVal < 100.0)
                    {
                        product *= val;
                        found = true;
                    }
                }
            }

            // Итоговый результат округляем до 3 знаков
            return found ? Math.Round(product, 3) : 0;
        }
    }
}