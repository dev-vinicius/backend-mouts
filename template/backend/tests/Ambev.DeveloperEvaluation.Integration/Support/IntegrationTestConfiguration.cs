namespace Ambev.DeveloperEvaluation.Integration.Support;

public static class IntegrationTestConfiguration
{
    public static string GetPostgresConnectionString()
    {
        return GetValue("POSTGRES_TEST_CONNECTION_STRING")
            ?? GetValue("POSTGRES_CONNECTION_STRING")
            ?? "Host=localhost;Port=5432;Database=developer_evaluation;Username=developer;Password=change-me";
    }

    public static string GetMongoConnectionString()
    {
        return GetValue("MONGO_TEST_CONNECTION_STRING")
            ?? GetValue("MONGO_CONNECTION_STRING")
            ?? "mongodb://developer:change-me@localhost:27017";
    }

    public static string GetRedisConnectionString()
    {
        return GetValue("REDIS_TEST_CONNECTION_STRING")
            ?? GetValue("REDIS_CONNECTION_STRING")
            ?? "localhost:6379,password=change-me,abortConnect=false";
    }

    private static string? GetValue(string key)
    {
        var environmentValue = Environment.GetEnvironmentVariable(key);
        if (!string.IsNullOrWhiteSpace(environmentValue))
        {
            return environmentValue;
        }

        var envFile = FindEnvFile();
        if (envFile is null)
        {
            return null;
        }

        foreach (var line in File.ReadLines(envFile))
        {
            if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith('#'))
            {
                continue;
            }

            var separatorIndex = line.IndexOf('=');
            if (separatorIndex <= 0)
            {
                continue;
            }

            var name = line[..separatorIndex].Trim();
            if (!name.Equals(key, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            return line[(separatorIndex + 1)..].Trim();
        }

        return null;
    }

    private static string? FindEnvFile()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, ".env");
            if (File.Exists(candidate))
            {
                return candidate;
            }

            directory = directory.Parent;
        }

        return null;
    }
}
