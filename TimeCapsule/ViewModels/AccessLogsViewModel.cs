using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using TimeCapsule.Models;
using TimeCapsule.Services;

namespace TimeCapsule.ViewModels;

public partial class AccessLogsViewModel : ObservableObject
{
    private readonly DataService _dataService;

    [ObservableProperty] private ObservableCollection<AccessLogEntry> _logs = [];
    [ObservableProperty] private int _filterIndex = 0; // 0=All 1=Success 2=Failed

    private List<AccessLogEntry> _all = [];

    public AccessLogsViewModel(DataService dataService)
    {
        _dataService = dataService;
        Load();
    }

    public void Load()
    {
        var rawLogs  = _dataService.Load<AccessLog>(AppConstants.AccessLogsFileName);
        var capsules = _dataService.Load<Capsule>(AppConstants.CapsulesFileName)
                                   .ToDictionary(c => c.Id, c => c.Title);

        _all = rawLogs
            .OrderByDescending(l => l.AttemptDate)
            .Select(l => new AccessLogEntry(
                l.Id, l.CapsuleId,
                capsules.GetValueOrDefault(l.CapsuleId, "— видалено —"),
                l.AttemptDate, l.IsSuccessful))
            .ToList();

        ApplyFilter();
    }

    private void ApplyFilter()
    {
        var q = FilterIndex switch
        {
            1 => _all.Where(l => l.IsSuccessful),
            2 => _all.Where(l => !l.IsSuccessful),
            _ => _all.AsEnumerable()
        };
        Logs = new ObservableCollection<AccessLogEntry>(q);
    }

    partial void OnFilterIndexChanged(int value) => ApplyFilter();
}

/// <summary>
/// Проекційний DTO для відображення у таблиці (додає назву капсули).
/// </summary>
public record AccessLogEntry(
    Guid Id,
    Guid CapsuleId,
    string CapsuleTitle,
    DateTime AttemptDate,
    bool IsSuccessful);
