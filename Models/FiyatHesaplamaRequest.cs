using System;

namespace LogAI.Models
{
    public class FiyatHesaplamaRequest
    {
        public string CikisSehri { get; set; } = string.Empty;
        public string VarisSehri { get; set; } = string.Empty;
        public int PaletSayisi { get; set; }
        public decimal AgirlikKg { get; set; }
    }
}
