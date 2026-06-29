using LogAI.Models;
using System.Threading.Tasks;

namespace LogAI.Services
{
    public interface IPricingService
    {
        Task<FiyatHesaplamaResponse> CalculatePriceAsync(FiyatHesaplamaRequest request);
    }
}
