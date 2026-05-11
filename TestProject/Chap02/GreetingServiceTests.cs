using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TargetProject.Chap02;

namespace TestProject.Chap02
{
    [TestClass]
    public class GreetingServiceTests
    {
        [TestMethod("早朝の時間帯(代表値)ではGood Nightを返す")]
        public void Greet_ShouldReturnGreeting_WhenEarlyMorning()
        {
            GreetingService gs = new GreetingService();

            string result = gs.Greet(5);

            Assert.AreEqual("Good Night", result);
        }

        [TestMethod("朝の時間帯(代表値)ではGood Morningを返す")]
        public void Greet_ShouldReturnGreeting_WhenMorning()
        {
            GreetingService gs = new GreetingService();

            string result = gs.Greet(8);

            Assert.AreEqual("Good Morning", result);
        }

        [TestMethod("昼の時間帯(代表値)ではHelloを返す")]
        public void Greet_ShouldReturnGreeting_WhenNoon()
        {
            GreetingService gs = new GreetingService();

            string result = gs.Greet(17);

            Assert.AreEqual("Hello", result);
        }

        [TestMethod("夕方の時間帯(代表値)ではGood Eveningを返す")]
        public void Greet_ShouldReturnGreeting_WhenEvening()
        {
            GreetingService gs = new GreetingService();

            string result = gs.Greet(20);

            Assert.AreEqual("Good Evening", result);
        }

        [TestMethod("深夜の時間帯(代表値)ではGood Nightを返す")]
        public void Greet_ShouldReturnGreeting_WhenMidnight()
        {
            GreetingService gs = new GreetingService();

            string result = gs.Greet(22);

            Assert.AreEqual("Good Night", result);
        }
    }
}