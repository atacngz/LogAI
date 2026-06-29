using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LogAI.Models
{
    public class AiSohbetMesaji
    {
        [Key]
        public int Id { get; set; }

        public int AiSohbetOturumuId { get; set; }

        [Required]
        public string Rol { get; set; } // "user" veya "model"

        [Required]
        public string Mesaj { get; set; }

        public DateTime Tarih { get; set; } = DateTime.Now;

        [ForeignKey("AiSohbetOturumuId")]
        public AiSohbetOturumu Oturum { get; set; }
    }
}
