using TimeCapsule.Models;
using BC = BCrypt.Net.BCrypt;

namespace TimeCapsule.Services;

/// <summary>
/// CRUD операції над користувачами — виключно для адміністраторів.
/// </summary>
public class UserService
{
    private readonly DataService _dataService;

    public UserService(DataService dataService) => _dataService = dataService;

    public List<User> GetAll() =>
        _dataService.Load<User>(AppConstants.UsersFileName)
                    .OrderBy(u => u.CreatedAt)
                    .ToList();

    public void UpdateRole(Guid userId, UserRole newRole)
    {
        var users = _dataService.Load<User>(AppConstants.UsersFileName);
        var user = users.FirstOrDefault(u => u.Id == userId)
                   ?? throw new InvalidOperationException(AppConstants.ErrorUserNotFound);

        user.Role = newRole;
        _dataService.Save(AppConstants.UsersFileName, users);
    }

    public void Delete(Guid userId)
    {
        var users = _dataService.Load<User>(AppConstants.UsersFileName);
        if (users.RemoveAll(u => u.Id == userId) == 0)
            throw new InvalidOperationException(AppConstants.ErrorUserNotFound);

        _dataService.Save(AppConstants.UsersFileName, users);

        // Cascade: видаляємо всі капсули та пов'язані дані
        var capsules = _dataService.Load<Capsule>(AppConstants.CapsulesFileName);
        var capsuleIds = capsules.Where(c => c.UserId == userId).Select(c => c.Id).ToHashSet();
        capsules.RemoveAll(c => c.UserId == userId);
        _dataService.Save(AppConstants.CapsulesFileName, capsules);

        var attachments = _dataService.Load<MediaAttachment>(AppConstants.AttachmentsFileName);
        attachments.RemoveAll(a => capsuleIds.Contains(a.CapsuleId));
        _dataService.Save(AppConstants.AttachmentsFileName, attachments);

        var logs = _dataService.Load<AccessLog>(AppConstants.AccessLogsFileName);
        logs.RemoveAll(l => capsuleIds.Contains(l.CapsuleId));
        _dataService.Save(AppConstants.AccessLogsFileName, logs);
    }

    public void ChangePassword(Guid userId, string newPassword)
    {
        if (newPassword.Length < AppConstants.MinPasswordLength)
            throw new ArgumentException(string.Format(AppConstants.ErrorValidationPassword, AppConstants.MinPasswordLength));

        var users = _dataService.Load<User>(AppConstants.UsersFileName);
        var user = users.FirstOrDefault(u => u.Id == userId)
                   ?? throw new InvalidOperationException(AppConstants.ErrorUserNotFound);

        user.PasswordHash = BC.HashPassword(newPassword);
        _dataService.Save(AppConstants.UsersFileName, users);
    }

    public (int TotalUsers, int AdminCount, int UserCount) GetStats()
    {
        var users = _dataService.Load<User>(AppConstants.UsersFileName);
        return (users.Count, users.Count(u => u.Role == UserRole.Admin), users.Count(u => u.Role == UserRole.User));
    }
}
