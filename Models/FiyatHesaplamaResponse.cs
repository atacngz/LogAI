using System;

namespace LogAI.Models
{
    public class FiyatHesaplamaResponse
    {
        public decimal MesafeKm { get; set; }
        public decimal TabanFiyat { get; set; }
        public decimal AiMarjiYuzde { get; set; }
        public decimal SatisFiyati { get; set; }
        public string Detay { get; set; } = string.Empty;
    }
}
