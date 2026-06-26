using System.Windows;
using TimeCapsule.ViewModels;

namespace TimeCapsule.Views;

public partial class ShellView : Window
{
    public ShellView(ShellViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        viewModel.LogoutRequested += OnLogout;
        Closed += (_, _) => viewModel.LogoutRequested -= OnLogout;
    }

    private void OnLogout()
    {
        var app = (App)Application.Current;
        app.ShowLoginWindow();
        Close();
    }
}
