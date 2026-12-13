using Tyuiu.PlotnikovIA.Sprint5.Task3.V22.Lib;
using System.IO;

namespace Tyuiu.PlotnikovIA.Sprint5.Task3.V22.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            int x = 3;

            // Вызываем метод
            string path = ds.SaveToFileTextData(x);

            // Проверяем, что файл создан
            Assert.IsTrue(File.Exists(path));

            // Читаем значение из бинарного файла
            double actualValue;
            using (BinaryReader reader = new BinaryReader(File.Open(path, FileMode.Open)))
            {
                actualValue = reader.ReadDouble();
            }

            // Ожидаемое значение: -0.444
            Assert.AreEqual(-0.444, actualValue, 1e-3);
        }
    }
}