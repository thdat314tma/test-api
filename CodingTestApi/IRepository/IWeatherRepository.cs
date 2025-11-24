using CodingTestApi.Models;
using System.Threading.Tasks;

namespace CodingTestApi.IRepository
{
    public interface IWeatherRepository
    {
        Task<weather> GetByCityAsync(string city);
    }
}