using CodingTestApi.ModelDTO;
using System.Threading.Tasks;

namespace CodingTestApi.IServices
{
    public interface IExternalWeatherService
    {
        Task<WeatherDto> GetWeatherFromExternalApiAsync(string city);
    }

}
