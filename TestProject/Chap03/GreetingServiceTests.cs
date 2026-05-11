using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TargetProject.Chap02;

namespace TestProject.Chap03
{
    [TestClass]
    public class GreetingServiceTests
    {
        GreetingService? gs;

        [TestInitialize]
        public void SetUp()
        {
            gs = new GreetingService();
        }

        [DataTestMethod]
        [DataRow(5,  "Good Night",    DisplayName ="テストケース1:早朝の場合")]
        [DataRow(8,  "Good Morning",  DisplayName ="テストケース1:朝の場合")]
        [DataRow(17, "Hello",         DisplayName ="テストケース1:昼の場合")]
        [DataRow(20, "Good Evening",  DisplayName ="テストケース1:夕方の場合")]
        [DataRow(22, "Good Night",    DisplayName ="テストケース1:深夜の場合")]
        public void Greet_ShouldReturnGreeting_WhenEarlyMorning(int hour, string expected)
        {
            GreetingService gs = new GreetingService();

            string result = gs.Greet(hour);

            Assert.AreEqual(expected, result);
        }
    }
}