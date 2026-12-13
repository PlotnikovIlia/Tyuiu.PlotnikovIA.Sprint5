using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;
using System.Text;

namespace Tyuiu.PlotnikovIA.Sprint5.Task7.V13.Lib
{
    public class DataService : ISprint5Task7V13
    {
        public string LoadDataAndSave(string path)
        {
            // Читаем исходный текст из файла
            string inputText = File.ReadAllText(path);

            // Используем StringBuilder для эффективного формирования новой строки
            StringBuilder sb = new StringBuilder();

            foreach (char c in inputText)
            {
                // Проверяем: если символ не является строчной латинской буквой (a-z)
                if (!(c >= 'a' && c <= 'z'))
                {
                    sb.Append(c);
                }
            }

            // Составляем путь для выходного файла (временная папка)
            string tempPath = Path.GetTempPath();
            string fileName = "OutPutDataFileTask7V13.txt";
            string fullPath = Path.Combine(tempPath, fileName);

            // Записываем результат в новый файл
            File.WriteAllText(fullPath, sb.ToString());

            // Возвращаем путь к созданному файлу
            return fullPath;
        }
    }
}