using AdventOfCode2026.Solutions;

namespace AdventOfCode2026.Tests
{
    [TestClass]
    public class Day05Tests
    {
        private readonly string _sample = "[9] [*9] [/2] [1->9] [oct] [bksp]";
        private readonly string _input = File.ReadAllText("Input/Day05.txt");

        private Day05 _day = new();

        [TestInitialize]
        public void Initialize()
        {
            _day = new Day05();
        }

        [TestMethod]
        public void Part1Sample()
        {
            Assert.AreEqual(4268, _day.Part1(_sample));
        }

        [TestMethod]
        public void Part1()
        {
            Assert.AreEqual(19034, _day.Part1(_input));
        }

        [TestMethod]
        public void Part2Sample()
        {
            Assert.AreEqual(35332647, _day.Part2(_sample));
        }

        [TestMethod]
        public void Part2()
        {
            Assert.AreEqual(41401153, _day.Part2(_input));
        }
    }
}
