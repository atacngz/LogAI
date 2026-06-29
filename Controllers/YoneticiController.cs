using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using LogAI.Data;
using LogAI.Models;
using System.Linq;
using System.Threading.Tasks;

namespace LogAI.Controllers
{
    [Authorize(Roles = "Yonetici")]
    public class YoneticiController : Controller
    {
        private readonly AppDbContext _context;

        public YoneticiController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string arama, string rolFiltre)
        {
            var query = _context.Kullanicilar.AsQueryable();

            if (!string.IsNullOrEmpty(arama))
            {
                query = query.Where(k => k.AdSoyad.Contains(arama) || k.Email.Contains(arama));
            }

            if (!string.IsNullOrEmpty(rolFiltre))
            {
                query = query.Where(k => k.Rol == rolFiltre);
            }

            var kullanicilar = await query.ToListAsync();
            
            ViewBag.Arama = arama;
            ViewBag.RolFiltre = rolFiltre;

            return View(kullanicilar);
        }

        [HttpPost]
        public async Task<IActionResult> RolGuncelle(int id, string yeniRol)
        {
            var kullanici = await _context.Kullanicilar.FindAsync(id);
            if (kullanici != null)
            {
                kullanici.Rol = yeniRol;
                await _context.SaveChangesAsync();
                TempData["Mesaj"] = $"{kullanici.AdSoyad} adlı kullanıcının rolü {yeniRol} olarak güncellendi.";
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> AdminPerformans()
        {
            var talepler = await _context.TeklifTalepleri.ToListAsync();
            
            var adminler = await _context.Kullanicilar.Where(k => k.Rol == "Admin" || k.Rol == "Yonetici").ToListAsync();
            
            var performansListesi = adminler.Select(a => new
            {
                AdSoyad = a.AdSoyad,
                Email = a.Email,
                Rol = a.Rol,
                IslemeAlinanSayisi = talepler.Count(t => t.IslemeAlanAdminId == a.Id),
                SonuclananSayisi = talepler.Count(t => t.SonuclayanAdminId == a.Id)
            }).ToList();

            ViewBag.PerformansListesi = performansListesi;

            return View();
        }

        public async Task<IActionResult> AylikCiro()
        {
            var aylar = new[] { "Ocak", "Şubat", "Mart", "Nisan", "Mayıs", "Haziran", "Temmuz", "Ağustos", "Eylül", "Ekim", "Kasım", "Aralık" };
            
            var talepler = await _context.TeklifTalepleri
                .Where(t => t.TalepDurumu != "[AdminSilindi]" && string.IsNullOrEmpty(t.FirmaEmail))
                .ToListAsync();
                
            var groupedTalepler = talepler
                .GroupBy(t => t.OlusturulmaTarihi.Month)
                .Select(g => new { Ay = g.Key, Count = g.Count() })
                .ToList();

            var chartLabels = new List<string>();
            var chartData = new List<int>();

            for (int i = 1; i <= 12; i++)
            {
                chartLabels.Add(aylar[i - 1]);
                var count = groupedTalepler.FirstOrDefault(g => g.Ay == i)?.Count ?? 0;
                // Assuming 15000 is the revenue per item as before
                chartData.Add(count * 15000); 
            }

            ViewBag.ChartLabels = System.Text.Json.JsonSerializer.Serialize(chartLabels);
            ViewBag.ChartData = System.Text.Json.JsonSerializer.Serialize(chartData);
            
            var tamamlananTeslimatlar = talepler.Count(x => x.TalepDurumu == "Sonuçlandı" || x.TalepDurumu == "Tamamlandı" || x.TalepDurumu == "Onaylandı");
            ViewBag.TahminiCiro = tamamlananTeslimatlar * 15000;

            return View();
        }
    }
}
