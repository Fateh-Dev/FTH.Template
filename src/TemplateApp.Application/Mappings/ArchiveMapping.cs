using TemplateApp.Application.Contracts.Dtos;
using TemplateApp.Domain.Entities;

namespace TemplateApp.Application.Mappings;

public static class ArchiveMapping
{
    public static ArchiveDto ToArchive(ArchiveEntry entry) => new(
        entry.Id, entry.Name, entry.Type, entry.Size, entry.Modified, entry.Added,
        entry.Favorite, entry.Kind, Convert.ToBase64String(entry.Content), entry.OwnerId);
}
