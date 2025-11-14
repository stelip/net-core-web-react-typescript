using IWeatherApi;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using WeatherOpenMeteoApi.Models;

namespace WeatherOpenMeteoApi
{
    public class WeatherForcast : IWeatherForcast
    {
        private readonly ILogger<WeatherForcast> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        public WeatherForcast(ILogger<WeatherForcast> logger, IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            this._httpClientFactory = httpClientFactory;
        }

        public List<WeatherForcastDTO> Transform(OpenMeteoDTO input)
        {
            var output = new List<WeatherForcastDTO>();

            if (input == null)
            {
                _logger.LogError("Null input");
            }
            else
            {
                int i = 0;
                foreach (var item in input.daily.time)
                {
                    double maxTemp = input.daily.apparent_temperature_max[i];
                    double minTemp = input.daily.apparent_temperature_min[i];

                    var record = new WeatherForcastDTO()
                    {
                        Date = DateOnly.Parse(item),
                        MaxTemperatureC = maxTemp,
                        MinTemperatureC = minTemp,
                    };
                    output.Add(record);
                }
            }
            return (output);
        }

        public async Task<IEnumerable<WeatherForcastDTO>> Get(int days)
        {
            var result = new List<WeatherForcastDTO>();

            HttpClient client = _httpClientFactory.CreateClient();

            string endpoint = $"https://api.open-meteo.com/v1/forecast?latitude=52.52&longitude=13.41&daily=apparent_temperature_max,apparent_temperature_min&timezone=GMT&forecast_days={days}";

            try
            {
                using (var response = await client.GetAsync(endpoint))
                {
                    if (response != null && response.IsSuccessStatusCode)
                    {
                        var contents = await response.Content.ReadAsStringAsync();

                        if (string.IsNullOrWhiteSpace(contents))
                        {
                            _logger.LogError("Empty Null response");
                        }
                        else
                        {
                            var data = JsonConvert.DeserializeObject<OpenMeteoDTO>(contents);

                            result = Transform(data);
                        }
                    }
                }

            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Problem requesting forecast");
            }

            return (result);
        }
    }
}
