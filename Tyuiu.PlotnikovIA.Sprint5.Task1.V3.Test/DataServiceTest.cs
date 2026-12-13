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

            string path = ds.SaveToFileTextData(startValue, stopValue);

            Assert.IsTrue(File.Exists(path));

            string content = File.ReadAllText(path);

            // Ожидаемая строка из платформы
            string expected = "-11,22\n-8,65\n-4,76\n-6,47\n-2,98\n1\n1,82\n3,55\n6,99\n7,74\n9,03";

            // Нормализуем переносы строк на случай, если File.WriteAllText добавил \r\n
            content = content.Replace("\r\n", "\n");

            Assert.AreEqual(expected, content);
        }
    }
}