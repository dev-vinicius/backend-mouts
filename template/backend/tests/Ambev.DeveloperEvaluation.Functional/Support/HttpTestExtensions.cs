using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Ambev.DeveloperEvaluation.Functional.Support;

public static class HttpTestExtensions
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public static async Task<JsonDocument> ReadJsonAsync(this HttpResponseMessage response)
    {
        var content = await response.Content.ReadAsStringAsync();
        return JsonDocument.Parse(content);
    }

    public static void UseBearerToken(this HttpClient client, string token)
    {
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    public static string GetString(this JsonElement element, string propertyName)
    {
        return element.GetPropertyIgnoreCase(propertyName).GetString()!;
    }

    public static Guid GetGuid(this JsonElement element, string propertyName)
    {
        return element.GetPropertyIgnoreCase(propertyName).GetGuid();
    }

    public static string FindString(this JsonElement element, string propertyName)
    {
        if (TryFindProperty(element, propertyName, out var property))
        {
            return property.GetString()!;
        }

        throw new KeyNotFoundException($"Property '{propertyName}' was not found in {element.GetRawText()}.");
    }

    public static Guid FindGuid(this JsonElement element, string propertyName)
    {
        if (TryFindProperty(element, propertyName, out var property))
        {
            return property.GetGuid();
        }

        throw new KeyNotFoundException($"Property '{propertyName}' was not found in {element.GetRawText()}.");
    }

    public static int FindInt32(this JsonElement element, string propertyName)
    {
        if (TryFindProperty(element, propertyName, out var property))
        {
            return property.GetInt32();
        }

        throw new KeyNotFoundException($"Property '{propertyName}' was not found in {element.GetRawText()}.");
    }

    public static JsonElement GetPropertyIgnoreCase(this JsonElement element, string propertyName)
    {
        if (element.TryGetProperty(propertyName, out var property))
        {
            return property;
        }

        foreach (var candidate in element.EnumerateObject())
        {
            if (candidate.Name.Equals(propertyName, StringComparison.OrdinalIgnoreCase))
            {
                return candidate.Value;
            }
        }

        throw new KeyNotFoundException($"Property '{propertyName}' was not found in {element.GetRawText()}.");
    }

    public static JsonContent Json<T>(T value)
    {
        return JsonContent.Create(value, options: JsonOptions);
    }

    private static bool TryFindProperty(JsonElement element, string propertyName, out JsonElement property)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            foreach (var candidate in element.EnumerateObject())
            {
                if (candidate.Name.Equals(propertyName, StringComparison.OrdinalIgnoreCase))
                {
                    property = candidate.Value;
                    return true;
                }

                if (TryFindProperty(candidate.Value, propertyName, out property))
                {
                    return true;
                }
            }
        }

        if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in element.EnumerateArray())
            {
                if (TryFindProperty(item, propertyName, out property))
                {
                    return true;
                }
            }
        }

        property = default;
        return false;
    }
}
