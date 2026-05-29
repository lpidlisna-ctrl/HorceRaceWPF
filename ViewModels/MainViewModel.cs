using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Media;
using HorseRaceWPF.Models;

namespace HorseRaceWPF.ViewModels;

public class MainViewModel
{
    public ObservableCollection<Horse> Horses { get; set; }

    public ICommand StartRaceCommand { get; }

    public MainViewModel()
    {
    Horses = new ObservableCollection<Horse>
    {
        new Horse("Кінь 1", Brushes.Red) { Lane = 0 },
        new Horse("Кінь 2", Brushes.Blue) { Lane = 1 },
        new Horse("Кінь 3", Brushes.Green) { Lane = 2 },
        new Horse("Кінь 4", Brushes.Orange) { Lane = 3 },
        new Horse("Кінь 5", Brushes.Purple) { Lane = 4 }
    };

        StartRaceCommand =
            new RelayCommand(async _ => await StartRace());
    }

    private async Task StartRace()
    {
        List<Task> tasks = new();

        foreach (var horse in Horses)
        {
            horse.Position = 0;
            horse.IsFinished = false;

            tasks.Add(horse.RunAsync(1000));
        }

        await Task.WhenAll(tasks);
    }
}