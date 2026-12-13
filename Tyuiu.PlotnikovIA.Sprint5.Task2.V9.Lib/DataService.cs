using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;
using System.Text;

namespace Tyuiu.PlotnikovIA.Sprint5.Task2.V9.Lib
{
    public class DataService : ISprint5Task2V9
    {
        public string SaveToFileTextData(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            string[] lines = new string[rows];

            for (int i = 0; i < rows; i++)
            {
                string[] rowElements = new string[cols];
                for (int j = 0; j < cols; j++)
                {
                    int val = matrix[i, j];

                    // Если элемент нечетный, заменяем его на 0
                    if (val % 2 != 0)
                    {
                        val = 0;
                    }

                    rowElements[j] = val.ToString();
                }

                // Формируем строку, разделяя элементы точкой с запятой (как в исходнике)
                lines[i] = string.Join(";", rowElements);
            }

            // Объединяем строки через \n для корректного CSV
            string content = string.Join("\n", lines);

            // Составляем путь строго по заданию
            string tempPath = Path.GetTempPath();
            string fileName = "OutPutFileTask2.csv";
            string fullPath = Path.Combine(tempPath, fileName);

            // Записываем в файл
            File.WriteAllText(fullPath, content);

            return fullPath;
        }
    }
}