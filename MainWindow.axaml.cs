using Avalonia.Controls;
using UaiDasTpn3Ej6.Presentation.ViewModels;

namespace UaiDasTpn3Ej6;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }
}