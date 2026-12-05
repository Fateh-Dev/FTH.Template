namespace TemplateApp.Domain.Entities;

public sealed class DirectMessage
{
    public int Id { get; set; }
    public int SenderId { get; set; }
    public int RecipientId { get; set; }
    public string? Text { get; set; }
    public string? AttachmentName { get; set; }
    public string? AttachmentContentType { get; set; }
    public byte[]? AttachmentContent { get; set; }
    public DateTimeOffset SentAt { get; set; }
}
