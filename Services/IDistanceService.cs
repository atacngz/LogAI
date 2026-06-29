using System.Threading.Tasks;

namespace LogAI.Services
{
    public interface IDistanceService
    {
        Task<decimal> GetDistanceAsync(string origin, string destination);
    }
}
