using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsClient.Models;

namespace WindowsClient.Interfaces
{
    public interface IWeatherForecastRepo
    {
        Task<List<WeatherForecast>> GetAllAsync(CancellationToken cancellationToken = default);

    }
}
