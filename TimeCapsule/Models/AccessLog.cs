namespace TimeCapsule.Models;

public class AccessLog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CapsuleId { get; set; }
    public DateTime AttemptDate { get; set; } = DateTime.UtcNow;
    public bool IsSuccessful { get; set; }
}
