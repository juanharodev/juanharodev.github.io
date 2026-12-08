namespace WeatherApi.Models.Weather
{   
    public class WeatherReport
    {
        public string Location {get; set;} = null!;
        public DateOnly Date {get; set;}
        public decimal Temperature {get; set;}
    }
}