using CodingTestApi.IRepository;
using CodingTestApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace CodingTestApi.Repository
{
    public class WeatherRepository : IWeatherRepository
    {
        private readonly WeatherContext _context;

        public WeatherRepository(WeatherContext context)
        {
            _context = context;
        }

        public async Task<weather> GetByCityAsync(string city)
        {
            return await _context.weathers.FirstOrDefaultAsync(w => w.city.ToLower() == city.ToLower());
        }
    }
}
