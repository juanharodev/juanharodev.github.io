using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;
using WeatherApi.Models.Weather;
using WeatherApi.Services.Weather;

namespace WeatherApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherController : ControllerBase
    {
        private readonly ConnectionMultiplexer _redis;
        private readonly IDatabase db;
        private readonly IWeatherService weatherService;
        public WeatherController()
        {
            weatherService = new VisualCrossingWeather();
            try
            {
                _redis = ConnectionMultiplexer.Connect(DotNetEnv.Env.GetString("REDIS_PORT"));
                db = _redis.GetDatabase();
            }
            catch
            {
                Console.WriteLine("Unable to connect to redis");
            }
        }

        [HttpGet("{city}")]
        public async Task<ActionResult> Get(string city)
        {
            city = city.ToLower();
            WeatherReport report;
            string jsonReport;
            string locationKey = $"{city}-{DateOnly.FromDateTime(DateTime.Now)}";
            try
            {
                if (db.KeyExists(locationKey))
                {
                    jsonReport = db.StringGet(city)!;
                    report = JsonSerializer.Deserialize<WeatherReport>(jsonReport)!;
                    return Ok(report);
                }
            }
            catch(Exception e)
            {
                Console.WriteLine("Unable to access redis");
            }
             

            try
            {          
                report = await weatherService.LocationsWeatherReport(city);
                jsonReport = JsonSerializer.Serialize(report);
                db?.StringSet(locationKey,jsonReport);       
                return Ok(report);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return StatusCode(500, new
                {
                    reason = e.Message
                });
            }
        }
    }
}