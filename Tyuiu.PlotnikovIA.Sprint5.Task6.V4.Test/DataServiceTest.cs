using Tyuiu.PlotnikovIA.Sprint5.Task6.V4.Lib;
using System.IO;

namespace Tyuiu.PlotnikovIA.Sprint5.Task6.V4.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();

            // Создаем временный файл для теста
            string tempPath = Path.GetTempFileName();

            // Строка для теста: "Привет, МИР! Hello World 123."
            // Заглавные русские буквы: М, И, Р (3 штуки)
            File.WriteAllText(tempPath, "Привет, МИР! Hello World 123.");

            // Вызываем метод
            int res = ds.LoadFromDataFile(tempPath);

            // Ожидаемое значение: 3
            Assert.AreEqual(3, res);

            // Удаляем временный файл
            File.Delete(tempPath);
        }
    }
}