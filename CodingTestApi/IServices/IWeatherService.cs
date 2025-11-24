using CodingTestApi.ModelDTO;
using System.Threading.Tasks;

namespace CodingTestApi.IServices
{
    public interface IWeatherService
    {
        Task<WeatherDto> GetWeatherApiAsync(string city);
    }
}
