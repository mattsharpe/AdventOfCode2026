using AdventOfCode2026.Solutions;

namespace AdventOfCode2026.Tests
{
    [TestClass]
    public class Day03Tests
    {
        private readonly string[] _input = File.ReadAllLines("Input/Day03.txt");

        private Day03 _day = new();

        [TestInitialize]
        public void Initialize()
        {
            _day = new Day03();
        }

        [TestMethod]
        // One square each
        [DataRow(1,
            "#...#",
            ".....",
            ".....",
            ".....",
            "#...#")]
        [DataRow(1,
            ".#..#",
            ".....",
            ".....",
            ".#..#",
            ".....")]
        [DataRow(1,
            ".....",
            ".....",
            ".##..",
            ".##..",
            ".....")]
        [DataRow(1,
            "#.###",
            ".##.#",
            "##.##",
            ".#.#.",
            ".##.#")]
        // Two squares each
        [DataRow(2,
            "#..#",
            ".##.",
            ".##.",
            "#..#")]
        [DataRow(2,
            "#...#",
            ".....",
            "..#.#",
            ".....",
            "#.#.#")]
        [DataRow(2,
            "#...#..",
            ".......",
            "..#...#",
            ".......",
            "#...#..",
            ".......",
            "..#...#")]
        [DataRow(2,
            ".##..",
            ".##.#",
            ".....",
            "#.##.",
            "..##.")]
        // Four small and one large
        [DataRow(5,
            "#.#.#",
            ".....",
            "#.#.#",
            ".....",
            "#.#.#")]
        [DataRow(30,
            "#####",
            "#####",
            "#####",
            "#####",
            "#####")]
        public void Part1Sample(int expected, params string[] input)
        {
            Assert.AreEqual(expected, _day.Part1(input));
        }

        [TestMethod]
        public void Part1()
        {
            Assert.AreEqual(380, _day.Part1(_input));
        }

        [TestMethod]
        // One square each
        [DataRow(1,
            "#...#",
            ".....",
            ".....",
            ".....",
            "#...#")]
        [DataRow(1,
            ".#...",
            "....#",
            ".....",
            "#....",
            "...#.")]
        [DataRow(1,
            "..#..",
            ".....",
            "#...#",
            ".....",
            "..#..")]
        [DataRow(1,
            "....#..",
            ".......",
            "#......",
            ".......",
            "......#",
            ".......",
            "..#....")]
        // Four small, one medium and one large
        [DataRow(6,
            "#..#..#",
            ".......",
            ".......",
            "#..#..#",
            ".......",
            ".......",
            "#..#..#")]
        [DataRow(6,
            "..#....",
            "....#..",
            ".#....#",
            "...#...",
            "#....#.",
            "..#....",
            "....#..")]
        [DataRow(5,
            "#.###",
            ".##.#",
            "##.##",
            ".#.#.",
            ".##.#")]
        [DataRow(196,
            "#######",
            "#######",
            "#######",
            "#######",
            "#######",
            "#######",
            "#######")]
        public void Part2Sample(int expected, params string[] input)
        {
            Assert.AreEqual(expected, _day.Part2(input));
        }

        [TestMethod]
        public void Part2()
        {
            Assert.AreEqual(1980, _day.Part2(_input));
        }
    }
}
