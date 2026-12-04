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
        public ActionResult Get()
        {
            return Ok(new
            {
                location = "Location",
                date = DateOnly.FromDateTime(DateTime.Now),
                temperature = rand.Next(-22,50)
            });
        }
    }
}