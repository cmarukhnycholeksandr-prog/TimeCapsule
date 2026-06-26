using System.Windows;
using System.Windows.Controls;
using TimeCapsule.ViewModels;

namespace TimeCapsule.Views.Pages;

public partial class ProfilePage : UserControl
{
    public ProfilePage() => InitializeComponent();

    // PasswordBox не підтримує Binding — збираємо паролі у code-behind і передаємо як кортеж
    private void OnSavePassword(object sender, RoutedEventArgs e)
    {
        if (DataContext is not ProfileViewModel vm) return;
        vm.SavePasswordCommand.Execute((NewPasswordBox.Password, ConfirmPasswordBox.Password));
        NewPasswordBox.Clear();
        ConfirmPasswordBox.Clear();
    }
}
