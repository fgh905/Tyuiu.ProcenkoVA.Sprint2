using Tyuiu.ProcenkoVA.Sprint2.Task4.V30.Lib;

namespace Tyuiu.ProcenkoVA.Sprint2.Task4.V30.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            double x = 2;
            double y = 1;
            double res = ds.Calculate(x, y);
            double wait = 7;
            Assert.AreEqual(wait, res);
        }

        [TestMethod]
        public void ValidExpression2()
        {
            DataService ds = new DataService();
            double x = 1;
            double y = 5;
            double res = ds.Calculate(x, y);
            double wait = 7;
            Assert.AreEqual(wait, res);
        }
    }
}
