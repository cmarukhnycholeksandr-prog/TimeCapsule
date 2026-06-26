using System.Windows;
using TimeCapsule.Models;
using TimeCapsule.Services;
using TimeCapsule.ViewModels;
using TimeCapsule.Views;

namespace TimeCapsule;

public partial class App : Application
{
    // Сервіси — синглтони на час роботи програми
    private readonly DataService _dataService = new();
    private readonly AuthService _authService;
    private readonly CapsuleService _capsuleService;
    private readonly UserService _userService;
    private readonly SessionService _session = new();
    private readonly SettingsService _settingsService = new();
    private readonly LocalizationService _localizationService;
    private readonly ThemeService _themeService;
    private readonly NavigationService _navigation = new();

    public App()
    {
        _authService       = new AuthService(_dataService);
        _capsuleService    = new CapsuleService(_dataService);
        _userService       = new UserService(_dataService);
        _localizationService = new LocalizationService(_settingsService);
        _themeService      = new ThemeService(_settingsService, _localizationService);
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Застосовуємо збережені налаштування
        var settings = _settingsService.Load();
        _themeService.ApplyFromSettings(settings);
        _localizationService.ApplyFromSettings(settings);

        ShowLoginWindow();
    }

    public void ShowLoginWindow()
    {
        var vm = new LoginViewModel(_authService, OnLoginSuccess);
        var view = new LoginView(vm);
        MainWindow = view;
        view.Show();
    }

    private void OnLoginSuccess(User user)
    {
        _session.SetUser(user);

        var shellVm = new ShellViewModel(
            _navigation, _themeService, _localizationService,
            _session, _capsuleService, _userService, _dataService);

        var shell = new ShellView(shellVm);
        MainWindow?.Close();
        MainWindow = shell;
        shell.Show();
    }
}
