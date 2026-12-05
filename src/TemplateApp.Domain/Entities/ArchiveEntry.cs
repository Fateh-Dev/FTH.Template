namespace TemplateApp.Domain.Entities;

public sealed class ArchiveEntry
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public long Size { get; set; }
    public long Modified { get; set; }
    public long Added { get; set; }
    public bool Favorite { get; set; }
    public string Kind { get; set; } = "file";
    public byte[] Content { get; set; } = [];
    public int? OwnerId { get; set; }
}
