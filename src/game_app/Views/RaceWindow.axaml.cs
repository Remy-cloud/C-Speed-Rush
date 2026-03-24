using Avalonia.Controls;
using Avalonia.Interactivity;
using CSpeedRush.Models;
using System;
using System.Collections.Generic;

namespace CSpeedRush.Views;

/// <summary>
/// Main window for the C# Speed Rush game.
/// </summary>
public partial class RaceWindow : Window
{
    private RaceManager? _raceManager;
    private List<Car> _availableCars;
    private Car? _selectedCar;

    public RaceWindow()
    {
        try
        {
            InitializeComponent();
            _availableCars = CreateAvailableCars();
            InitializeCarSelection();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"RaceWindow initialization error: {ex}");
            throw;
        }
    }

    private List<Car> CreateAvailableCars()
    {
        return new List<Car>
        {
            new Car("Formula 1", 100, 20, 60.0, "High speed, high fuel consumption - risky!"),
            new Car("Lambo", 60, 15, 120.0, "Low speed, efficient - steady wins"),
            new Car("Prius", 80, 10, 90.0, "Balanced speed and fuel efficiency")
        };
    }

    private void InitializeCarSelection()
    {
        CarListBox!.ItemsSource = _availableCars;
        CarListBox.SelectedIndex = 0;

        _selectedCar = _availableCars[0];
        CarDescriptionTextBlock!.Text = _selectedCar.Description;

        CarListBox.SelectionChanged += OnCarSelectionChanged;
    }

    private void OnCarSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        _selectedCar = CarListBox?.SelectedItem as Car;

        if (_selectedCar != null)
            CarDescriptionTextBlock!.Text = _selectedCar.Description;
    }

    private void OnStartRaceClick(object? sender, RoutedEventArgs e)
    {
        if (_selectedCar == null)
        {
            ResultMessageTextBlock!.Text = "Please select a car first!";
            return;
        }

        var raceCar = new Car(_selectedCar.Name, _selectedCar.MaxSpeed, 
                              _selectedCar.FuelConsumptionRate, _selectedCar.FuelCapacity, 
                              _selectedCar.Description);

        var track = new Track(totalLaps: 5, lapDistance: 100);
        _raceManager = new RaceManager(raceCar, track, totalTimeSeconds: 300);

        EnableGameControls(true);
        UpdateRaceDisplay();
        LogToRaceLog($"Race started with {_selectedCar.Name}!");
        ResultMessageTextBlock!.Text = "Race is running! Make your decisions.";
    }

    private void OnSpeedUpClick(object? sender, RoutedEventArgs e)
    {
        if (_raceManager?.GameState != GameState.Racing)
            return;

        string result = _raceManager.ExecuteSpeedUpTurn();
        ResultMessageTextBlock!.Text = result;
        LogToRaceLog(result);
        UpdateRaceDisplay();
        CheckGameEnd();
    }

    private void OnMaintainSpeedClick(object? sender, RoutedEventArgs e)
    {
        if (_raceManager?.GameState != GameState.Racing)
            return;

        string result = _raceManager.ExecuteMaintainSpeedTurn();
        ResultMessageTextBlock!.Text = result;
        LogToRaceLog(result);
        UpdateRaceDisplay();
        CheckGameEnd();
    }

    private void OnPitStopClick(object? sender, RoutedEventArgs e)
    {
        if (_raceManager?.GameState != GameState.Racing)
            return;

        string result = _raceManager.ExecutePitStopTurn();
        ResultMessageTextBlock!.Text = result;
        LogToRaceLog(result);
        UpdateRaceDisplay();
        CheckGameEnd();
    }

    private void UpdateRaceDisplay()
    {
        if (_raceManager == null)
            return;

        var car = _raceManager.SelectedCar;
        var track = _raceManager.Track;

        LapCounterTextBlock!.Text = $"Lap: {track.CurrentLap}/{track.TotalLaps}";
        LapProgressBar!.Value = track.GetLapProgressPercentage();

        FuelTextBlock!.Text = $"{car.CurrentFuel:F1} / {car.FuelCapacity:F1}";
        FuelProgressBar!.Value = car.GetFuelPercentage();

        TimeTextBlock!.Text = $"{_raceManager.TimeRemaining} seconds";
        TimeProgressBar!.Value = (_raceManager.TimeRemaining / (double)_raceManager.TotalTime) * 100;

        SpeedTextBlockRun!.Text = _raceManager.CurrentSpeed.ToString();
    }

    private void CheckGameEnd()
    {
        if (_raceManager == null)
            return;

        switch (_raceManager.GameState)
        {
            case GameState.Finished:
                LogToRaceLog("*** RACE FINISHED! You won! ***");
                ResultMessageTextBlock!.Text = "*** RACE FINISHED! Congratulations! ***";
                EnableGameControls(false);
                break;

            case GameState.OutOfFuel:
                LogToRaceLog("*** GAME OVER - Out of Fuel ***");
                ResultMessageTextBlock!.Text = "*** Out of Fuel! Game Over. ***";
                EnableGameControls(false);
                break;

            case GameState.OutOfTime:
                LogToRaceLog("*** GAME OVER - Time's Up ***");
                ResultMessageTextBlock!.Text = "*** Time's Up! Game Over. ***";
                EnableGameControls(false);
                break;
        }
    }

    private void LogToRaceLog(string message)
    {
        if (RaceLogTextBox != null)
        {
            if (!string.IsNullOrEmpty(RaceLogTextBox.Text))
            {
                RaceLogTextBox.Text += "\n" + message;
            }
            else
            {
                RaceLogTextBox.Text = message;
            }
            RaceLogTextBox.CaretIndex = RaceLogTextBox.Text?.Length ?? 0;
        }
    }

    private void EnableGameControls(bool enabled)
    {
        SpeedUpButton!.IsEnabled = enabled;
        MaintainSpeedButton!.IsEnabled = enabled;
        PitStopButton!.IsEnabled = enabled;
    }
}
