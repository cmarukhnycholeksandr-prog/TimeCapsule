using System.Windows;
using TimeCapsule.ViewModels;

namespace TimeCapsule.Views;

public partial class LoginView : Window
{
    public LoginView(LoginViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;

        // Prefill default admin password
        if (viewModel.Username == "admin")
        {
            PasswordBox.Password = "admin123";
        }
    }
}
