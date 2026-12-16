using Avalonia.Controls;
using F1Telemetry.Dashboard.Avalonia.ViewModels;

namespace F1Telemetry.Dashboard;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    public void Initialize(MainWindowViewModel viewModel)
    {
        DataContext = viewModel;

        Opened += (_, _) => viewModel.Start();
        Closed += async (_, _) => await viewModel.StopAsync();
    }
}