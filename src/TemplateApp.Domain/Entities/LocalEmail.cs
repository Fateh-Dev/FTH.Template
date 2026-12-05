namespace TemplateApp.Domain.Entities;

public sealed class LocalEmail
{
    public int Id { get; set; }
    public int SenderId { get; set; }
    public int RecipientId { get; set; }
    public string Subject { get; set; } = "";
    public string Body { get; set; } = "";
    public string? AttachmentName { get; set; }
    public string? AttachmentContentType { get; set; }
    public byte[]? AttachmentContent { get; set; }
    public DateTimeOffset SentAt { get; set; }
    public bool IsRead { get; set; }
}
