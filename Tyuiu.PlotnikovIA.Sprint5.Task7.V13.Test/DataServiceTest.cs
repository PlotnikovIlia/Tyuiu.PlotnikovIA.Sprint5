using Tyuiu.PlotnikovIA.Sprint5.Task7.V13.Lib;
using System.IO;

namespace Tyuiu.PlotnikovIA.Sprint5.Task7.V13.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();

            // Создаем временный файл для теста
            string tempInputPath = Path.GetTempFileName();

            // Строка для теста: "Hello World! Привет мир! 123."
            // Строчные латинские буквы: e, l, l, o, o, r, l, d.
            // Ожидаемая строка после удаления: "H W! Привет мир! 123."
            File.WriteAllText(tempInputPath, "Hello World! Привет мир! 123.");

            // Вызываем метод
            string outputPath = ds.LoadDataAndSave(tempInputPath);

            // Проверяем, что файл создан
            Assert.IsTrue(File.Exists(outputPath));

            // Читаем содержимое
            string actualContent = File.ReadAllText(outputPath);
            string expectedContent = "H W! Привет мир! 123.";

            Assert.AreEqual(expectedContent, actualContent);

            // Удаляем временные файлы
            File.Delete(tempInputPath);
            File.Delete(outputPath);
        }
    }
}