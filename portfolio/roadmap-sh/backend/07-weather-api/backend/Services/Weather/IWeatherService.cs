
using WeatherApi.Models.Weather;

namespace WeatherApi.Services.Weather
{
    public interface IWeatherService
    {
        public Task<WeatherReport> LocationsWeatherReport(string location);
    }
}