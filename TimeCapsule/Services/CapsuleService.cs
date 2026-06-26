using System.IO;
using TimeCapsule.Models;

namespace TimeCapsule.Services;

public class CapsuleService
{
    private readonly DataService _dataService;

    public CapsuleService(DataService dataService)
    {
        _dataService = dataService;
    }

    public List<Capsule> GetByUser(Guid userId)
    {
        var capsules = _dataService.Load<Capsule>(AppConstants.CapsulesFileName);
        var today = DateTime.Today;
        var userCapsules = capsules.Where(c => c.UserId == userId).ToList();

        // Автоматично відкриваємо капсули, термін яких вже настав
        bool changed = false;
        foreach (var c in userCapsules.Where(c => !c.IsCurrentlyOpened &&
                                                   c.UnlockDate.ToLocalTime().Date <= today))
        {
            c.IsCurrentlyOpened = true;
            var idx = capsules.FindIndex(x => x.Id == c.Id);
            if (idx >= 0) capsules[idx] = c;
            changed = true;
        }
        if (changed)
            _dataService.Save(AppConstants.CapsulesFileName, capsules);

        return userCapsules;
    }

    public Capsule Create(Guid userId, string title, DateTime unlockDate)
    {
        ValidateCapsuleInput(title, unlockDate);

        var capsules = _dataService.Load<Capsule>(AppConstants.CapsulesFileName);

        var capsule = new Capsule
        {
            UserId = userId,
            Title = title.Trim(),
            UnlockDate = unlockDate,
            RemainingAttempts = AppConstants.DefaultRemainingAttempts
        };

        capsules.Add(capsule);
        _dataService.Save(AppConstants.CapsulesFileName, capsules);

        return capsule;
    }

    public void Update(Capsule updated)
    {
        ValidateCapsuleInput(updated.Title, updated.UnlockDate);

        var capsules = _dataService.Load<Capsule>(AppConstants.CapsulesFileName);
        var index = capsules.FindIndex(c => c.Id == updated.Id);

        if (index < 0)
            throw new InvalidOperationException(AppConstants.ErrorCapsuleNotFound);

        capsules[index] = updated;
        _dataService.Save(AppConstants.CapsulesFileName, capsules);
    }

    public void Delete(Guid capsuleId)
    {
        var capsules = _dataService.Load<Capsule>(AppConstants.CapsulesFileName);
        var removed = capsules.RemoveAll(c => c.Id == capsuleId);

        if (removed == 0)
            throw new InvalidOperationException(AppConstants.ErrorCapsuleNotFound);

        _dataService.Save(AppConstants.CapsulesFileName, capsules);

        // Cascade: видаляємо прикріплення та логи
        var attachments = _dataService.Load<MediaAttachment>(AppConstants.AttachmentsFileName);
        attachments.RemoveAll(a => a.CapsuleId == capsuleId);
        _dataService.Save(AppConstants.AttachmentsFileName, attachments);

        var logs = _dataService.Load<AccessLog>(AppConstants.AccessLogsFileName);
        logs.RemoveAll(l => l.CapsuleId == capsuleId);
        _dataService.Save(AppConstants.AccessLogsFileName, logs);
    }

    /// <summary>
    /// Спроба відкрити капсулу. Зменшує лічильник спроб і логує результат.
    /// Капсула вважається доступною, якщо настала або минула дата розблокування
    /// у локальному часовому поясі (порівнюємо тільки дати без часу).
    /// </summary>
    public void TryOpen(Guid capsuleId)
    {
        var capsules = _dataService.Load<Capsule>(AppConstants.CapsulesFileName);
        var capsule = capsules.FirstOrDefault(c => c.Id == capsuleId)
                      ?? throw new InvalidOperationException(AppConstants.ErrorCapsuleNotFound);

        if (capsule.RemainingAttempts <= 0)
            throw new InvalidOperationException(AppConstants.ErrorNoAttemptsLeft);

        // Порівнюємо тільки дати (без часу) у локальному часовому поясі
        var unlockLocalDate = capsule.UnlockDate.ToLocalTime().Date;
        var isUnlocked = DateTime.Today >= unlockLocalDate;

        capsule.RemainingAttempts--;
        capsule.IsCurrentlyOpened = isUnlocked;

        _dataService.Save(AppConstants.CapsulesFileName, capsules);

        LogAccess(capsuleId, isUnlocked);

        if (!isUnlocked)
            throw new InvalidOperationException(
                string.Format(AppConstants.ErrorCapsuleLocked, unlockLocalDate));
    }

    private void LogAccess(Guid capsuleId, bool success)
    {
        var logs = _dataService.Load<AccessLog>(AppConstants.AccessLogsFileName);
        logs.Add(new AccessLog { CapsuleId = capsuleId, IsSuccessful = success });
        _dataService.Save(AppConstants.AccessLogsFileName, logs);
    }

    private static void ValidateCapsuleInput(string title, DateTime unlockDate)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException(AppConstants.ErrorValidationTitle);

        // Порівнюємо тільки дати (без часу), щоб вибір "сьогодні" відхилявся,
        // а вибір "завтра" — завжди проходив незалежно від поточного часу доби.
        if (unlockDate.ToLocalTime().Date <= DateTime.Today)
            throw new ArgumentException(AppConstants.ErrorValidationUnlockDate);
    }

    public MediaAttachment? GetAttachment(Guid capsuleId)
    {
        var attachments = _dataService.Load<MediaAttachment>(AppConstants.AttachmentsFileName);
        return attachments.FirstOrDefault(a => a.CapsuleId == capsuleId);
    }

    public void SaveAttachment(Guid capsuleId, string message, string filePath)
    {
        var attachments = _dataService.Load<MediaAttachment>(AppConstants.AttachmentsFileName);
        var attachment = attachments.FirstOrDefault(a => a.CapsuleId == capsuleId);

        if (attachment == null)
        {
            attachment = new MediaAttachment { CapsuleId = capsuleId };
            attachments.Add(attachment);
        }

        attachment.TextMessage = message;
        attachment.FilePath = filePath;
        attachment.ContentType = string.IsNullOrWhiteSpace(filePath) ? "" : Path.GetExtension(filePath);

        _dataService.Save(AppConstants.AttachmentsFileName, attachments);
    }

    public string SaveAttachmentFile(string sourceFilePath)
    {
        if (string.IsNullOrWhiteSpace(sourceFilePath) || !File.Exists(sourceFilePath))
            return string.Empty;

        var attachmentsFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Attachments");
        if (!Directory.Exists(attachmentsFolder))
            Directory.CreateDirectory(attachmentsFolder);

        var destFileName = Guid.NewGuid().ToString() + Path.GetExtension(sourceFilePath);
        var destPath = Path.Combine(attachmentsFolder, destFileName);

        File.Copy(sourceFilePath, destPath, true);
        return destPath;
    }

    public void ForceOpen(Guid capsuleId)
    {
        var capsules = _dataService.Load<Capsule>(AppConstants.CapsulesFileName);
        var capsule = capsules.FirstOrDefault(c => c.Id == capsuleId)
            ?? throw new KeyNotFoundException(AppConstants.ErrorCapsuleNotFound);

        capsule.IsCurrentlyOpened = true;
        _dataService.Save(AppConstants.CapsulesFileName, capsules);
        LogAccess(capsuleId, true);
    }

    /// <summary>Примусово запечатує капсулу назад (скидає IsCurrentlyOpened = false).</summary>
    public void ForceClosed(Guid capsuleId)
    {
        var capsules = _dataService.Load<Capsule>(AppConstants.CapsulesFileName);
        var capsule = capsules.FirstOrDefault(c => c.Id == capsuleId)
            ?? throw new KeyNotFoundException(AppConstants.ErrorCapsuleNotFound);

        capsule.IsCurrentlyOpened = false;
        _dataService.Save(AppConstants.CapsulesFileName, capsules);
    }
}
