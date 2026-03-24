# C# Speed Rush 🏁

A turn-based racing simulation game built with C# and Avalonia UI. Players manage fuel, time, and speed to complete 5 laps. Choose from 3 unique cars and make strategic decisions each turn.

## Game Overview

- **Select a Car**: Choose from Lightning Bolt (fast), Eco Runner (efficient), or Balanced Beast
- **Race 5 Laps**: Complete the track while managing limited resources
- **Manage Resources**: Strategically use Speed Up, Maintain Speed, and Pit Stop actions
- **Win Condition**: Complete all 5 laps before running out of time or fuel

## How to Play

1. Launch the game
2. Select a car from the list
3. Click "Start Race" to begin
4. Each turn, choose one of three actions:
   - **Speed Up** (⚡): Go fast, consume more fuel, lose 2 seconds
   - **Maintain Speed** (→): Balanced approach, lose 1 second
   - **Pit Stop** (🛠️): Refuel completely, lose 3 seconds
5. Complete all 5 laps before time or fuel runs out

## Project Structure

```
C-Speed-Rush/
├── src/game_app/
│   ├── Models/
│   │   ├── Car.cs              # Car class with fuel system
│   │   ├── Track.cs            # Lap and distance tracking
│   │   ├── GameState.cs        # Game state enum
│   │   ├── LapSnapshot.cs      # Lap history struct
│   │   └── RaceManager.cs      # Main game logic
│   ├── Views/
│   │   ├── RaceWindow.axaml    # UI layout
│   │   └── RaceWindow.axaml.cs # UI code-behind
│   ├── App.xaml                # App styling
│   ├── App.xaml.cs             # App initialization
│   └── Program.cs              # Entry point
├── tests/game_tests/
│   ├── GameTests.cs            # Unit tests
│   └── game_tests.csproj
├── CSpeedRush.sln              # Solution file
├── README.md                   # This file
└── .gitignore
```

## Classes and Data Structures

### Car
Represents a racing car with speed, fuel consumption, and fuel tank attributes.

**Properties:**
- `Name` - Car name
- `MaxSpeed` - Maximum speed per turn
- `FuelConsumptionRate` - How much fuel is used per speed unit
- `FuelCapacity` - Maximum fuel tank size
- `CurrentFuel` - Current fuel level

**Key Methods:**
- `ConsumeFuel(speedLevel)` - Uses fuel based on speed (0-100%)
- `Refuel()` - Fills the tank to capacity
- `GetFuelPercentage()` - Returns fuel as percentage of capacity

### Track
Manages lap progression and distance tracking.

**Properties:**
- `CurrentLap` - What lap the player is on (1-5)
- `CurrentLapDistance` - Distance covered in current lap
- `TotalLaps` - Total laps required (always 5)
- `LapDistance` - Distance per lap (always 100 units)

**Key Methods:**
- `AdvanceDistance(distance)` - Add distance, returns true if lap completed
- `IsRaceComplete()` - Check if all laps are done
- `GetLapProgressPercentage()` - Current lap progress (0-100%)

### RaceManager
Controls game flow and turn execution.

**Properties:**
- `SelectedCar` - The car being raced
- `Track` - The race track
- `GameState` - Current game state
- `TimeRemaining` - Seconds left
- `CurrentSpeed` - Current speed value
- `LapHistory` - A `Queue` that stores a history of lap data.

**Key Methods:**
- `ExecuteSpeedUpTurn()` - Speed up action
- `ExecuteMaintainSpeedTurn()` - Maintain speed action
- `ExecutePitStopTurn()` - Pit stop action
- `CheckGameEnd()` - Check win/loss conditions

### GameState (Enum)
- `Racing` - Game is active
- `Finished` - Won (completed all laps)
- `OutOfFuel` - Lost (no fuel)
- `OutOfTime` - Lost (no time)

### LapSnapshot (Struct)
A simple `struct` that holds a snapshot of the race state (lap number, fuel, and time) at a specific moment. Used with the `LapHistory` queue.

## Unit Tests

The project includes essential tests covering:
- **CarTests** (3 tests): Fuel consumption, refueling, insufficient fuel
- **TrackTests** (3 tests): Distance advancement, lap completion, race completion
- **RaceManagerTests** (3 tests): Speed up, pit stop, out of fuel state

Run tests:
```bash
dotnet test
```

## Requirements

- .NET 7.0 SDK or later
- Windows, macOS, or Linux

## Installation & Running

1. **Clone the repo**
   ```bash
   git clone https://github.com/Remy-cloud/C-Speed-Rush.git
   cd C-Speed-Rush
   ```

2. **Build the project**
   ```bash
   dotnet build
   ```

3. **Run the game**
   ```bash
   cd src/game_app
   dotnet run
   ```

4. **Run tests**
   ```bash
   cd tests/game_tests
   dotall test
   ```

## Game Mechanics

### Resource Management
- **Fuel**: Used when accelerating. Full tank starts at 100 units depending on car
- **Time**: 300 seconds (5 minutes) to complete all 5 laps
- **Speed**: Determines distance gained per turn (0-MaxSpeed)

### Distance System
- Each lap is 100 units long
- Speed Up: Gains MaxSpeed distance
- Maintain Speed: Gains 60% of MaxSpeed distance
- Pit Stop: Gains no distance

### Time Consumption
- Speed Up: Costs 2 seconds
- Maintain Speed: Costs 1 second
- Pit Stop: Costs 3 seconds

## Key Features

✓ Turn-based racing system  
✓ 3 unique cars with different attributes  
✓ 5-lap race track  
✓ Fuel and time management  
✓ Real-time UI updates  
✓ Clean Avalonia UI interface  
✓ Comprehensive unit tests  
✓ XML documentation  

## Technologies Used

- **C# (.NET 7.0)** - Programming language and framework
- **Avalonia UI** - Cross-platform UI framework
- **NUnit** - Unit testing framework

## License

This is a school project

**Created with C# and Avalonia UI**

