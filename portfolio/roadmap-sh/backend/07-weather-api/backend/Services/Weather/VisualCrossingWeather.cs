using System.Text.Json;
using DotNetEnv;
using WeatherApi.Models.Weather;

namespace WeatherApi.Services.Weather
{
    public class VisualCrossingWeather : IWeatherService
    {
        private static HttpClient client;

        public VisualCrossingWeather()
        {
            client = new()
            {
                BaseAddress = new Uri("https://weather.visualcrossing.com")
            };
            client.DefaultRequestHeaders.Accept.Clear();
        }

        public async Task<WeatherReport> LocationsWeatherReport(string location)
        {
            HttpResponseMessage response = await client.GetAsync($"VisualCrossingWebServices/rest/services/timeline/{location}/today?unitGroup=metric&key={DotNetEnv.Env.GetString("VISUAL_CROSSING_API_KEY")}&contentType=json");
            try
            {
                if (!response.IsSuccessStatusCode)
                {
                    string error = $"Visual Crossing API says {(int)response.StatusCode}, Reason: {response.ReasonPhrase}";
                    Console.WriteLine(error);
                    throw new Exception(error);
                }

                string json = await response.Content.ReadAsStringAsync();
                
                return FromJson(json);
            }
            catch(Exception e)
            { 
                throw new Exception($"Error while fetching Visual Crossing Weather API, Reason: {e.Message}");
            }
        }

        private static WeatherReport FromJson(string json)
        {
            JsonDocument doc = JsonDocument.Parse(json);
            JsonElement root = doc.RootElement;

            if(!root.TryGetProperty("resolvedAddress", out JsonElement locationElement))
            {
                throw new Exception("Could not access weather location");
            }

            string location = locationElement.GetString() ?? string.Empty;

            if (!root.TryGetProperty("days", out JsonElement days))
            {
                throw new Exception("Could not access weather data");
            }  

            if(days.ValueKind != JsonValueKind.Array)
            {
                throw new Exception("Could not access weather data, unexpected format");
            }

            if(days.GetArrayLength() <= 0)
            {
                throw new Exception("Could not access weather data, empty data"); 
            }

            if(!days[0].TryGetProperty("datetime", out JsonElement dateElement))
            {
                throw new Exception("Could not access weather data, empty date"); 
            } 
            string date = dateElement.GetString() ?? string.Empty;

            if(!DateOnly.TryParseExact(date,"yyyy/MM/dd", out DateOnly dateOnly))
            {
                throw new Exception("Could not read date"); 
            }

            if(!days[0].TryGetProperty("temp", out JsonElement temperatureElement))
            {
                throw new Exception("Could not access weather data, empty temperature"); 
            }    
            decimal temperature = temperatureElement.GetDecimal();

            return new WeatherReport
            {
                Location = location,
                Date = dateOnly,
                Temperature = temperature
            };
        }
    }
}