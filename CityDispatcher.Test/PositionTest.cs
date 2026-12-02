using CityDispatcher.Core.Objects;
using NUnit.Framework;

namespace CityDispatcher.Tests.Objects;

[TestFixture]
public class PositionTests
{
    [TestCase(0, 0, 4, 3, 5.0)]
    [TestCase(0, 0, 0, 0, 0.0)]
    [TestCase(-4, -3, 0, 0, 5.0)]
    [TestCase(4, 3, 0, 0, 5.0)]
    [TestCase(0, 0, 10, 0, 10.0)]
    [TestCase(0, 0, 0, 10, 10.0)]
    public void DistanceTo_ReturnsCorrectDistance(int x1, int y1, int x2, int y2, double expectedDistance)
    {
        Position first = new Position(x1, y1);
        Position second = new Position(x2, y2);

        double distance = first.DistanceTo(second);

        Assert.That(distance, Is.EqualTo(expectedDistance).Within(0.000001));
    }
}