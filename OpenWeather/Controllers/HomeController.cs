using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using OpenWeather.Models;
using OpenWeather.Services;

namespace OpenWeather.Controllers
{
    // Home controller
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IConfiguration _configuration;
        private readonly IWeatherService _weatherService;

        // Constructor
        public HomeController(ILogger<HomeController> logger, IConfiguration configuration, IWeatherService weatherService)
        {
            _logger = logger;
            _configuration = configuration;
            _weatherService = weatherService;
        }

        // Home page
        public IActionResult Index()
        {
            _logger.LogInformation("Home page requested");
            return View();
        }

        // Error page
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            var requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            _logger.LogError("Error page displayed for request: {RequestId}", requestId);
            return View(new ErrorViewModel { RequestId = requestId });
        }

        // Get weather data as JSON
        public async Task<IActionResult> WeatherData(string id)
        {
            try
            {
                _logger.LogInformation("Getting weather for: {City}", id);
                
                var apiKey = ConfigurationHelper.GetOpenWeatherApiKey(_configuration);
                var url = ConfigurationHelper.BuildWeatherApiUrl(id, apiKey);
                var weatherData = await _weatherService.GetWeatherDataAsync(url);
                
                return View(weatherData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting weather data");
                return View("Error", new ErrorViewModel 
                { 
                    RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier 
                });
            }
        }

        // Get weather data as XML
        public async Task<IActionResult> WeatherDataXml(string id)
        {
            try
            {
                _logger.LogInformation("Getting weather XML for: {City}", id);
                
                var apiKey = ConfigurationHelper.GetOpenWeatherApiKey(_configuration);
                var url = ConfigurationHelper.BuildWeatherApiXmlUrl(id, apiKey);
                var weatherDataXml = await _weatherService.GetWeatherDataXmlAsync(url);
                
                return View(weatherDataXml);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting weather XML");
                return View("Error", new ErrorViewModel 
                { 
                    RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier 
                });
            }
        }
    }
}
