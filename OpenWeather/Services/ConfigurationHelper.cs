using Microsoft.Extensions.Configuration;

namespace OpenWeather.Services
{
    // Helper for config stuff
    public static class ConfigurationHelper
    {
        // Get the API key from config
        public static string GetOpenWeatherApiKey(IConfiguration configuration)
        {
            return configuration["OpenWeatherApiKey"];
        }

        // Check if API key is set up
        public static bool IsApiKeyConfigured(IConfiguration configuration)
        {
            var apiKey = GetOpenWeatherApiKey(configuration);
            return !string.IsNullOrWhiteSpace(apiKey);
        }

        // Build the weather API URL for JSON
        public static string BuildWeatherApiUrl(string cityName, string apiKey)
        {
            return $"https://api.openweathermap.org/data/2.5/weather?q={cityName}&appid={apiKey}";
        }

        // Build the weather API URL for XML
        public static string BuildWeatherApiXmlUrl(string cityName, string apiKey)
        {
            return $"https://api.openweathermap.org/data/2.5/weather?q={cityName}&mode=xml&appid={apiKey}";
        }
    }
}
