using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using lab1_Bereziuk.class_laba3;
namespace UnitTest
{
    [TestClass]
    public class Calculation1Test
    {
        [TestMethod]
        public void Test_PositiveInput()
        {
            var calc = new Calculation1(2, 1, 1);
            int res = 16;
            int result = calc.Calculate();
            Assert.AreEqual(res, result);
        }

        [TestMethod]
        public void Test_AllNegative()
        {
            var calc = new Calculation1(-2, -3, -4);
            int res = 29;
            int result = calc.Calculate();
            Assert.AreEqual(res, result);
        }

        [TestMethod]
        public void Test_OneNegative()
        {
            var calc = new Calculation1(-2, 3, 4);
            int res = 25;
            int result = calc.Calculate();
            Assert.AreEqual(res, result);
        }

        [TestMethod]
        public void Test_Zeroes()
        {
            var calc = new Calculation1(0, 0, 0);
            int result = calc.Calculate();
            Assert.AreEqual(0, result);
        }
    }

    [TestClass]
    public class Calculation_abTests
    {
        [TestMethod]
        public void Test_ValidRange()
        {
            var calc = new Calculation2(1,1000);
            int res = 3;
            int result = calc.CountNums();
            Assert.AreEqual(res, result); 
        }

        [TestMethod]
        public void Test_InvalidRange()
        {
            var calc = new Calculation2(100,10);
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => {calc.CountNums();});
        }

        [TestMethod]
        public void Test_Same()
        {
            var calc = new Calculation2(2, 2);
            int res = 0;
            int result = calc.CountNums();
            Assert.AreEqual(res, result);
        }


    }
}
