using IWeatherApi;

namespace WeatherEmulatorApi
{
    public class WeatherForcastEmulator : IWeatherForcast
    {
        public async Task<IEnumerable<WeatherForcastDTO>> Get(int days)
        {
            var items = new List<WeatherForcastDTO>();

            items =  Enumerable.Range(1, days).Select(index => new WeatherForcastDTO
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                MinTemperatureC = Random.Shared.Next(-20, 55),
                MaxTemperatureC = Random.Shared.Next(-20, 55),
            })
            .ToList();

            return(items);
        }
    }
}
