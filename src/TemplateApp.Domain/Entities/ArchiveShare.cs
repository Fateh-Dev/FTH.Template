namespace TemplateApp.Domain.Entities;

public sealed class ArchiveShare
{
    public string ArchiveEntryId { get; set; } = "";
    public int UserId { get; set; }
    public DateTimeOffset SharedAt { get; set; }
}
