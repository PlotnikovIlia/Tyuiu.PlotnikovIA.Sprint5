using Tyuiu.PlotnikovIA.Sprint5.Task4.V5.Lib;
using System.IO;

namespace Tyuiu.PlotnikovIA.Sprint5.Task4.V5.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();

            // Создаем временный файл для теста
            string tempPath = Path.GetTempPath();
            string fileName = "TestInPutDataFile.txt";
            string fullPath = Path.Combine(tempPath, fileName);

            // Записываем тестовое значение x = 1.5
            File.WriteAllText(fullPath, "1,5");

            // Вызываем метод
            double res = ds.LoadFromDataFile(fullPath);

            // При x = 1.5: y = 4.26 * 1.5 / sin(1.5) 
            // sin(1.5) ≈ 0.997495
            // y = 6.39 / 0.997495 ≈ 6.406
            Assert.AreEqual(6.406, res, 1e-3);

            // Удаляем временный файл
            File.Delete(fullPath);
        }
    }
}