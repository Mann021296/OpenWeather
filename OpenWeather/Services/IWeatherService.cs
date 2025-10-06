using System.Threading.Tasks;
using OpenWeather.Models;

namespace OpenWeather.Services
{
    // Weather service interface
    public interface IWeatherService
    {
        Task<WeatherData> GetWeatherDataAsync(string query);
        Task<WeatherDataXml> GetWeatherDataXmlAsync(string query);
    }
}
