using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using TimeCapsule.Models;
using TimeCapsule.Services;

namespace TimeCapsule.ViewModels;

public partial class AllCapsulesViewModel : ObservableObject
{
    private readonly DataService _dataService;
    private List<Capsule> _all = [];

    [ObservableProperty] private ObservableCollection<Capsule> _capsules = [];
    [ObservableProperty] private string _searchQuery = string.Empty;
    [ObservableProperty] private int _filterIndex = 0;
    [ObservableProperty] private int _currentPage = 1;
    [ObservableProperty] private int _totalPages = 1;

    public AllCapsulesViewModel(DataService dataService)
    {
        _dataService = dataService;
        Load();
    }

    public void Load()
    {
        _all = _dataService.Load<Capsule>(AppConstants.CapsulesFileName);
        ApplyView();
    }

    private void ApplyView()
    {
        var q = _all.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(SearchQuery))
            q = q.Where(c => c.Title.Contains(SearchQuery.Trim(), StringComparison.OrdinalIgnoreCase));

        q = FilterIndex switch { 1 => q.Where(c => c.IsCurrentlyOpened), 2 => q.Where(c => !c.IsCurrentlyOpened), _ => q };
        q = q.OrderBy(c => c.UnlockDate);

        var list = q.ToList();
        TotalPages = Math.Max(1, (int)Math.Ceiling((double)list.Count / AppConstants.PageSize));
        CurrentPage = Math.Clamp(CurrentPage, 1, TotalPages);
        Capsules = new ObservableCollection<Capsule>(list.Skip((CurrentPage - 1) * AppConstants.PageSize).Take(AppConstants.PageSize));
    }

    partial void OnSearchQueryChanged(string value) => ApplyView();
    partial void OnFilterIndexChanged(int value) { CurrentPage = 1; ApplyView(); }
}
