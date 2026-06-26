namespace TimeCapsule.Models;

public class MediaAttachment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CapsuleId { get; set; }
    public string ContentType { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string TextMessage { get; set; } = string.Empty;
}
