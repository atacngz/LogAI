using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LogAI.Models
{
    public class AiSohbetOturumu
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string KullaniciEmail { get; set; }

        [Required]
        public string Baslik { get; set; }

        public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;

        public DateTime GuncellenmeTarihi { get; set; } = DateTime.Now;

        public ICollection<AiSohbetMesaji> Mesajlar { get; set; }
    }
}
