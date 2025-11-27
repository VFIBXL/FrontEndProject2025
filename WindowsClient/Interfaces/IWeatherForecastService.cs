using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsClient.Models;

namespace WindowsClient.Interfaces
{
    public interface IWeatherForecastService
    {
        Task<List<WeatherForecast>> RetrieveAllAsync();
    }
}
