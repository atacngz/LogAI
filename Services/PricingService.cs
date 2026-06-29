using LogAI.Models;
using System;
using System.Threading.Tasks;

namespace LogAI.Services
{
    public class PricingService : IPricingService
    {
        private readonly IDistanceService _distanceService;

        
        private const decimal CostPerKm = 35m; 
        private const decimal PalletMultiplier = 200m; 
        private const decimal KgMultiplier = 0.5m; 

        public PricingService(IDistanceService distanceService)
        {
            _distanceService = distanceService;
        }

        public async Task<FiyatHesaplamaResponse> CalculatePriceAsync(FiyatHesaplamaRequest request)
        {
            
            decimal mesafeKm = await _distanceService.GetDistanceAsync(request.CikisSehri, request.VarisSehri);

            
            
            decimal mesafeMaliyeti = mesafeKm * CostPerKm;
            decimal paletMaliyeti = request.PaletSayisi * PalletMultiplier;
            decimal agirlikMaliyeti = request.AgirlikKg * KgMultiplier;

            decimal tabanFiyat = mesafeMaliyeti + paletMaliyeti + agirlikMaliyeti;

            
            Random rnd = new Random();
            decimal aiMarjiYuzde = rnd.Next(5, 16); 

            
            decimal satisFiyati = tabanFiyat * (1 + (aiMarjiYuzde / 100m));
            
            
            satisFiyati = Math.Round(satisFiyati / 10m) * 10m;

            return new FiyatHesaplamaResponse
            {
                MesafeKm = mesafeKm,
                TabanFiyat = tabanFiyat,
                AiMarjiYuzde = aiMarjiYuzde,
                SatisFiyati = satisFiyati,
                Detay = $"Mesafe ({mesafeKm} KM): {mesafeMaliyeti:C} | Palet ({request.PaletSayisi}): {paletMaliyeti:C} | Ağırlık ({request.AgirlikKg} KG): {agirlikMaliyeti:C} | Sistem AI Marjı: %{aiMarjiYuzde}"
            };
        }
    }
}
