using Newtonsoft.Json;
namespace CarpoolClub.Application.Localizations;
public class JsonStringLocalizer : IStringLocalizer
{
    private readonly IDistributedCache _cache;

    public JsonStringLocalizer(IDistributedCache cache)
    {
        _cache = cache;
    }

    public LocalizedString this[string name]
    {
        get
        {
            var value = GetString(name);
            return new LocalizedString(name, value ?? name, value == null);
        }
    }

    public LocalizedString this[string name, params object[] arguments]
    {
        get
        {
            var actualValue = this[name];
            var localizedArguments = GetLocalizedArguments(arguments);

            if (!actualValue.ResourceNotFound)
            {
                var localizedString = new LocalizedString(name, string.Format(actualValue.Value, localizedArguments.ToArray()), false);
                return localizedString;
            }
            else
                return actualValue;
        }
    }

    public IEnumerable<LocalizedString> GetLocalizedArguments(object[] arguments)
    {
        foreach (var argument in arguments)
        {
            var actualValue = this[argument as string];

            if (!actualValue.ResourceNotFound)
            {
                var localizedString = new LocalizedString(argument as string, actualValue.Value, false);
                yield return localizedString;
            }
            else
                yield return actualValue;
        }
    }

    public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures)
    {
        var filePath = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + @"\", $"Localizations/en.json");

        using var str = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        using var sReader = new StreamReader(str);
        using var reader = new JsonTextReader(sReader);
        while (reader.Read())
        {
            if (reader.TokenType != JsonToken.PropertyName)
                continue;
            string key = reader.Value as string;
            var value = JsonConvert.DeserializeObject<string>(reader.ToString());
            yield return new LocalizedString(key, value, false);
        }
    }
    private string GetString(string key)
    {
        var filePath = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + @"\", $"Localizations/en.json");
        if (File.Exists(filePath))
        {
            var cacheKey = $"locale_{Thread.CurrentThread.CurrentCulture.Name}_{key}";
            var cacheValue = _cache.GetString(cacheKey);
            if (!string.IsNullOrEmpty(cacheValue))
            {
                return cacheValue;
            }

            var result = GetValueFromJSON(key, Path.GetFullPath(filePath));

            if (!string.IsNullOrEmpty(result))
            {
                _cache.SetString(cacheKey, result);

            }
            return result;
        }
        return default;
    }
    private string GetValueFromJSON(string propertyName, string filePath)
    {
        if (propertyName == null)
        {
            return default;
        }
        if (filePath == null)
        {
            return default;
        }
        using var str = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        using var sReader = new StreamReader(str);
        using var reader = new JsonTextReader(sReader);
        while (reader.Read())
        {
            if (reader.TokenType == JsonToken.PropertyName && reader.Value as string == propertyName)
            {
                return reader.ReadAsString();
            }
        }
        return default;
    }
}
