namespace TemplateApp.HttpApi.Host.Configuration;

public sealed class CorsOptions
{
    public const string SectionName = "Cors";

    /// <summary>Origins allowed to call the API from the browser (e.g. the Angular host).</summary>
    public string[] AllowedOrigins { get; set; } = [];
}
