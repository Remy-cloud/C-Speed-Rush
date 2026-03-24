using NUnit.Framework;
using CSpeedRush.Models;

namespace CSpeedRush.Tests;

/// <summary>
/// Tests for the Car class and fuel mechanics.
/// </summary>
[TestFixture]
public class CarTests
{
    private Car _car = null!;

    [SetUp]
    public void Setup()
    {
        _car = new Car("Test Car", 100, 1.0, 100.0, "Test");
    }

    /// <summary>
    /// Test that fuel is consumed based on speed level.
    /// </summary>
    [Test]
    public void TestFuelConsumption()
    {
        double initialFuel = _car.CurrentFuel;
        _car.ConsumeFuel(50); // 50% speed
        Assert.That(_car.CurrentFuel, Is.LessThan(initialFuel));
    }

    /// <summary>
    /// Test that refueling works.
    /// </summary>
    [Test]
    public void TestRefuel()
    {
        _car.ConsumeFuel(50);
        _car.Refuel();
        Assert.That(_car.CurrentFuel, Is.EqualTo(_car.FuelCapacity));
    }

    /// <summary>
    /// Test that insufficient fuel throws exception.
    /// </summary>
    [Test]
    public void TestInsufficientFuel()
    {
        _car.CurrentFuel = 0.4; // Set fuel to just below what's needed
        Assert.Throws<InvalidOperationException>(() => _car.ConsumeFuel(50));
    }
}

/// <summary>
/// Tests for the Track class and lap progression.
/// </summary>
[TestFixture]
public class TrackTests
{
    private Track _track = null!;

    [SetUp]
    public void Setup()
    {
        _track = new Track(5, 100);
    }

    /// <summary>
    /// Test that distance advances without completing lap.
    /// </summary>
    [Test]
    public void TestAdvanceDistance()
    {
        bool completed = _track.AdvanceDistance(50);
        Assert.That(completed, Is.False);
        Assert.That(_track.CurrentLapDistance, Is.EqualTo(50));
    }

    /// <summary>
    /// Test that lap completion is detected.
    /// </summary>
    [Test]
    public void TestLapCompletion()
    {
        bool completed = _track.AdvanceDistance(100);
        Assert.That(completed, Is.True);
        Assert.That(_track.CurrentLap, Is.EqualTo(2));
    }

    /// <summary>
    /// Test that race completion is detected.
    /// </summary>
    [Test]
    public void TestRaceCompletion()
    {
        for (int i = 0; i < 5; i++)
        {
            _track.AdvanceDistance(100);
        }
        Assert.That(_track.IsRaceComplete(), Is.True);
    }
}

/// <summary>
/// Tests for the RaceManager and game logic.
/// </summary>
[TestFixture]
public class RaceManagerTests
{
    private RaceManager _manager = null!;
    private Car _car = null!;
    private Track _track = null!;

    [SetUp]
    public void Setup()
    {
        _car = new Car("Test Car", 100, 1.0, 100.0, "Test");
        _track = new Track(5, 100);
        _manager = new RaceManager(_car, _track, 300);
    }

    /// <summary>
    /// Test that speed up action consumes resources.
    /// </summary>
    [Test]
    public void TestSpeedUpTurn()
    {
        double fuelBefore = _manager.SelectedCar.CurrentFuel;
        _manager.ExecuteSpeedUpTurn();
        Assert.That(_manager.SelectedCar.CurrentFuel, Is.LessThan(fuelBefore));
        Assert.That(_manager.TimeRemaining, Is.LessThan(300));
    }

    /// <summary>
    /// Test that pit stop refuels the car.
    /// </summary>
    [Test]
    public void TestPitStop()
    {
        _manager.ExecuteSpeedUpTurn();
        double fuelBefore = _manager.SelectedCar.CurrentFuel;
        _manager.ExecutePitStopTurn();
        Assert.That(_manager.SelectedCar.CurrentFuel, Is.GreaterThanOrEqualTo(fuelBefore));
    }

    /// <summary>
    /// Test that game ends when out of fuel.
    /// </summary>
    [Test]
    public void TestOutOfFuel()
    {
        _manager.SelectedCar.CurrentFuel = 0.5; // Set just enough for one speed up
        _manager.ExecuteSpeedUpTurn(); // This should succeed
        _manager.ExecuteSpeedUpTurn(); // This should fail and set state to OutOfFuel
        
        Assert.That(_manager.GameState, Is.EqualTo(GameState.OutOfFuel));
    }
}
