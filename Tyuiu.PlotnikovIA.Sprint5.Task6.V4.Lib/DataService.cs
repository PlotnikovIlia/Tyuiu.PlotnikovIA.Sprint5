using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;

namespace Tyuiu.PlotnikovIA.Sprint5.Task6.V4.Lib
{
    public class DataService : ISprint5Task6V4
    {
        public int LoadFromDataFile(string path)
        {
            // Читаем весь текст из файла
            string text = File.ReadAllText(path);

            int count = 0;

            foreach (char c in text)
            {
                // Проверяем, является ли символ заглавной русской буквой.
                // Проверка (c >= 'А' && c <= 'Я') покрывает весь алфавит, кроме буквы 'Ё'.
                if (char.IsUpper(c) && ((c >= 'А' && c <= 'Я') || c == 'Ё'))
                {
                    count++;
                }
            }

            return count;
        }
    }
}