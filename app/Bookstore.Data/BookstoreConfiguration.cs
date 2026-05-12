using Microsoft.Extensions.Configuration;

namespace BobsBookstoreClassic.Data
{
    /// <summary>
    /// Static configuration accessor populated from IConfiguration at startup.
    /// Preserves the existing static API used throughout the application.
    /// </summary>
    public sealed class BookstoreConfiguration
    {
        private static IConfiguration? _configuration;

        public static void Initialize(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public static string GetSetting(string key)
        {
            if (_configuration == null) throw new InvalidOperationException("BookstoreConfiguration has not been initialized.");
            // Support both flat keys (e.g. "Services/Authentication") and hierarchical (colon-separated)
            var value = _configuration[key] ?? _configuration[key.Replace("/", ":")] ?? string.Empty;
            return value;
        }

        public static T GetSetting<T>(string key)
        {
            var value = GetSetting(key);
            return (T)Convert.ChangeType(value, typeof(T));
        }

        public static string GetConnectionString(string key)
        {
            if (_configuration == null) throw new InvalidOperationException("BookstoreConfiguration has not been initialized.");
            return _configuration.GetConnectionString(key) ?? string.Empty;
        }

        public static void AddSetting(string key, string value)
        {
            // No-op: runtime overrides are handled via environment variables / IConfiguration providers.
            // This method is kept for API compatibility; callers should use IConfiguration directly.
        }
    }
}
