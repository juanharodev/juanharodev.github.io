using Microsoft.AspNetCore.Mvc;

namespace WeatherApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherController : ControllerBase
    {
        readonly Random rand;
        public WeatherController()
        {
            rand = new();
        }

        [HttpGet("{city}")]
        public ActionResult Get(string city)
        {
            return Ok(new
            {
                location = city,
                date = DateOnly.FromDateTime(DateTime.Now),
                temperature = rand.Next(-22,50)
            });
        }
    }
}