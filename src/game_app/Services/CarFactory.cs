namespace CSpeedRush.Services;

using CSpeedRush.Models;
using System.Collections.Generic;

/// <summary>
/// Provides factory methods and collections of available cars for the game.
/// </summary>
public class CarFactory
{
    /// <summary>
    /// Gets a collection of all available cars that players can choose from.
    /// </summary>
    public static List<Car> GetAvailableCars()
    {
        return new List<Car>
        {
            new Car("Lightning Bolt", 100, 2.0, 80.0, "Fast but fuel-hungry"),
            new Car("Eco Runner", 60, 0.8, 100.0, "Slow but efficient"),
            new Car("Balanced Beast", 80, 1.2, 90.0, "Balanced car")
        };
    }
}
