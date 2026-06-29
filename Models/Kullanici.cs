using System.ComponentModel.DataAnnotations;

namespace LogAI.Models
{
    public class Kullanici
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string AdSoyad { get; set; }

        [Required]
        public string Email { get; set; }

        public string Telefon { get; set; }

        [Required]
        public string Sifre { get; set; }

        public bool EmailOnayliMi { get; set; } = false;
        public string? DogrulamaKodu { get; set; }

        [Required]
        public string Rol { get; set; } = "Musteri";
    }
}