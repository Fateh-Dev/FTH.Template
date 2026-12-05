namespace TemplateApp.EntityFrameworkCore;

public static class DatabasePath
{
    public static string Resolve(string contentRoot)
    {
        for (var directory = new DirectoryInfo(contentRoot); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "TemplateApp.slnx")))
            {
                var legacyData = Path.Combine(directory.FullName, "server", "GrhAdmin.Api", "App_Data");
                if (File.Exists(Path.Combine(legacyData, "grh-admin.db"))) return legacyData;
                return Path.Combine(directory.FullName, "src", "TemplateApp.HttpApi.Host", "App_Data");
            }
        }

        return Path.Combine(contentRoot, "App_Data");
    }
}
