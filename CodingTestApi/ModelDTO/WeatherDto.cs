namespace CodingTestApi.ModelDTO
{
    public class WeatherDto
    {
        public string City { get; set; } = string.Empty;
        public decimal Temperature { get; set; }
        public decimal Humidity { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime LastUpdated { get; set; }
    }

    public class WeatherResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public WeatherDto? Data { get; set; }
    }
}
