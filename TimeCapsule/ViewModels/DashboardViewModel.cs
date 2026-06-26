using CommunityToolkit.Mvvm.ComponentModel;
using TimeCapsule.Models;
using TimeCapsule.Services;

namespace TimeCapsule.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    private readonly DataService _dataService;

    [ObservableProperty] private int _totalUsers;
    [ObservableProperty] private int _totalCapsules;
    [ObservableProperty] private int _openCapsules;
    [ObservableProperty] private int _closedCapsules;
    [ObservableProperty] private int _totalAttempts;
    [ObservableProperty] private int _successfulAttempts;
    [ObservableProperty] private List<AccessLog> _recentLogs = [];

    public DashboardViewModel(DataService dataService)
    {
        _dataService = dataService;
        LoadStats();
    }

    public void LoadStats()
    {
        var users    = _dataService.Load<User>(AppConstants.UsersFileName);
        var capsules = _dataService.Load<Capsule>(AppConstants.CapsulesFileName);
        var logs     = _dataService.Load<AccessLog>(AppConstants.AccessLogsFileName);

        TotalUsers        = users.Count;
        TotalCapsules     = capsules.Count;
        OpenCapsules      = capsules.Count(c => c.IsCurrentlyOpened);
        ClosedCapsules    = capsules.Count(c => !c.IsCurrentlyOpened);
        TotalAttempts     = logs.Count;
        SuccessfulAttempts = logs.Count(l => l.IsSuccessful);
        RecentLogs        = [.. logs.OrderByDescending(l => l.AttemptDate).Take(10)];
    }
}
