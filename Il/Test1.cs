using MyProgram = HarvestApp.Program;

namespace HarvestTests
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void Test_Normal()
        {
            double result = MyProgram.CalculateHarvest(2, 3, 4, 2);

            Assert.AreEqual(24, result);
        }

        [TestMethod]
        public void Test_WithPrecision()
        {
            double result = MyProgram.CalculateHarvest(2.555, 2, 2, 2);

            Assert.AreEqual(10.22, result);
        }

        [TestMethod]
        public void Test_Zero()
        {
            double result = MyProgram.CalculateHarvest(0, 5, 5, 2);

            Assert.AreEqual(0, result);
        }

        [TestMethod]
        [ExpectedException(typeof(System.ArgumentException))]
        public void Test_Negative()
        {
            MyProgram.CalculateHarvest(-1, 2, 2, 2);
        }
    }
}