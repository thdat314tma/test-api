namespace CodingTestApi.Config
{
    public static class ConfigEnvironment
    {
        private static IConfiguration? _config;
        private static IConfiguration GetConfiguration()
        {
            if (_config == null)
            {
                var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";
                var builder = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                    .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true)
                    .AddEnvironmentVariables();

                _config = builder.Build();
            }

            return _config;
        }

        public static string CONNECTION_STRING
        {
            get => GetConfiguration().GetConnectionString("DefaultConnection") ?? string.Empty;
        }

        public static string OPENWEATHERMAP_API_KEY
        {
            get => GetConfiguration()["OpenWeatherMap:ApiKey"] ?? string.Empty;
        }

        public static string OPENWEATHERMAP_BASE_URL
        {
            get => GetConfiguration()["OpenWeatherMap:BaseUrl"] ?? string.Empty;
        }
    }
}
