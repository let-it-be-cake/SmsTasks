using System.Windows;
using SmsTask.WPF.ViewModels;

namespace SmsTask.WPF;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}