using System;
using System.ComponentModel.DataAnnotations;

namespace LogAI.Models
{
    public class SohbetMesaji
    {
        [Key]
        public int Id { get; set; }

        public int TeklifTalepId { get; set; }

        [Required]
        public string GonderenEmail { get; set; }

        [Required]
        public string AliciEmail { get; set; }

        [Required]
        public string Mesaj { get; set; }

        public DateTime Tarih { get; set; } = DateTime.Now;

        public bool OkunduMu { get; set; } = false;
    }
}
