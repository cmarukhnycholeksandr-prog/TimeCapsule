using System.Windows;
using TimeCapsule.ViewModels;

namespace TimeCapsule.Views;

public partial class RegisterView : Window
{
    public RegisterView(RegisterViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        viewModel.RequestClose += () => this.Close();
    }

    private void OnRegister(object sender, RoutedEventArgs e)
    {
        if (DataContext is not RegisterViewModel vm) return;
        vm.RegisterCommand.Execute((PasswordBox.Password, ConfirmPasswordBox.Password));
    }

    private void OnCancel(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
