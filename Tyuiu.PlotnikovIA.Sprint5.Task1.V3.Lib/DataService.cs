using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;
using System.Text;
using System.Globalization;

namespace Tyuiu.PlotnikovIA.Sprint5.Task1.V3.Lib
{
    public class DataService : ISprint5Task1V3
    {
        public string SaveToFileTextData(int startValue, int stopValue)
        {
            // Составляем путь строго по заданию
            string tempPath = Path.GetTempPath();
            string fileName = "OutPutFileTask1.txt";
            string fullPath = Path.Combine(tempPath, fileName);

            StringBuilder sb = new StringBuilder();

            // Формируем шапку таблицы
            sb.AppendLine("+-------+--------+");
            sb.AppendLine("|   X   |  F(X)  |");
            sb.AppendLine("+-------+--------+");

            // Табулируем функцию
            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = x + 2.5;
                double y;

                // Проверка деления на ноль
                if (denominator == 0)
                {
                    y = 0;
                }
                else
                {
                    // Вычисление значения функции
                    y = (Math.Cos(2 * x) + Math.Sin(x)) / denominator + 2 * x;
                }

                // Округляем до 2 знаков
                y = Math.Round(y, 2);

                // Добавляем строку в таблицу. 
                // Используем InvariantCulture, чтобы в файле была точка (а не запятая)
                sb.AppendFormat(CultureInfo.InvariantCulture, "| {0,5} | {1,6:F2} |\n", x, y);
            }

            sb.AppendLine("+-------+--------+");

            // Записываем всё в файл
            File.WriteAllText(fullPath, sb.ToString());

            return fullPath;
        }
    }
}