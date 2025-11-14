using IWeatherApi;
using Microsoft.AspNetCore.Mvc;

namespace net_core_web_react_typescript.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly ILogger<WeatherForecastController> _logger;
        private readonly IWeatherForcast _weatherForcast;

        public WeatherForecastController(ILogger<WeatherForecastController> logger, IWeatherForcast weatherForcast)
        {
            _logger = logger;
            _weatherForcast = weatherForcast;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public async Task<IEnumerable<WeatherForcastDTO>> Get(int days)
        {

            _logger.LogInformation($"GetWeatherForecast:{days}");

            if(days == 0)
            {
                days = 7;
            }
            var forcast =  await _weatherForcast.Get(days);

            return (forcast);

        }
    }
}
