namespace TemplateApp.HttpApi.Host.Configuration;

public sealed class RedisOptions
{
    public const string SectionName = "SignalR";

    /// <summary>Toggle the SignalR Redis backplane. Defaults to true.</summary>
    public bool UseRedisBackplane { get; set; } = true;
}
