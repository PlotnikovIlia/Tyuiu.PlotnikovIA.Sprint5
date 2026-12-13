using Tyuiu.PlotnikovIA.Sprint5.Task0.V7.Lib;
using System.IO;

namespace Tyuiu.PlotnikovIA.Sprint5.Task0.V7.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            int x = 4;

            // Вызываем метод
            string path = ds.SaveToFileTextData(x);

            // Проверяем, что файл создан
            Assert.IsTrue(File.Exists(path));

            // Читаем содержимое файла
            string actualContent = File.ReadAllText(path);

            // Преобразуем строку в число для безопасного сравнения (учитывая точку/запятую)
            double actualValue = double.Parse(actualContent, System.Globalization.CultureInfo.InvariantCulture);

            // Ожидаемое значение: -6
            Assert.AreEqual(-6.0, actualValue, 1e-3);
        }
    }
}