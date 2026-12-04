using AdventOfCode2026.Solutions;

namespace AdventOfCode2026.Tests
{
    [TestClass]
    public class Day02Tests
    {
        private readonly string _input = File.ReadAllText("Input/Day02.txt");

        private Day02 _day = new();

        [TestInitialize]
        public void Initialize()
        {
            _day = new Day02();
        }

        [TestMethod]
        [DataRow("obbvb", 16)]
        [DataRow("roygbv", 11)]
        [DataRow("vbgyor", 30)]
        [DataRow("vvvvvv", 35)]        
        public void Part1Sample(string input, int expected)
        {
            Assert.AreEqual(expected, _day.Part1(input));
        }

        [TestMethod]
        public void Part1()
        {
            Assert.AreEqual(3411, _day.Part1(_input));
        }

        [TestMethod]
        [DataRow("rybryb", 32)]
        [DataRow("vrvbvg", 33)]
        [DataRow("groovyyoyo", 55)]
        [DataRow("roygbvroygbvroygbv", 103)]
        public void Part2Sample(string input, int expected)
        {
             Assert.AreEqual(expected, _day.Part2(input));
        }

        [TestMethod]
        public void Part2()
        {
            Assert.AreEqual(5623, _day.Part2(_input));
        }
    }
}
