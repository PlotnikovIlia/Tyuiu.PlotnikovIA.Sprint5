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
            string tempPath = Path.GetTempFileName();

            // 10.5 и 20 - двузначные. 5 и 100.1 - не двузначные.
            File.WriteAllText(tempPath, "10.5 5 20 100.1");

            double res = ds.LoadFromDataFile(tempPath);

            // 10.5 * 20 = 210
            Assert.AreEqual(210.0, res);

            File.Delete(tempPath);
        }
    }
}