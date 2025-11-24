using CodingTestApi.Config;
using CodingTestApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CodingTestApi.Repository
{
    public class BaseRepository
    {
        public WeatherContext db;

        public BaseRepository()
        {
            var optionsBuilder = new DbContextOptionsBuilder<WeatherContext>();
            optionsBuilder.UseNpgsql(ConfigEnvironment.CONNECTION_STRING);
            db = new WeatherContext(optionsBuilder.Options);
        }

    }
}
