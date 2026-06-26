using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using TimeCapsule.Models;
using TimeCapsule.Services;

namespace TimeCapsule.ViewModels;

public partial class UserManagementViewModel : ObservableObject
{
    private readonly UserService _userService;
    private readonly SessionService _session;

    [ObservableProperty] private ObservableCollection<User> _users = [];
    [ObservableProperty] private string _searchQuery = string.Empty;
    [ObservableProperty] private string _errorMessage = string.Empty;
    [ObservableProperty] private bool _hasError;
    [ObservableProperty] private string _statusMessage = string.Empty;

    private List<User> _allUsers = [];

    public UserManagementViewModel(UserService userService, SessionService session)
    {
        _userService = userService;
        _session = session;
        LoadUsers();
    }

    public void LoadUsers()
    {
        _allUsers = _userService.GetAll();
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        var q = _allUsers.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(SearchQuery))
            q = q.Where(u => u.Username.Contains(SearchQuery.Trim(), StringComparison.OrdinalIgnoreCase));
        Users = new ObservableCollection<User>(q);
    }

    partial void OnSearchQueryChanged(string value) => ApplyFilter();

    [RelayCommand]
    private void ToggleRole(User user)
    {
        if (user.Id == _session.CurrentUser!.Id) return; // не можна змінити свою роль

        ClearMessages();
        try
        {
            var newRole = user.Role == UserRole.Admin ? UserRole.User : UserRole.Admin;
            _userService.UpdateRole(user.Id, newRole);
            StatusMessage = $"✅ Роль {user.Username} змінено.";
            LoadUsers();
        }
        catch (Exception ex) { ShowError(ex.Message); }
    }

    [RelayCommand]
    private void DeleteUser(User user)
    {
        if (user.Id == _session.CurrentUser!.Id) return; // не можна видалити себе

        ClearMessages();
        try
        {
            _userService.Delete(user.Id);
            StatusMessage = $"🗑 Користувача {user.Username} видалено.";
            LoadUsers();
        }
        catch (Exception ex) { ShowError(ex.Message); }
    }

    private void ShowError(string msg) { ErrorMessage = msg; HasError = true; }
    private void ClearMessages() { ErrorMessage = string.Empty; HasError = false; StatusMessage = string.Empty; }
}
