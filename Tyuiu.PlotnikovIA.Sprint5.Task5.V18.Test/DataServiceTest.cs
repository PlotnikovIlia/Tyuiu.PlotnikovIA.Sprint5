
using Tyuiu.PlotnikovIA.Sprint5.Task5.V17.Lib;

namespace Tyuiu.PlotnikovIA.Sprint5.Task5.V17.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            string path = @"C:\DataSprint5\InPutDataFileTask5V17.txt";

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);

            DataService ds = new DataService();
            var y = ds.LoadFromDataFile(path);
            Assert.AreEqual(114.71, y);
        }
    }
}
