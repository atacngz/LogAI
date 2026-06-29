using LogAI.Models;
using Microsoft.EntityFrameworkCore;

namespace LogAI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        
        public DbSet<Fiyat> Fiyatlar { get; set; }
        public DbSet<TeklifTalep> TeklifTalepleri { get; set; }
        public DbSet<LogAI.Models.Kullanici> Kullanicilar { get; set; }
        public DbSet<SohbetMesaji> SohbetMesajlari { get; set; }
        public DbSet<AiSohbetOturumu> AiSohbetOturumlari { get; set; }
        public DbSet<AiSohbetMesaji> AiSohbetMesajlari { get; set; }
    }
}