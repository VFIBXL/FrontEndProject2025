using Newtonsoft.Json;
using WindowsClient.Interfaces;
using WindowsClient.Models;

namespace WindowsClient
{
    public partial class Form1 : Form
    {
        protected readonly IWeatherForecastService _weatherForecastService;
        public Form1(IWeatherForecastService weatherForecastService)
        {
            InitializeComponent();
            _weatherForecastService = weatherForecastService;
        }

        private async void btLoad_Click(object sender, EventArgs e)
        {

            dataFromApi.DataSource = await _weatherForecastService.RetrieveAllAsync();

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
