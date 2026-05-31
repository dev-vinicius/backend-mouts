namespace Ambev.DeveloperEvaluation.ORM.Cache;

public class CacheOptions
{
    public const string SectionName = "Cache";

    public bool Enabled { get; set; } = true;
    public string ConnectionString { get; set; } = string.Empty;
    public int SalesExpirationMinutes { get; set; } = 5;
}
