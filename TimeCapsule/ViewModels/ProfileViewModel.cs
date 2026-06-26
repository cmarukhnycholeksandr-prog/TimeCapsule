using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TimeCapsule.Models;
using TimeCapsule.Services;

namespace TimeCapsule.ViewModels;

public partial class ProfileViewModel : ObservableObject
{
    private readonly UserService _userService;
    private readonly SessionService _session;

    [ObservableProperty] private string _username = string.Empty;
    [ObservableProperty] private string _role = string.Empty;
    [ObservableProperty] private string _createdAt = string.Empty;
    [ObservableProperty] private string _errorMessage = string.Empty;
    [ObservableProperty] private bool _hasError;
    [ObservableProperty] private string _statusMessage = string.Empty;
    [ObservableProperty] private bool _isChangingPassword;

    public ProfileViewModel(UserService userService, SessionService session)
    {
        _userService = userService;
        _session = session;
        LoadProfile();
    }

    private void LoadProfile()
    {
        var user = _session.CurrentUser!;
        Username = user.Username;
        Role = user.Role == UserRole.Admin ? "Адміністратор" : "Користувач";
        CreatedAt = user.CreatedAt.ToLocalTime().ToString("dd.MM.yyyy HH:mm");
    }

    [RelayCommand] private void ShowChangePassword() { IsChangingPassword = true; ClearMessages(); }
    [RelayCommand] private void CancelChangePassword() { IsChangingPassword = false; ClearMessages(); }

    [RelayCommand]
    private void SavePassword(object? parameter)
    {
        // parameter = Tuple<PasswordBox, PasswordBox> (new + confirm)
        if (parameter is not ValueTuple<string, string>(var newPass, var confirm))
            return;

        ClearMessages();
        try
        {
            if (newPass != confirm)
                throw new ArgumentException(AppConstants.ErrorConfirmPassword);

            _userService.ChangePassword(_session.CurrentUser!.Id, newPass);
            StatusMessage = "✅ Пароль успішно змінено.";
            IsChangingPassword = false;
        }
        catch (Exception ex) { ShowError(ex.Message); }
    }

    private void ShowError(string msg) { ErrorMessage = msg; HasError = true; }
    private void ClearMessages() { ErrorMessage = string.Empty; HasError = false; StatusMessage = string.Empty; }
}
