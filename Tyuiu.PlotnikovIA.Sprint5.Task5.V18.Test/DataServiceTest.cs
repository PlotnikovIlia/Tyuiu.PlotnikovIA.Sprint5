using Tyuiu.PlotnikovIA.Sprint5.Task5.V18.Lib;
using System.IO;

namespace Tyuiu.PlotnikovIA.Sprint5.Task5.V18.Test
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

            // Записываем тестовый набор: 10, 20, 99 (двузначные), 5 (однозначное), 3.14159 (вещественное), 100 (трехзначное)
            File.WriteAllText(tempPath, "10 5 20 3.14159 99 100");

            // Вызываем метод
            double res = ds.LoadFromDataFile(tempPath);

            // Ожидаемое произведение: 10 * 20 * 99 = 19800
            Assert.AreEqual(19800, res);

            // Удаляем временный файл
            File.Delete(tempPath);
        }
    }
}
