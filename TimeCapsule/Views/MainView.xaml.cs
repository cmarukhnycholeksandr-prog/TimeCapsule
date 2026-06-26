using System.Windows;
using TimeCapsule.ViewModels;

namespace TimeCapsule.Views;

public partial class MainView : Window
{
    public MainView(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
