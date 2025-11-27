using Microsoft.Extensions.DependencyInjection;
using WindowsClient.Interfaces;
using WindowsClient.Repositories;
using WindowsClient.Services;

namespace WindowsClient
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Build DI container
            var services = new ServiceCollection();

            services.AddHttpClient<IWeatherForecastRepo, WeatherForecastRepo>(client =>
            {
                client.BaseAddress = new Uri("https://localhost:7135");
            });


            //services.AddSingleton<IWeatherForecastRepo, WeatherForecastRepo>();
            services.AddSingleton<IWeatherForecastService, WeatherForecastService>();
            services.AddScoped<Form1>();


            using var serviceProvider = services.BuildServiceProvider();

            var mainForm = serviceProvider.GetRequiredService<Form1>();
            Application.Run(mainForm);

        }
    }
}