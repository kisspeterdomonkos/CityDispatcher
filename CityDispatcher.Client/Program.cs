using CityDispatcher.Core.Objects;
using CityDispatcher.Core.Objects.Enums;

namespace CityDispatcher.Client;

internal class Program
{
    static void Main(string[] args)
    {
        City budapest = new City("Budapest", 1700000, new Position(0, 0));
        City szeged = new City("Szeged", 160000, new Position(4, 3));

        Connection connection = new Connection(budapest, szeged, TransportType.Bus);

        Console.WriteLine($"""
            First city:
            Id: {budapest.Id}
            Name: {budapest.Name}
            Population: {budapest.Population}
            Position: {budapest.Position}
           
            Second city:
            Id: {szeged.Id}
            Name: {szeged.Name}
            Population: {szeged.Population}
            Position: {szeged.Position}

            Distance: {connection.Distance}
            """
         );

        TransportNetwork network = new TransportNetwork(budapest);

        Console.WriteLine($"""

            Transport network:
            Capital: {network.Capital.Name}
            Number of cities: {network.Cities.Count}
            Number of connections: {network.Connections.Count}
            """
         );
    }
}
