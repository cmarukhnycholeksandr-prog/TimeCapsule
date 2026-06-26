using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows;
using TimeCapsule.Models;
using TimeCapsule.Services;
using TimeCapsule.Views;

namespace TimeCapsule.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly AuthService _authService;
    private readonly Action<User> _onLoginSuccess;

    [ObservableProperty]
    private string _username = string.Empty;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _hasError;

    [ObservableProperty]
    private bool _isBusy;

    public LoginViewModel(AuthService authService, Action<User> onLoginSuccess)
    {
        _authService = authService;
        _onLoginSuccess = onLoginSuccess;
        Username = "admin";
    }

    [RelayCommand]
    private void Login(object parameter)
    {
        // PasswordBox не підтримує Binding, тому пароль передається через CommandParameter
        var password = (parameter as System.Windows.Controls.PasswordBox)?.Password ?? string.Empty;

        ClearError();

        try
        {
            IsBusy = true;
            var user = _authService.Login(Username, password);
            _onLoginSuccess(user);
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void ShowRegister()
    {
        var vm = new RegisterViewModel(_authService, _onLoginSuccess);
        var view = new RegisterView(vm);
        view.ShowDialog();
    }

    private void ShowError(string message)
    {
        ErrorMessage = message;
        HasError = true;
    }

    private void ClearError()
    {
        ErrorMessage = string.Empty;
        HasError = false;
    }
}
