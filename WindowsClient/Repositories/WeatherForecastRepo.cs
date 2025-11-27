using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using WindowsClient.Interfaces;
using WindowsClient.Models;

namespace WindowsClient.Repositories
{
    public class WeatherForecastRepo:IWeatherForecastRepo
    {
        private readonly HttpClient _httpClient;
        public WeatherForecastRepo(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<WeatherForecast>>GetAllAsync(CancellationToken cancellationToken = default)
        {
            List<WeatherForecast> weatherForecasts = new List<WeatherForecast>();
          

            HttpResponseMessage response = await _httpClient.GetAsync("https://localhost:7135/WeatherForecast");

            if (response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync();

                weatherForecasts = JsonConvert.DeserializeObject<List<WeatherForecast>>(content);

                Console.WriteLine("Response from WeatherForecast API:");
                Console.WriteLine(content);
                Console.WriteLine(weatherForecasts.Count.ToString());
            }
            else
            {
                Console.WriteLine($"Error: {response.StatusCode}");
            }
            return weatherForecasts;
        }
    }
}
