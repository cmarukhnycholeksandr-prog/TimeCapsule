using TimeCapsule.Models;

namespace TimeCapsule.Services;

/// <summary>
/// Єдине джерело правди про поточного залогіненого користувача.
/// </summary>
public class SessionService
{
    public User? CurrentUser { get; private set; }

    public bool IsLoggedIn => CurrentUser is not null;
    public bool IsAdmin => CurrentUser?.Role == UserRole.Admin;

    public void SetUser(User user) => CurrentUser = user;

    public void Clear() => CurrentUser = null;
}
