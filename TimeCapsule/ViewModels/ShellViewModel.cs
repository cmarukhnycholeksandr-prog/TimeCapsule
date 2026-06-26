using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TimeCapsule.Models;
using TimeCapsule.Services;

namespace TimeCapsule.ViewModels;

public partial class ShellViewModel : ObservableObject
{
    private readonly NavigationService _navigation;
    private readonly ThemeService _themeService;
    private readonly LocalizationService _localizationService;
    private readonly SessionService _session;

    // Ледачі екземпляри сторінок — створюються при першому відкритті
    private readonly Lazy<MyCapsulesViewModel> _myCapsules;
    private readonly Lazy<ProfileViewModel> _profile;
    private readonly Lazy<AboutViewModel> _about;
    private readonly Lazy<DashboardViewModel> _dashboard;
    private readonly Lazy<UserManagementViewModel> _userManagement;
    private readonly Lazy<AllCapsulesViewModel> _allCapsules;
    private readonly Lazy<AccessLogsViewModel> _accessLogs;

    [ObservableProperty] private object? _currentPage;
    [ObservableProperty] private AppTheme _currentTheme;
    [ObservableProperty] private AppLanguage _currentLanguage;
    [ObservableProperty] private bool _isAdmin;
    [ObservableProperty] private string _username = string.Empty;

    public event Action? LogoutRequested;

    public ShellViewModel(
        NavigationService navigation,
        ThemeService themeService,
        LocalizationService localizationService,
        SessionService session,
        CapsuleService capsuleService,
        UserService userService,
        DataService dataService)
    {
        _navigation = navigation;
        _themeService = themeService;
        _localizationService = localizationService;
        _session = session;

        _myCapsules    = new Lazy<MyCapsulesViewModel>(() => new MyCapsulesViewModel(capsuleService, session));
        _profile       = new Lazy<ProfileViewModel>(() => new ProfileViewModel(userService, session));
        _about         = new Lazy<AboutViewModel>();
        _dashboard     = new Lazy<DashboardViewModel>(() => new DashboardViewModel(dataService));
        _userManagement = new Lazy<UserManagementViewModel>(() => new UserManagementViewModel(userService, session));
        _allCapsules   = new Lazy<AllCapsulesViewModel>(() => new AllCapsulesViewModel(dataService));
        _accessLogs    = new Lazy<AccessLogsViewModel>(() => new AccessLogsViewModel(dataService));

        Username = session.CurrentUser?.Username ?? string.Empty;
        IsAdmin  = session.IsAdmin;
        CurrentTheme = themeService.Current;
        CurrentLanguage = localizationService.Current;

        // Перша сторінка залежить від ролі
        if (IsAdmin)
        {
            _dashboard.Value.LoadStats();
            CurrentPage = _dashboard.Value;
        }
        else
        {
            _myCapsules.Value.LoadCapsules();
            CurrentPage = _myCapsules.Value;
        }
    }

    [RelayCommand] private void GoMyCapsules()     { _myCapsules.Value.LoadCapsules(); CurrentPage = _myCapsules.Value; }
    [RelayCommand] private void GoProfile()        { CurrentPage = _profile.Value; }
    [RelayCommand] private void GoAbout()          { CurrentPage = _about.Value; }
    [RelayCommand] private void GoDashboard()      { _dashboard.Value.LoadStats(); CurrentPage = _dashboard.Value; }
    [RelayCommand] private void GoUserManagement() { _userManagement.Value.LoadUsers(); CurrentPage = _userManagement.Value; }
    [RelayCommand] private void GoAllCapsules()    { _allCapsules.Value.Load(); CurrentPage = _allCapsules.Value; }
    [RelayCommand] private void GoAccessLogs()     { _accessLogs.Value.Load(); CurrentPage = _accessLogs.Value; }

    [RelayCommand]
    private void ToggleTheme()
    {
        var next = CurrentTheme == AppTheme.Dark ? AppTheme.Light : AppTheme.Dark;
        _themeService.Apply(next);
        CurrentTheme = next;
    }

    [RelayCommand]
    private void ToggleLanguage()
    {
        var next = CurrentLanguage == AppLanguage.Ukrainian ? AppLanguage.English : AppLanguage.Ukrainian;
        _localizationService.Apply(next);
        CurrentLanguage = next;
    }

    [RelayCommand]
    private void Logout() => LogoutRequested?.Invoke();
}
