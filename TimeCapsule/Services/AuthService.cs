using TimeCapsule.Models;
using BC = BCrypt.Net.BCrypt;

namespace TimeCapsule.Services;

public class AuthService
{
    private readonly DataService _dataService;

    public AuthService(DataService dataService)
    {
        _dataService = dataService;
        SeedDefaultAdmin();
    }

    private void SeedDefaultAdmin()
    {
        try
        {
            var users = _dataService.Load<User>(AppConstants.UsersFileName);
            if (users.Count == 0)
            {
                var adminUser = new User
                {
                    Username = "admin",
                    PasswordHash = BC.HashPassword("admin123"),
                    Role = UserRole.Admin,
                    CreatedAt = DateTime.UtcNow
                };
                users.Add(adminUser);
                _dataService.Save(AppConstants.UsersFileName, users);
            }
        }
        catch
        {
            // Ignore seeding errors
        }
    }

    /// <summary>
    /// Повертає зареєстрованого користувача або кидає виняток із описовим повідомленням.
    /// </summary>
    public User Register(string username, string password)
    {
        ValidateCredentials(username, password);

        var users = _dataService.Load<User>(AppConstants.UsersFileName);

        if (users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException(AppConstants.ErrorUserExists);

        var newUser = new User
        {
            Username = username.Trim(),
            PasswordHash = BC.HashPassword(password),
            Role = users.Count == 0 ? UserRole.Admin : UserRole.User
        };

        users.Add(newUser);
        _dataService.Save(AppConstants.UsersFileName, users);

        return newUser;
    }

    public User Login(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Логін та пароль не можуть бути порожніми.");

        var users = _dataService.Load<User>(AppConstants.UsersFileName);
        var user = users.FirstOrDefault(u => u.Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase))
                   ?? throw new InvalidOperationException(AppConstants.ErrorUserNotFound);

        if (!BC.Verify(password, user.PasswordHash))
            throw new InvalidOperationException(AppConstants.ErrorInvalidPassword);

        return user;
    }

    private static void ValidateCredentials(string username, string password)
    {
        if (username.Trim().Length < AppConstants.MinUsernameLength || username.Trim().Length > AppConstants.MaxUsernameLength)
            throw new ArgumentException(string.Format(AppConstants.ErrorValidationUsername, AppConstants.MinUsernameLength, AppConstants.MaxUsernameLength));

        if (password.Length < AppConstants.MinPasswordLength)
            throw new ArgumentException(string.Format(AppConstants.ErrorValidationPassword, AppConstants.MinPasswordLength));
    }
}
