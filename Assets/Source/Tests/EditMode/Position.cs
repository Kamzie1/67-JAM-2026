using System.Linq;
using NUnit.Framework;
using YANG.Core.Map;

namespace YANG.Tests
{
    [TestFixture]
    public class PositionNeighboursTests
    {
        [Test]
        public void Neighbours_AlwaysReturnsSixUniquePositions()
        {
            var positions = new[]
            {
                new Position(4, 4), // even row
                new Position(5, 4), // odd row
                new Position(0, 0),
            };

            foreach (var pos in positions)
            {
                var neighbours = pos.Neighbours().ToList();

                Assert.AreEqual(6, neighbours.Count, $"Expected 6 neighbours for {pos}");
                Assert.AreEqual(6, neighbours.Distinct().Count(),
                    $"Duplicate neighbours found for {pos}: {string.Join(", ", neighbours)}");
                Assert.IsFalse(neighbours.Contains(pos), $"{pos} should not be its own neighbour");
            }
        }

        [Test]
        public void Neighbours_AreSymmetric()
        {
            var center = new Position(4, 4);
            foreach (var n in center.Neighbours())
            {
                var reverseNeighbours = n.Neighbours().ToList();
                Assert.Contains(center, reverseNeighbours,
                    $"{n} is a neighbour of {center}, but {center} is NOT in {n}'s neighbours: {string.Join(", ", reverseNeighbours)}");
            }
        }

        [Test]
        public void Neighbours_EvenRow_EvenR()
        {
            // Even-r offset coordinates with X = row and Y = col.
            var pos = new Position(4, 4);
            var expected = new[]
            {
                new Position(4, 5), // E
                new Position(4, 3), // W
                new Position(3, 5), // NE
                new Position(3, 4), // NW
                new Position(5, 5), // SE
                new Position(5, 4), // SW
            };

            var actual = pos.Neighbours().ToList();
            CollectionAssert.AreEquivalent(expected, actual,
                $"Expected: {string.Join(", ", expected)} | Actual: {string.Join(", ", actual)}");
        }

        [Test]
        public void Neighbours_OddRow_EvenR()
        {
            var pos = new Position(5, 4);
            var expected = new[]
            {
                new Position(5, 5), // E
                new Position(5, 3), // W
                new Position(4, 4), // NE
                new Position(4, 3), // NW
                new Position(6, 4), // SE
                new Position(6, 3), // SW
            };

            var actual = pos.Neighbours().ToList();
            CollectionAssert.AreEquivalent(expected, actual,
                $"Expected: {string.Join(", ", expected)} | Actual: {string.Join(", ", actual)}");
        }

        [Test]
        public void AxialConversions_FromOddRowCenter_MatchNeighbours()
        {
            var center = new Position(5, 4);
            var directions = new[]
            {
                Direction.NorthEast,
                Direction.NorthWest,
                Direction.East,
                Direction.West,
                Direction.SouthEast,
                Direction.SouthWest,
            };
            var origin = center.ToAxial(center);

            var convertedNeighbours = directions
                .Select(direction => origin.Move(direction).ToPosition(center))
                .ToList();

            CollectionAssert.AreEquivalent(center.Neighbours().ToList(), convertedNeighbours);
        }
    }
}