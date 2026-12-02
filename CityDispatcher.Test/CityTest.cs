using CityDispatcher.Core.Objects;
using CityDispatcher.Core.Objects.Enums;
using NUnit.Framework;

namespace CityDispatcher.Tests.Objects;

[TestFixture]
public class CityTests
{
    [Test]
    public void Constructor_SetsPropertiesCorrectly()
    {
        Position position = new Position(0, 0);

        City city = new City("Budapest", 1700000, position);

        Assert.That(city.Name, Is.EqualTo("Budapest"));
        Assert.That(city.Population, Is.EqualTo(1700000));
        Assert.That(city.Position, Is.EqualTo(position));
        Assert.That(city.Id, Is.Not.EqualTo(Guid.Empty));
    }

    [Test]
    public void Constructor_GeneratesUniqueIds()
    {
        City first = new City("Budapest", 1700000, new Position(0, 0));
        City second = new City("Szeged", 160000, new Position(4, 3));

        Assert.That(first.Id, Is.Not.EqualTo(second.Id));
    }

    [Test]
    public void Constructor_SupportsBusByDefault()
    {
        City city = new City("Budapest", 1700000, new Position(0, 0));

        Assert.That(city.SupportedTransportTypes,
            Does.Contain(TransportType.Bus));
    }

    [TestCase(TransportType.Train)]
    [TestCase(TransportType.Tram)]
    [TestCase(TransportType.Trolley)]
    [TestCase(TransportType.Metro)]
    public void AddTransport_AddsTransportType(
        TransportType transportType)
    {
        City city = new City("Budapest", 1700000, new Position(0, 0));

        city.AddTransport(transportType);

        Assert.That(city.SupportedTransportTypes,
            Does.Contain(transportType));
    }

    [Test]
    public void AddTransport_DoesNotAddDuplicates()
    {
        City city = new City("Budapest", 1700000, new Position(0, 0));

        city.AddTransport(TransportType.Bus);

        Assert.That(city.SupportedTransportTypes.Count, Is.EqualTo(1));
    }

    [TestCase(TransportType.Bus, true)]
    [TestCase(TransportType.Train, false)]
    [TestCase(TransportType.Tram, false)]
    [TestCase(TransportType.Trolley, false)]
    [TestCase(TransportType.Metro, false)]
    public void HasTransport_ReturnsExpectedResult(
        TransportType transportType, bool expected)
    {
        City city = new City("Budapest", 1700000, new Position(0, 0));

        bool result = city.HasTransport(transportType);

        Assert.That(result, Is.EqualTo(expected));
    }
}