using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace HorseRaceWPF.Models;

public class Horse : INotifyPropertyChanged
{
    private static readonly Random random = new Random();

    private int position;
    private TimeSpan raceTime;
    private bool isFinished;

    public int Lane { get; set; }
    public string Name { get; private set; }

    public Brush Color { get; private set; }

    public double Speed { get; private set; }

    public double Acceleration { get; private set; }

    public int Position
    {
        get => position;
        set
        {
            position = value;
            OnPropertyChanged();
        }
    }

    public TimeSpan RaceTime
    {
        get => raceTime;
        set
        {
            raceTime = value;
            OnPropertyChanged();
        }
    }

    public bool IsFinished
    {
        get => isFinished;
        set
        {
            isFinished = value;
            OnPropertyChanged();
        }
    }

    public Horse(string name, Brush color)
    {
        Name = name;
        Color = color;
        Speed = random.Next(5, 11);
    }

    public async Task RunAsync(int finishLine)
    {
        DateTime start = DateTime.Now;

        while (Position < finishLine)
        {
            double factor =
                random.NextDouble() * 0.3 + 0.7;

            Acceleration =
                Speed * factor;

            Position +=
                (int)Acceleration;

            RaceTime =
                DateTime.Now - start;

            await Task.Delay(80);
        }

        IsFinished = true;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(
        [CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(name));
    }
}