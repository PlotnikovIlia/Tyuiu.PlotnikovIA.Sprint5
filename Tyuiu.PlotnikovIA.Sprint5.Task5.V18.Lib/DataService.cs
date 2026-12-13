using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;
using System.Globalization;

namespace Tyuiu.PlotnikovIA.Sprint5.Task5.V18.Lib
{
    public class DataService : ISprint5Task5V18
    {
        public double LoadFromDataFile(string path)
        {
            // Читаем весь текст из файла
            string content = File.ReadAllText(path);

            // Разбиваем текст на отдельные токены (числа)
            string[] tokens = content.Split(new char[] { ' ', '\n', '\r', '\t', ';' }, StringSplitOptions.RemoveEmptyEntries);

            double product = 1;
            bool foundTwoDigit = false;

            foreach (string token in tokens)
            {
                // Заменяем запятую на точку для корректного парсинга
                string normalizedToken = token.Replace(",", ".");

                // Пытаемся преобразовать в число
                if (double.TryParse(normalizedToken, NumberStyles.Any, CultureInfo.InvariantCulture, out double val))
                {
                    // Округляем до 3 знаков
                    val = Math.Round(val, 3);

                    // Проверяем, является ли число целым (нет дробной части)
                    // и является ли оно двузначным (от 10 до 99 или от -99 до -10)
                    if (val % 1 == 0)
                    {
                        int intVal = (int)val;
                        if ((intVal >= 10 && intVal <= 99) || (intVal <= -10 && intVal >= -99))
                        {
                            product *= intVal;
                            foundTwoDigit = true;
                        }
                    }
                }
            }

            // Если двузначных чисел не найдено, возвращаем 0
            return foundTwoDigit ? product : 0;
        }
    }
}