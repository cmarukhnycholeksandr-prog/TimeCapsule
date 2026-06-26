using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using TimeCapsule.Models;
using TimeCapsule.Services;

namespace TimeCapsule.ViewModels;

public partial class MyCapsulesViewModel : ObservableObject
{
    private readonly CapsuleService _capsuleService;
    private readonly SessionService _session;
    private List<Capsule> _allCapsules = [];

    [ObservableProperty] private ObservableCollection<Capsule> _capsules = [];
    [ObservableProperty] private Capsule? _selectedCapsule;
    [ObservableProperty] private string _searchQuery = string.Empty;
    [ObservableProperty] private int _filterIndex = 0;   // 0=All 1=Open 2=Closed
    [ObservableProperty] private int _sortIndex = 0;     // 0=Asc 1=Desc
    [ObservableProperty] private int _currentPage = 1;
    [ObservableProperty] private int _totalPages = 1;
    [ObservableProperty] private string _errorMessage = string.Empty;
    [ObservableProperty] private bool _hasError;
    [ObservableProperty] private string _statusMessage = string.Empty;
    [ObservableProperty] private bool _isFormVisible;
    [ObservableProperty] private bool _isEditMode;
    [ObservableProperty] private string _formTitle = string.Empty;
    [ObservableProperty] private DateTime _formUnlockDate = DateTime.Today.AddDays(1);
    [ObservableProperty] private string _formMessage = string.Empty;
    [ObservableProperty] private string _formFilePath = string.Empty;
    [ObservableProperty] private string _openedMessage = string.Empty;
    [ObservableProperty] private string _openedFilePath = string.Empty;
    [ObservableProperty] private bool _hasOpenedFile;
    [ObservableProperty] private bool _canOpenSelected;
    [ObservableProperty] private bool _canCloseSelected;

    public MyCapsulesViewModel(CapsuleService capsuleService, SessionService session)
    {
        _capsuleService = capsuleService;
        _session = session;
        LoadCapsules();
    }

    public void LoadCapsules()
    {
        try
        {
            _allCapsules = _capsuleService.GetByUser(_session.CurrentUser!.Id);
            ApplyView();
        }
        catch (Exception ex) { ShowError(string.Format(AppConstants.ErrorFileRead, ex.Message)); }
    }

    private void ApplyView()
    {
        var q = _allCapsules.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(SearchQuery))
            q = q.Where(c => c.Title.Contains(SearchQuery.Trim(), StringComparison.OrdinalIgnoreCase));

        q = FilterIndex switch
        {
            1 => q.Where(c => c.IsCurrentlyOpened),
            2 => q.Where(c => !c.IsCurrentlyOpened),
            _ => q
        };

        q = SortIndex == 1
            ? q.OrderByDescending(c => c.UnlockDate)
            : q.OrderBy(c => c.UnlockDate);

        var list = q.ToList();
        TotalPages = Math.Max(1, (int)Math.Ceiling((double)list.Count / AppConstants.PageSize));
        CurrentPage = Math.Clamp(CurrentPage, 1, TotalPages);

        Capsules = new ObservableCollection<Capsule>(
            list.Skip((CurrentPage - 1) * AppConstants.PageSize).Take(AppConstants.PageSize));
    }

    partial void OnSearchQueryChanged(string value) => ApplyView();
    partial void OnFilterIndexChanged(int value)    { CurrentPage = 1; ApplyView(); }
    partial void OnSortIndexChanged(int value)      => ApplyView();

    partial void OnSelectedCapsuleChanged(Capsule? value)
    {
        ClearOpenedContent();
        CanOpenSelected  = value != null && !value.IsCurrentlyOpened;
        CanCloseSelected = value != null && value.IsCurrentlyOpened;
        if (value != null && value.IsCurrentlyOpened)
        {
            LoadOpenedContent(value.Id);
        }
    }

    [RelayCommand] private void PreviousPage() { if (CurrentPage > 1) { CurrentPage--; ApplyView(); } }
    [RelayCommand] private void NextPage()     { if (CurrentPage < TotalPages) { CurrentPage++; ApplyView(); } }

    [RelayCommand]
    private void ShowCreateForm()
    {
        FormTitle = string.Empty;
        FormUnlockDate = DateTime.Today.AddDays(1); // локальна дата вибору
        FormMessage = string.Empty;
        FormFilePath = string.Empty;
        IsEditMode = false;
        IsFormVisible = true;
        ClearMessages();
    }

    [RelayCommand]
    private void ShowEditForm()
    {
        if (SelectedCapsule is null) return;
        FormTitle = SelectedCapsule.Title;
        // Конвертуємо збережену UTC дату назад у локальну для DatePicker
        FormUnlockDate = SelectedCapsule.UnlockDate.ToLocalTime().Date;

        var attachment = _capsuleService.GetAttachment(SelectedCapsule.Id);
        FormMessage = attachment?.TextMessage ?? string.Empty;
        FormFilePath = attachment?.FilePath ?? string.Empty;

        IsEditMode = true;
        IsFormVisible = true;
        ClearMessages();
    }

    [RelayCommand]
    private void SaveCapsule()
    {
        ClearMessages();
        try
        {
            string finalFilePath = FormFilePath;
            if (!string.IsNullOrWhiteSpace(FormFilePath) && File.Exists(FormFilePath))
            {
                var attachmentsFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Attachments");
                if (!FormFilePath.StartsWith(attachmentsFolder, StringComparison.OrdinalIgnoreCase))
                {
                    finalFilePath = _capsuleService.SaveAttachmentFile(FormFilePath);
                }
            }

            // Дата вибрана як локальна (лише дата без часу)
            // Ставимо початок наступного дня (00:00:00 наступного дня) у UTC,
            // щоб капсула стала доступною з початку обраного дня у локальній TZ
            var unlockUtc = FormUnlockDate.Date.ToUniversalTime();

            if (IsEditMode && SelectedCapsule is not null)
            {
                SelectedCapsule.Title = FormTitle;
                SelectedCapsule.UnlockDate = unlockUtc;
                _capsuleService.Update(SelectedCapsule);

                _capsuleService.SaveAttachment(SelectedCapsule.Id, FormMessage, finalFilePath);
                StatusMessage = "✅ Капсулу успішно оновлено.";
            }
            else
            {
                var newCapsule = _capsuleService.Create(_session.CurrentUser!.Id, FormTitle, unlockUtc);
                _capsuleService.SaveAttachment(newCapsule.Id, FormMessage, finalFilePath);
                StatusMessage = "✅ Капсулу успішно створено.";
            }
            IsFormVisible = false;
            LoadCapsules();
        }
        catch (Exception ex) { ShowError(ex.Message); }
    }

    [RelayCommand]
    private void DeleteCapsule()
    {
        if (SelectedCapsule is null) return;
        ClearMessages();
        try
        {
            _capsuleService.Delete(SelectedCapsule.Id);
            SelectedCapsule = null;
            StatusMessage = "🗑 Капсулу видалено.";
            LoadCapsules();
        }
        catch (Exception ex) { ShowError(ex.Message); }
    }

    [RelayCommand]
    private void TryOpenCapsule()
    {
        if (SelectedCapsule is null) return;
        var selectedId = SelectedCapsule.Id;
        ClearMessages();
        try
        {
            _capsuleService.TryOpen(selectedId);
            StatusMessage = "🔓 Капсула відкрита!";
            LoadCapsules();
            SelectedCapsule = Capsules.FirstOrDefault(c => c.Id == selectedId);
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
            LoadCapsules();
            SelectedCapsule = Capsules.FirstOrDefault(c => c.Id == selectedId);
        }
    }

    [RelayCommand]
    private void ForceOpenCapsule()
    {
        if (SelectedCapsule is null) return;
        ClearMessages();
        try
        {
            var selectedId = SelectedCapsule.Id;
            _capsuleService.ForceOpen(selectedId);
            StatusMessage = "🔓 Капсулу успішно відчинено (Тест)!";
            LoadCapsules();
            SelectedCapsule = Capsules.FirstOrDefault(c => c.Id == selectedId);
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
    }

    [RelayCommand]
    private void CloseCapsule()
    {
        if (SelectedCapsule is null) return;
        var selectedId = SelectedCapsule.Id;
        ClearMessages();
        try
        {
            _capsuleService.ForceClosed(selectedId);
            StatusMessage = "🔒 Капсулу знову запечатано.";
            LoadCapsules();
            SelectedCapsule = Capsules.FirstOrDefault(c => c.Id == selectedId);
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
    }

    [RelayCommand]
    private void OpenAttachedFile()
    {
        if (string.IsNullOrWhiteSpace(OpenedFilePath) || !File.Exists(OpenedFilePath))
            return;

        try
        {
            var psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = OpenedFilePath,
                UseShellExecute = true
            };
            System.Diagnostics.Process.Start(psi);
        }
        catch (Exception ex)
        {
            ShowError($"Не вдалося відкрити файл: {ex.Message}");
        }
    }

    private void LoadOpenedContent(Guid capsuleId)
    {
        var attachment = _capsuleService.GetAttachment(capsuleId);
        if (attachment != null)
        {
            OpenedMessage = attachment.TextMessage;
            OpenedFilePath = attachment.FilePath;
            HasOpenedFile = !string.IsNullOrWhiteSpace(attachment.FilePath) && File.Exists(attachment.FilePath);
        }
        else
        {
            ClearOpenedContent();
        }
    }

    private void ClearOpenedContent()
    {
        OpenedMessage = string.Empty;
        OpenedFilePath = string.Empty;
        HasOpenedFile = false;
    }

    [RelayCommand] private void CancelForm() { IsFormVisible = false; ClearMessages(); }

    private void ShowError(string msg) { ErrorMessage = msg; HasError = true; }
    private void ClearMessages() { ErrorMessage = string.Empty; HasError = false; StatusMessage = string.Empty; }
}
