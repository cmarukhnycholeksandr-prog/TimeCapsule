using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TimeCapsule.Models;
using TimeCapsule.Services;

namespace TimeCapsule.ViewModels;

public partial class RegisterViewModel : ObservableObject
{
    private readonly AuthService _authService;
    private readonly Action<User> _onRegisterSuccess;

    [ObservableProperty]
    private string _username = string.Empty;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _hasError;

    [ObservableProperty]
    private bool _isBusy;

    public event Action? RequestClose;

    public RegisterViewModel(AuthService authService, Action<User> onRegisterSuccess)
    {
        _authService = authService;
        _onRegisterSuccess = onRegisterSuccess;
    }

    [RelayCommand]
    private void Register(object? parameter)
    {
        if (parameter is not ValueTuple<string, string>(var password, var confirmPassword))
            return;

        ClearError();

        if (string.IsNullOrWhiteSpace(Username))
        {
            ShowError("Ім'я користувача не може бути порожнім.");
            return;
        }

        if (password != confirmPassword)
        {
            ShowError(AppConstants.ErrorConfirmPassword);
            return;
        }

        try
        {
            IsBusy = true;
            var user = _authService.Register(Username, password);
            RequestClose?.Invoke();
            _onRegisterSuccess(user);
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
