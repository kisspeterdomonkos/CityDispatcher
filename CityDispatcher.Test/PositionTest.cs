using CityDispatcher.Core.Objects;
using NUnit.Framework;

namespace CityDispatcher.Tests.Objects;

[TestFixture]
public class PositionTests
{
    [Test]
    public void DistanceTo_ReturnsCorrectDistance()
    {
        Position first = new Position(0, 0);
        Position second = new Position(4, 3);

        double distance = first.DistanceTo(second);

        Assert.That(distance, Is.EqualTo(5.0));
    }
}