namespace CSpeedRush.Models;

/// <summary>
/// Represents the racing track with lap and distance information.
/// </summary>
public class Track
{
    /// <summary>Gets the total number of laps in the race.</summary>
    public int TotalLaps { get; private set; }

    /// <summary>Gets the current lap number.</summary>
    public int CurrentLap { get; private set; }

    /// <summary>Gets the distance of each lap.</summary>
    public int LapDistance { get; private set; }

    /// <summary>Gets the current distance covered in the current lap.</summary>
    public int CurrentLapDistance { get; private set; }

    /// <summary>Initializes a new Track with specified laps and lap distance.</summary>
    public Track(int totalLaps, int lapDistance)
    {
        TotalLaps = totalLaps;
        LapDistance = lapDistance;
        CurrentLap = 1;
        CurrentLapDistance = 0;
    }

    /// <summary>Advances distance and returns true if a lap is completed.</summary>
    public bool AdvanceDistance(int distance)
    {
        CurrentLapDistance += distance;

        if (CurrentLapDistance >= LapDistance)
        {
            CurrentLapDistance = 0;
            CurrentLap++;
            return true;
        }

        return false;
    }

    /// <summary>Returns true if all laps are completed.</summary>
    public bool IsRaceComplete() => CurrentLap > TotalLaps;

    /// <summary>Gets the current lap progress as a percentage.</summary>
    public double GetLapProgressPercentage() => (CurrentLapDistance / (double)LapDistance) * 100;

    /// <summary>Resets the track to starting state.</summary>
    public void Reset()
    {
        CurrentLap = 1;
        CurrentLapDistance = 0;
    }
}
