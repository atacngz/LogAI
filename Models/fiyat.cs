using System.ComponentModel.DataAnnotations;

namespace LogAI.Models
{
    public class Fiyat
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Çıkış şehri zorunludur.")]
        [StringLength(100)]
        public string CikisSehri { get; set; }

        [Required(ErrorMessage = "Varış şehri zorunludur.")]
        [StringLength(100)]
        public string VarisSehri { get; set; }

        [Required(ErrorMessage = "Yük tipi zorunludur. (Örn: Palet, Koli, Ton)")]
        [StringLength(50)]
        public string YukTipi { get; set; }

        [Required]
        public decimal MinMiktar { get; set; }

        [Required]
        public decimal MaxMiktar { get; set; }

        [Required]
        public decimal Tutar { get; set; }

        [Required]
        [StringLength(10)]
        public string ParaBirimi { get; set; } = "TRY"; 
    }
}