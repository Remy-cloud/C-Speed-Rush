namespace CSpeedRush.Models;

/// <summary>
/// Represents a racing car with speed, fuel consumption, and fuel capacity attributes.
/// </summary>
public class Car
{
    /// <summary>Gets or sets the car's name.</summary>
    public string Name { get; set; }

    /// <summary>Gets or sets the maximum speed this car can achieve per turn.</summary>
    public int MaxSpeed { get; set; }

    /// <summary>Gets or sets the fuel consumption rate for this car.</summary>
    public double FuelConsumptionRate { get; set; }

    /// <summary>Gets or sets the maximum fuel capacity.</summary>
    public double FuelCapacity { get; set; }

    /// <summary>Gets or sets the current fuel level.</summary>
    public double CurrentFuel { get; set; }

    /// <summary>Gets or sets the car description.</summary>
    public string Description { get; set; }

    /// <summary>Initializes a new Car instance with given parameters.</summary>
    public Car(string name, int maxSpeed, double fuelConsumption, double fuelCapacity, string description)
    {
        Name = name;
        MaxSpeed = maxSpeed;
        FuelConsumptionRate = fuelConsumption;
        FuelCapacity = fuelCapacity;
        CurrentFuel = fuelCapacity;
        Description = description;
    }

    /// <summary>Consumes fuel based on speed level (0-100).</summary>
    public double ConsumeFuel(int speedLevel)
    {
        double fuelUsed = (speedLevel / 100.0) * FuelConsumptionRate;
        if (fuelUsed > CurrentFuel)
            throw new InvalidOperationException("Not enough fuel!");
        
        CurrentFuel -= fuelUsed;
        return fuelUsed;
    }

    /// <summary>Refuels the car to full capacity.</summary>
    public void Refuel()
    {
        CurrentFuel = FuelCapacity;
    }

    /// <summary>Returns fuel as a percentage of capacity.</summary>
    public double GetFuelPercentage() => (CurrentFuel / FuelCapacity) * 100;

    public override string ToString() => $"{Name} (Speed: {MaxSpeed}, Fuel Consumption: {FuelConsumptionRate})";
}
