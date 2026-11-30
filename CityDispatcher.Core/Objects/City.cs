using System;
using System.Collections.Generic;
using CityDispatcher.Core.Objects.Enums;
using System.Collections.ObjectModel;

namespace CityDispatcher.Core.Objects;

public sealed class City
{
    public Guid Id { get; }
    public string Name { get; private set; }
    public int Population { get; private set; }
    public Position Position { get; }
    private readonly HashSet<TransportType> _availableTransportTypes = new HashSet<TransportType>()
    {
        TransportType.Bus
    };

    public City(string name, int population, Position position)
    {
        Id = Guid.NewGuid();
        Name = name;
        Population = population;
        Position = position;
    }

    public IReadOnlySet<TransportType> SupportedTransportTypes
    {
        get
        {
            return new ReadOnlySet<TransportType>(_availableTransportTypes);
        }
    }
    
    public void AddTransport(TransportType transportType)
    {
        _availableTransportTypes.Add(transportType);
    }

    public bool HasTransport(TransportType transportType)
    {
        return _availableTransportTypes.Contains(transportType);
    }
}
