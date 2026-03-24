using System.Collections.Generic;

namespace CSpeedRush.Models;

/// <summary>
/// Manages the overall game state, turn execution, and race progression.
/// </summary>
public class RaceManager
{
    /// <summary>Gets the selected car.</summary>
    public Car SelectedCar { get; private set; }

    /// <summary>Gets the track.</summary>
    public Track Track { get; private set; }

    /// <summary>Gets the current game state.</summary>
    public GameState GameState { get; private set; }

    /// <summary>Gets the time remaining in seconds.</summary>
    public int TimeRemaining { get; private set; }

    /// <summary>Gets the total time allowed for the race.</summary>
    public int TotalTime { get; private set; }

    /// <summary>Gets the current speed.</summary>
    public int CurrentSpeed { get; private set; }

    private const int DistancePerSpeedUnit = 1;

    /// <summary>
    /// Queue of lap snapshots representing the history of the race.
    /// Demonstrates use of a Queue data structure.
    /// </summary>
    public Queue<LapSnapshot> LapHistory { get; } = new();

    /// <summary>Initializes a new RaceManager with a car, track, and time limit.</summary>
    public RaceManager(Car car, Track track, int totalTimeSeconds = 300)
    {
        SelectedCar = car;
        Track = track;
        TotalTime = totalTimeSeconds;
        TimeRemaining = totalTimeSeconds;
        GameState = GameState.Racing;
        CurrentSpeed = 0;
    }

    /// <summary>Executes a speed up turn (maximum speed, high fuel usage).</summary>
    public string ExecuteSpeedUpTurn()
    {
        if (GameState != GameState.Racing)
            return "Game is not in racing state.";

        try
        {
            SelectedCar.ConsumeFuel(80); // 80% effort for max speed
            CurrentSpeed = SelectedCar.MaxSpeed;

            int distanceGained = SelectedCar.MaxSpeed * DistancePerSpeedUnit;
            bool lapCompleted = Track.AdvanceDistance(distanceGained);

            EnqueueSnapshot();

            TimeRemaining -= 2;

            string result = $"Sped up! Gained {distanceGained} distance.";
            if (lapCompleted)
                result += $" Lap {Track.CurrentLap - 1} completed!";

            CheckGameEnd();
            return result;
        }
        catch (InvalidOperationException)
        {
            GameState = GameState.OutOfFuel;
            return "Out of fuel!";
        }
    }

    /// <summary>Executes a maintain speed turn (moderate speed, balanced fuel usage).</summary>
    public string ExecuteMaintainSpeedTurn()
    {
        if (GameState != GameState.Racing)
            return "Game is not in racing state.";

        try
        {
            SelectedCar.ConsumeFuel(50); // 50% effort for medium speed
            CurrentSpeed = SelectedCar.MaxSpeed * 6 / 10;

            int distanceGained = CurrentSpeed * DistancePerSpeedUnit;
            bool lapCompleted = Track.AdvanceDistance(distanceGained);

            EnqueueSnapshot();

            TimeRemaining -= 1;

            string result = $"Maintained speed! Gained {distanceGained} distance.";
            if (lapCompleted)
                result += $" Lap {Track.CurrentLap - 1} completed!";

            CheckGameEnd();
            return result;
        }
        catch (InvalidOperationException)
        {
            GameState = GameState.OutOfFuel;
            return "Out of fuel!";
        }
    }

    /// <summary>Executes a pit stop turn (refuel, no distance gained, costs time).</summary>
    public string ExecutePitStopTurn()
    {
        if (GameState != GameState.Racing)
            return "Game is not in racing state.";

        SelectedCar.Refuel();
        CurrentSpeed = 0;
        TimeRemaining -= 3;

        EnqueueSnapshot();

        CheckGameEnd();
        return "Pit stop! Refueled and lost 3 seconds.";
    }

    /// <summary>Checks for game end conditions.</summary>
    private void CheckGameEnd()
    {
        if (TimeRemaining <= 0)
            GameState = GameState.OutOfTime;
        else if (SelectedCar.CurrentFuel <= 0)
            GameState = GameState.OutOfFuel;
        else if (Track.IsRaceComplete())
            GameState = GameState.Finished;
    }

    /// <summary>Gets current game status as a formatted string.</summary>
    public string GetStatusString() =>
        $"Lap: {Track.CurrentLap}/{Track.TotalLaps} | Fuel: {SelectedCar.CurrentFuel:F1}/{SelectedCar.FuelCapacity:F1} | " +
        $"Time: {TimeRemaining}s | Speed: {CurrentSpeed}";

    /// <summary>Resets the race to initial state.</summary>
    public void Reset()
    {
        Track.Reset();
        SelectedCar.Refuel();
        TimeRemaining = TotalTime;
        GameState = GameState.Racing;
        CurrentSpeed = 0;

        LapHistory.Clear();
        EnqueueSnapshot();
    }

    /// <summary>
    /// Captures the current state of the race into the LapHistory queue.
    /// Uses the LapSnapshot struct for the assignment's struct requirement.
    /// </summary>
    private void EnqueueSnapshot()
    {
        LapHistory.Enqueue(new LapSnapshot
        {
            LapNumber = Track.CurrentLap,
            LapDistance = Track.CurrentLapDistance,
            FuelRemaining = SelectedCar.CurrentFuel,
            TimeRemaining = TimeRemaining
        });
    }
}

/// <summary>
/// Lightweight snapshot of race state used for history, implemented as a struct
/// to demonstrate value type usage as required by the assignment.
/// </summary>
public struct LapSnapshot
{
    public int LapNumber { get; set; }
    public int LapDistance { get; set; }
    public double FuelRemaining { get; set; }
    public int TimeRemaining { get; set; }
}
