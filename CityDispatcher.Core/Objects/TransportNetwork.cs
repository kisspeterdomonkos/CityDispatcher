using CityDispatcher.Core.Objects.Enums;

namespace CityDispatcher.Core.Objects;

public sealed class TransportNetwork
{
    private readonly Dictionary<Guid, City> _cities = new();
    private readonly List<Connection> _connections = new();
    public City Capital { get; }
    public IReadOnlyCollection<City> Cities => _cities.Values;
    public IReadOnlyList<Connection> Connections => _connections.AsReadOnly();

    public TransportNetwork(City capital)
    {
        ArgumentNullException.ThrowIfNull(capital);

        if (capital.Position != new Position(0, 0))
        {
            throw new ArgumentException(
                "The capital must be located at (0, 0).");
        }

        Capital = capital;
        _cities.Add(capital.Id, capital);
    }

    public void AddCity(City city)
    {
        throw new NotImplementedException();
    }

    public City GetCity(Guid cityId)
    {
        throw new NotImplementedException();
    }

    public void AddConnection(Guid firstCityId,
        Guid secondCityId, TransportType transportType)
    {
        throw new NotImplementedException();
    }

    public IReadOnlyList<Connection> GetConnections(Guid cityId)
    {
        throw new NotImplementedException();
    }

    public void EnableTransport(Guid cityId,
        TransportType transportType)
    {
        throw new NotImplementedException();
    }
}