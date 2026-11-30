using System.Windows;
using StageSimulator.Core.ViewModels;

namespace StageSimulator.App;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
