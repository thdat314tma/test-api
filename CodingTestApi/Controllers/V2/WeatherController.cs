using CodingTestApi.IServices;
using CodingTestApi.ModelDTO;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CodingTestApi.Controllers.V2
{
    [ApiController]
    [Route("api/v2/[controller]")]
    public class WeatherV2Controller : ControllerBase
    {
        private readonly IExternalWeatherService _externalWeatherService;

        public WeatherV2Controller(IExternalWeatherService externalWeatherService)
        {
            _externalWeatherService = externalWeatherService;
        }

        [HttpGet]
        public async Task<ActionResult<WeatherResponse>> GetWeather([FromQuery] string city)
        {
            if (string.IsNullOrWhiteSpace(city))
            {
                return BadRequest(new WeatherResponse
                {
                    Success = false,
                    Message = "City parameter is required"
                });
            }

            var weather = await _externalWeatherService.GetWeatherFromExternalApiAsync(city);
            if (weather == null)
            {
                return NotFound(new WeatherResponse
                {
                    Success = false,
                    Message = $"Could not retrieve weather data for {city} from external API"
                });
            }

            return Ok(new WeatherResponse
            {
                Success = true,
                Message = "Weather data retrieved successfully from external API",
                Data = weather
            });
        }
    }

}
