using System;
using System.ComponentModel.DataAnnotations;

namespace LogAI.Models
{
    public class TeklifTalep
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string CikisSehri { get; set; }

        [Required]
        [StringLength(100)]
        public string VarisSehri { get; set; }

        [Required(ErrorMessage = "Ürün Türü zorunludur.")]
        [StringLength(100)]
        public string UrunTuru { get; set; }

        [Required(ErrorMessage = "Gönderi Türü zorunludur.")]
        [StringLength(50)]
        public string GonderiTuru { get; set; }

        public decimal? Miktar { get; set; }

        [StringLength(20)]
        public string? AgirlikBirimi { get; set; }

        [StringLength(50)]
        public string? Hacim { get; set; }

        [Required(ErrorMessage = "Ad Soyad zorunludur.")]
        [StringLength(150)]
        public string AdSoyad { get; set; }

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [Phone]
        [StringLength(20)]
        public string Telefon { get; set; }

        [Required(ErrorMessage = "Email adresi zorunludur.")]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; }

        [StringLength(50)]
        public string TalepDurumu { get; set; } = "Bekliyor";

        public string? AdminCevabi { get; set; }

        public bool FirmaSildiMi { get; set; } = false;
        public bool MusteriMesajSildiMi { get; set; } = false;

        [StringLength(150)]
        public string? FirmaEmail { get; set; }

        [StringLength(150)]
        public string? OnerilenFirmaEmail { get; set; }

        [Display(Name = "Sistem Fiyatı (TL)")]
        public decimal? SistemFiyati { get; set; }

        [Display(Name = "Tarih")]
        public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;

        public int? IslemeAlanAdminId { get; set; }
        public string? IslemeAlanAdminAdSoyad { get; set; }

        public int? SonuclayanAdminId { get; set; }
        public string? SonuclayanAdminAdSoyad { get; set; }
    }
}
