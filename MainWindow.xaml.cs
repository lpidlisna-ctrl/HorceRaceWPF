using System.Windows;
using HorseRaceWPF.ViewModels;

namespace HorseRaceWPF;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        DataContext =
            new MainViewModel();
    }
}