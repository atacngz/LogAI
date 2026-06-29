using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LogAI.Data;
using LogAI.Models;
using System.Security.Claims;
using System.Linq;

namespace LogAI.Controllers
{
    [Authorize(Roles = "Firma")]
    public class FirmaController : Controller
    {
        private readonly AppDbContext _context;

        public FirmaController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            string email = User.FindFirstValue(ClaimTypes.Email) ?? "";
            
            var talepler = _context.TeklifTalepleri
                .Where(t => t.FirmaEmail == email && !t.FirmaSildiMi)
                .OrderByDescending(t => t.OlusturulmaTarihi)
                .ToList();

            return View(talepler);
        }

        [HttpPost]
        public async Task<IActionResult> Sil(int id)
        {
            var talep = await _context.TeklifTalepleri.FindAsync(id);
            if (talep != null && talep.FirmaEmail == User.FindFirstValue(ClaimTypes.Email))
            {
                talep.FirmaSildiMi = true;
                await _context.SaveChangesAsync();
                TempData["Mesaj"] = "Talep başarıyla silindi.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Sohbet(int id)
        {
            string email = User.FindFirstValue(ClaimTypes.Email) ?? "";
            
            var talep = _context.TeklifTalepleri.FirstOrDefault(t => t.Id == id && t.FirmaEmail == email);
            if (talep == null) return NotFound();

            var mesajlar = _context.SohbetMesajlari
                .Where(m => m.TeklifTalepId == id)
                .OrderBy(m => m.Tarih)
                .ToList();

            
            foreach (var mesaj in mesajlar.Where(m => m.AliciEmail == email && !m.OkunduMu))
            {
                mesaj.OkunduMu = true;
            }
            _context.SaveChanges();

            ViewBag.Talep = talep;
            return View(mesajlar);
        }

        [HttpPost]
        public IActionResult MesajGonder(int talepId, string mesaj)
        {
            if (string.IsNullOrWhiteSpace(mesaj)) return RedirectToAction("Sohbet", new { id = talepId });

            string firmaEmail = User.FindFirstValue(ClaimTypes.Email) ?? "";
            var talep = _context.TeklifTalepleri.FirstOrDefault(t => t.Id == talepId && t.FirmaEmail == firmaEmail);
            
            if (talep != null)
            {
                var yeniMesaj = new SohbetMesaji
                {
                    TeklifTalepId = talepId,
                    GonderenEmail = firmaEmail,
                    AliciEmail = talep.Email, 
                    Mesaj = mesaj
                };
                
                
                if (talep.TalepDurumu == "Bekliyor") {
                    talep.TalepDurumu = "Yanıtlandı";
                }

                _context.SohbetMesajlari.Add(yeniMesaj);
                _context.SaveChanges();
            }

            return RedirectToAction("Sohbet", new { id = talepId });
        }
    }
}
