using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsClient.Interfaces;
using WindowsClient.Models;

namespace WindowsClient.Services
{
    public class WeatherForecastService: IWeatherForecastService
    {
        protected  readonly IWeatherForecastRepo _weatherForecastRepo;
        public WeatherForecastService(IWeatherForecastRepo weatherForecastRepo) 
        { 
            _weatherForecastRepo = weatherForecastRepo;
        }

        public async Task<List<WeatherForecast>> RetrieveAllAsync()
        {
            return await _weatherForecastRepo.GetAllAsync();
        }
    }
}
