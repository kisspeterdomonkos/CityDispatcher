using System;
using System.Collections.Generic;
using System.Text;
using CityDispatcher.Core.Objects.Enums;

namespace CityDispatcher.Core.Objects;

public sealed class Connection
{
    public Guid Id { get; }
    public Guid FirstCityId { get; }
    public Guid SecondCityId { get; }
    public TransportType TransportType { get; }
    public double Distance { get; }

    public Connection(City firstCity, City secondCity, TransportType transportType)
    {
        if (firstCity.Id == secondCity.Id)
            throw new ArgumentException("A city cannot be connected to itself.");

        double distance = firstCity.Position.DistanceTo(secondCity.Position);

        if (distance <= 0)
            throw new ArgumentException("Cities must have different positions.");

        Id = Guid.NewGuid();
        FirstCityId = firstCity.Id;
        SecondCityId = secondCity.Id;
        TransportType = transportType;
        Distance = distance;
    }
}
