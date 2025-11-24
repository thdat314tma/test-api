using CodingTestApi.IServices;
using CodingTestApi.ModelDTO;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CodingTestApi.Controllers.V1
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class WeatherController : ControllerBase
    {
        private readonly IWeatherService _weatherService;

        public WeatherController(IWeatherService weatherService)
        {
            _weatherService = weatherService;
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

            var weather = await _weatherService.GetWeatherApiAsync(city);
            if (weather == null)
            {
                return NotFound(new WeatherResponse
                {
                    Success = false,
                    Message = $"Weather data for {city} not found"
                });
            }

            return Ok(new WeatherResponse
            {
                Success = true,
                Message = "Weather data retrieved successfully",
                Data = weather
            });
        }

    }

}
