using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;

namespace WeatherApi.Controllers
{
    public class WeatherReport
    {
        public string Location {get; set;} = null!;
        public DateOnly Date {get; set;}
        public int Temperature {get; set;}
    }

    [ApiController]
    [Route("[controller]")]
    public class WeatherController : ControllerBase
    {
        private readonly Random _rand;
        private readonly ConnectionMultiplexer _redis;
        private readonly IDatabase db;
        public WeatherController()
        {
            _rand = new();
            _redis = ConnectionMultiplexer.Connect("localhost:6379");
            db = _redis.GetDatabase();
        }

        [HttpGet("{city}")]
        public ActionResult Get(string city)
        {
            city = city.ToLower();
            WeatherReport report;
            string jsonReport;

            if (db.KeyExists(city))
            {
                jsonReport = db.StringGet(city)!;
                report = JsonSerializer.Deserialize<WeatherReport>(jsonReport)!;
                return Ok(report);
            }  

            report = new WeatherReport
            {
                Location = city,
                Date = DateOnly.FromDateTime(DateTime.Now),
                Temperature = _rand.Next(-22,50)
            };
            jsonReport = JsonSerializer.Serialize(report);
            db.StringSet(city,jsonReport);       
            return Ok(report);
        }
    }
}