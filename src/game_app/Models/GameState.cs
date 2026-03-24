namespace CSpeedRush.Models;

/// <summary>
/// Enumeration representing the possible states of a race game.
/// </summary>
public enum GameState
{
    /// <summary>The game is in the car selection screen.</summary>
    CarSelection,

    /// <summary>The game is actively running.</summary>
    Racing,

    /// <summary>The game is paused.</summary>
    Paused,

    /// <summary>The race has finished successfully (all laps completed).</summary>
    Finished,

    /// <summary>The race ended due to running out of fuel.</summary>
    OutOfFuel,

    /// <summary>The race ended due to running out of time.</summary>
    OutOfTime
}
