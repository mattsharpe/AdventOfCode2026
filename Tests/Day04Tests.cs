using AdventOfCode2026.Solutions;

namespace AdventOfCode2026.Tests
{
    [TestClass]
    public class Day04Tests
    {
        private readonly string[] _sample = new string[]
        {
            "rgbrgbrgbr",
            "?rv",
            "o??v???y",
            "??bg?v??",
            "??b?????",
            "???"
        };
        private readonly string[] _input = File.ReadAllLines("Input/Day04.txt");

        private Day04 _day = new();

        [TestInitialize]
        public void Initialize()
        {
            _day = new Day04();
        }

        [TestMethod]
        [DataRow("rgbrgbrgbr", 3)]
        [DataRow("?rv", 2)]
        [DataRow("o??v???y", 5)]
        [DataRow("??bg?v??", 4)]
        [DataRow("??b?????", 1)]
        [DataRow("???", 1)]
        public void Part1Samples(string input, int expected)
        {
            Assert.AreEqual(expected, _day.Part1([input]));
        }

        [TestMethod]
        public void Part1Sample()
        {
            Assert.AreEqual(16, _day.Part1(_sample));
        }

        [TestMethod]
        public void Part1()
        {
            Assert.AreEqual(7984, _day.Part1(_input));
        }

        [TestMethod]
        [DataRow(16, "rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r")]
        public void Part2Sample(int expected, params string[] input)
        {
            Assert.AreEqual(expected, _day.Part2(input));
        }

        [TestMethod]
        public void Part2()
        {
            Assert.AreEqual(1999, _day.Part2(_input));
        }
    }
}
