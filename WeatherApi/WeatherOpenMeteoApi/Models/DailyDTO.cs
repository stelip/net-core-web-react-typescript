namespace WeatherOpenMeteoApi.Models
{
    public class Daily
    {
        public List<string> time { get; set; }
        public List<double> apparent_temperature_max { get; set; }
        public List<double> apparent_temperature_min { get; set; }
    }
}
