using System;
using System.Collections.Generic;
using System.Text;

namespace CityDispatcher.Core.Objects;

public readonly record struct Position(int X, int Y) 
{
    public double DistanceTo(Position other)
    {
        double dx = (double)other.X - X;
        double dy = (double)other.Y - Y;

        return Math.Sqrt(dx * dx + dy * dy);
    }
}
