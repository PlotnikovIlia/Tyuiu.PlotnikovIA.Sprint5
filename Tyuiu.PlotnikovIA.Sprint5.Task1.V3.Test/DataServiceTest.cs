using Tyuiu.PlotnikovIA.Sprint5.Task1.V3.Lib;
using System.IO;

namespace Tyuiu.PlotnikovIA.Sprint5.Task1.V3.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            int startValue = -5;
            int stopValue = 5;

            // Вызываем метод
            string path = ds.SaveToFileTextData(startValue, stopValue);

            // Проверяем, что файл создан
            Assert.IsTrue(File.Exists(path));

            // Читаем содержимое файла
            string content = File.ReadAllText(path);

            // Проверяем наличие конкретных значений в таблице
            // Например, при x = 0: F(0) = (cos(0)+sin(0))/(0+2.5) + 0 = 1 / 2.5 = 0.40
            Assert.IsTrue(content.Contains("0.40"));

            // При x = 5: F(5) = (cos(10)+sin(5))/(7.5) + 10 ≈ 9.76
            Assert.IsTrue(content.Contains("9.76"));
        }
    }
}