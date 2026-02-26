using System.IO;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.GnidenkoPA.Sprint6.Task5.V8.Lib;

namespace Tyuiu.GnidenkoPA.Sprint6.Task5.V8.Test
{
    [TestClass]
    public class DataServiceTest
    {

        [TestMethod]
        public void LoadFromDataFile_EmptyFile_ReturnsEmptyArray()
        {
            string tempFile = Path.GetTempFileName();
            File.WriteAllText(tempFile, "");

            DataService ds = new DataService();
            double[] result = ds.LoadFromDataFile(tempFile);
            Assert.AreEqual(0, result.Length);

            File.Delete(tempFile);
        }

        [TestMethod]
        public void LoadFromDataFile_FileWithOnlySpaces_ReturnsEmpty()
        {
            string tempFile = Path.GetTempFileName();
            File.WriteAllText(tempFile, "   \n  \t  ");

            DataService ds = new DataService();
            double[] result = ds.LoadFromDataFile(tempFile);
            Assert.AreEqual(0, result.Length);

            File.Delete(tempFile);
        }
    }
}