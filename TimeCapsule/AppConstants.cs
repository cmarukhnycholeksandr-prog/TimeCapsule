namespace TimeCapsule;

public static class AppConstants
{
    // Папки та файли
    public const string DataFolderName = "Data";
    public const string UsersFileName = "users.json";
    public const string CapsulesFileName = "capsules.json";
    public const string AttachmentsFileName = "attachments.json";
    public const string AccessLogsFileName = "access_logs.json";
    public const string SettingsFileName = "settings.json";

    // Бізнес-правила
    public const int DefaultRemainingAttempts = 5;
    public const int PageSize = 10;
    public const int MinUsernameLength = 3;
    public const int MaxUsernameLength = 50;
    public const int MinPasswordLength = 6;

    // Повідомлення про помилки
    public const string ErrorFileRead = "Помилка читання файлу даних: {0}";
    public const string ErrorFileWrite = "Помилка збереження файлу даних: {0}";
    public const string ErrorUserNotFound = "Користувача з таким іменем не знайдено.";
    public const string ErrorInvalidPassword = "Невірний пароль.";
    public const string ErrorUserExists = "Користувач з таким іменем вже існує.";
    public const string ErrorCapsuleNotFound = "Капсулу не знайдено.";
    public const string ErrorNoAttemptsLeft = "Вичерпано ліміт спроб відкриття капсули.";
    public const string ErrorCapsuleLocked = "Капсула ще не може бути відкрита. Дата розблокування: {0:dd.MM.yyyy}.";
    public const string ErrorValidationUsername = "Ім'я користувача має бути від {0} до {1} символів.";
    public const string ErrorValidationPassword = "Пароль має містити щонайменше {0} символів.";
    public const string ErrorValidationTitle = "Назва капсули не може бути порожньою.";
    public const string ErrorValidationUnlockDate = "Дата розблокування має бути у майбутньому.";
    public const string ErrorAccessDenied = "Доступ заборонено. Потрібні права адміністратора.";
    public const string ErrorConfirmPassword = "Паролі не збігаються.";
}
