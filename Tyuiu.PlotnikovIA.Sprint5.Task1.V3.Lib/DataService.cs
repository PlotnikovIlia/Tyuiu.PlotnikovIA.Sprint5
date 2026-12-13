using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;
using System.Globalization;

namespace Tyuiu.PlotnikovIA.Sprint5.Task1.V3.Lib
{
    public class DataService : ISprint5Task1V3
    {
        // Точное имя метода из интерфейса
        public string SaveToFileTextData(int startValue, int stopValue)
        {
            string tempPath = Path.GetTempPath();
            string fileName = "OutPutFileTask1.txt";
            string fullPath = Path.Combine(tempPath, fileName);

            string[] results = new string[stopValue - startValue + 1];
            int index = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = x + 2.5;
                double y = 0;

                // Проверка деления на ноль
                if (denominator == 0)
                {
                    y = 0;
                }
                else
                {
                    // ВАЖНО: Деление применяется только к sin(x), а не ко всему числителю
                    y = Math.Cos(2 * x) + Math.Sin(x) / denominator + 2 * x;
                }

                // Округляем до 2 знаков
                y = Math.Round(y, 2);

                // Форматируем: убираем лишние нули (1 вместо 1,00) и ставим запятую
                results[index] = y.ToString("0.##").Replace(".", ",");
                index++;
            }

            // Объединяем через \n, как ожидает платформа
            string content = string.Join("\n", results);
            File.WriteAllText(fullPath, content);

            // Возвращаем путь к файлу
            return fullPath;
        }
    }
}