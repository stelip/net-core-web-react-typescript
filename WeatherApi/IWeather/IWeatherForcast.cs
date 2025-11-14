namespace IWeatherApi
{
    public interface IWeatherForcast
    {
        Task<IEnumerable<WeatherForcastDTO>> Get(int days);
    }
}
