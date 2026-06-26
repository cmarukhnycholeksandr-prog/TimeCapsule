namespace TimeCapsule.Models;

public class Capsule
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime UnlockDate { get; set; }       // зберігається UTC
    public bool IsCurrentlyOpened { get; set; }
    public int RemainingAttempts { get; set; } = AppConstants.DefaultRemainingAttempts;

    /// <summary>Дата розблокування у локальному часовому поясі (лише для відображення).</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public DateTime UnlockDateLocal => UnlockDate.ToLocalTime();
}
