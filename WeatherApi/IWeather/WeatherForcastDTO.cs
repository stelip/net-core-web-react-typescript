namespace IWeatherApi
{
    public class WeatherForcastDTO
    {
        public DateOnly Date { get; set; }

        public double MinTemperatureC { get; set; }

        public double MinTemperatureF => 32 + (int)(MinTemperatureC / 0.5556);

        public double MaxTemperatureC { get; set; }

        public double MaxTemperatureF => 32 + (int)(MaxTemperatureC / 0.5556);

    }
}
