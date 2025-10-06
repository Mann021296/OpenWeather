using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using OpenWeather.Models;
using System.Xml.Serialization;
using System.IO;
using Microsoft.Extensions.Logging;

namespace OpenWeather.Services
{
    // Weather service for API calls
    public class WeatherService : IWeatherService, IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<WeatherService> _logger;
        private bool _disposed = false;

        // Constructor
        public WeatherService(HttpClient httpClient, ILogger<WeatherService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        // Get weather data as JSON
        public async Task<WeatherData> GetWeatherDataAsync(string query)
        {
            try
            {
                _logger.LogInformation("Getting weather data for: {Query}", query);
                
                var response = await _httpClient.GetAsync(query);
                var content = await response.Content.ReadAsStringAsync();
                
                return JsonConvert.DeserializeObject<WeatherData>(content);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting weather data");
                throw;
            }
        }

        // Get weather data as XML
        public async Task<WeatherDataXml> GetWeatherDataXmlAsync(string query)
        {
            try
            {
                _logger.LogInformation("Getting weather XML for: {Query}", query);
                
                var response = await _httpClient.GetAsync(query);
                var content = await response.Content.ReadAsStringAsync();
                
                var serializer = new XmlSerializer(typeof(WeatherDataXml));
                using (var reader = new StringReader(content))
                {
                    return (WeatherDataXml)serializer.Deserialize(reader);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting weather XML");
                throw;
            }
        }

        // Clean up resources
        public void Dispose()
        {
            if (!_disposed)
            {
                _httpClient?.Dispose();
                _disposed = true;
            }
        }
    }
}

