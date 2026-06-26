using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using TimeCapsule.Models;
using TimeCapsule.Services;

namespace TimeCapsule.ViewModels;

public enum CapsuleFilterStatus { All, Opened, Closed }
public enum CapsuleSortOrder { UnlockDateAsc, UnlockDateDesc }

public partial class MainViewModel : ObservableObject
{
    private readonly CapsuleService _capsuleService;
    private readonly User _currentUser;

    private List<Capsule> _allCapsules = [];

    [ObservableProperty]
    private ObservableCollection<Capsule> _capsules = [];

    [ObservableProperty]
    private Capsule? _selectedCapsule;

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    [ObservableProperty]
    private CapsuleFilterStatus _filterStatus = CapsuleFilterStatus.All;

    [ObservableProperty]
    private CapsuleSortOrder _sortOrder = CapsuleSortOrder.UnlockDateAsc;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _hasError;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    // Пагінація
    [ObservableProperty]
    private int _currentPage = 1;

    [ObservableProperty]
    private int _totalPages = 1;

    // Форма створення/редагування
    [ObservableProperty]
    private string _formTitle = string.Empty;

    [ObservableProperty]
    private DateTime _formUnlockDate = DateTime.Today.AddDays(1);

    [ObservableProperty]
    private bool _isFormVisible;

    [ObservableProperty]
    private bool _isEditMode;

    public string CurrentUsername => _currentUser.Username;
    public bool IsAdmin => _currentUser.Role == UserRole.Admin;

    public MainViewModel(CapsuleService capsuleService, User currentUser)
    {
        _capsuleService = capsuleService;
        _currentUser = currentUser;
        LoadCapsules();
    }

    private void LoadCapsules()
    {
        try
        {
            _allCapsules = _capsuleService.GetByUser(_currentUser.Id);
            ApplyFiltersAndPaging();
        }
        catch (Exception ex)
        {
            ShowError(string.Format(AppConstants.ErrorFileRead, ex.Message));
        }
    }

    private void ApplyFiltersAndPaging()
    {
        var query = _allCapsules.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(SearchQuery))
            query = query.Where(c => c.Title.Contains(SearchQuery.Trim(), StringComparison.OrdinalIgnoreCase));

        query = FilterStatus switch
        {
            CapsuleFilterStatus.Opened => query.Where(c => c.IsCurrentlyOpened),
            CapsuleFilterStatus.Closed => query.Where(c => !c.IsCurrentlyOpened),
            _ => query
        };

        query = SortOrder switch
        {
            CapsuleSortOrder.UnlockDateDesc => query.OrderByDescending(c => c.UnlockDate),
            _ => query.OrderBy(c => c.UnlockDate)
        };

        var filtered = query.ToList();
        TotalPages = Math.Max(1, (int)Math.Ceiling((double)filtered.Count / AppConstants.PageSize));
        CurrentPage = Math.Clamp(CurrentPage, 1, TotalPages);

        var page = filtered
            .Skip((CurrentPage - 1) * AppConstants.PageSize)
            .Take(AppConstants.PageSize);

        Capsules = new ObservableCollection<Capsule>(page);
    }

    partial void OnSearchQueryChanged(string value) => ApplyFiltersAndPaging();
    partial void OnFilterStatusChanged(CapsuleFilterStatus value) { CurrentPage = 1; ApplyFiltersAndPaging(); }
    partial void OnSortOrderChanged(CapsuleSortOrder value) => ApplyFiltersAndPaging();

    [RelayCommand]
    private void NextPage()
    {
        if (CurrentPage < TotalPages) { CurrentPage++; ApplyFiltersAndPaging(); }
    }

    [RelayCommand]
    private void PreviousPage()
    {
        if (CurrentPage > 1) { CurrentPage--; ApplyFiltersAndPaging(); }
    }

    [RelayCommand]
    private void ShowCreateForm()
    {
        FormTitle = string.Empty;
        FormUnlockDate = DateTime.Today.AddDays(1);
        IsEditMode = false;
        IsFormVisible = true;
        ClearError();
    }

    [RelayCommand]
    private void ShowEditForm()
    {
        if (SelectedCapsule is null) return;

        FormTitle = SelectedCapsule.Title;
        FormUnlockDate = SelectedCapsule.UnlockDate.ToLocalTime();
        IsEditMode = true;
        IsFormVisible = true;
        ClearError();
    }

    [RelayCommand]
    private void SaveCapsule()
    {
        ClearError();

        try
        {
            if (IsEditMode && SelectedCapsule is not null)
            {
                SelectedCapsule.Title = FormTitle;
                SelectedCapsule.UnlockDate = FormUnlockDate.ToUniversalTime();
                _capsuleService.Update(SelectedCapsule);
                StatusMessage = "Капсулу успішно оновлено.";
            }
            else
            {
                _capsuleService.Create(_currentUser.Id, FormTitle, FormUnlockDate.ToUniversalTime());
                StatusMessage = "Капсулу успішно створено.";
            }

            IsFormVisible = false;
            LoadCapsules();
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
    }

    [RelayCommand]
    private void DeleteCapsule()
    {
        if (SelectedCapsule is null) return;

        ClearError();

        try
        {
            _capsuleService.Delete(SelectedCapsule.Id);
            SelectedCapsule = null;
            StatusMessage = "Капсулу видалено.";
            LoadCapsules();
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
    }

    [RelayCommand]
    private void TryOpenCapsule()
    {
        if (SelectedCapsule is null) return;

        ClearError();

        try
        {
            _capsuleService.TryOpen(SelectedCapsule.Id);
            StatusMessage = "Капсула відкрита!";
            LoadCapsules();
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
            LoadCapsules(); // оновлюємо кількість спроб навіть при помилці
        }
    }

    [RelayCommand]
    private void CancelForm()
    {
        IsFormVisible = false;
        ClearError();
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
        StatusMessage = string.Empty;
    }
}
