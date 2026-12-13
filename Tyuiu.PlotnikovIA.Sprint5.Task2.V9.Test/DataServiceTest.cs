using Tyuiu.PlotnikovIA.Sprint5.Task2.V9.Lib;
using System.IO;

namespace Tyuiu.PlotnikovIA.Sprint5.Task2.V9.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();

            int[,] matrix = new int[,]
            {
                { 6, 8, 3 },
                { 2, 6, 8 },
                { 1, 7, 1 }
            };

            string path = ds.SaveToFileTextData(matrix);

            Assert.IsTrue(File.Exists(path));

            string content = File.ReadAllText(path);

            // Нормализуем переносы строк на случай \r\n
            content = content.Replace("\r\n", "\n");

            // Ожидаемый результат без пробелов, разделенный ; и \n
            string expected = "6;8;0\n2;6;8\n0;0;0";

            Assert.AreEqual(expected, content);
        }
    }
}
