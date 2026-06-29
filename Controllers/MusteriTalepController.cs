using LogAI.Data;
using LogAI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace LogAI.Controllers
{
    [Authorize]
    public class MusteriTalepController : Controller
    {
        private readonly AppDbContext _context;

        public MusteriTalepController(AppDbContext context)
        {
            _context = context;
        }

        
        public async Task<IActionResult> GonderilenTalepler()
        {
            string email = User.FindFirstValue(ClaimTypes.Email) ?? "";
            
            
            var talepler = await _context.TeklifTalepleri
                .Where(t => t.Email == email && t.TalepDurumu != "[KullaniciSilindi]" && string.IsNullOrEmpty(t.FirmaEmail))
                .OrderByDescending(t => t.OlusturulmaTarihi)
                .ToListAsync();

            return View(talepler);
        }

        
        public IActionResult TalepGonder()
        {
            string email = User.FindFirstValue(ClaimTypes.Email) ?? "";
            var kullanici = _context.Kullanicilar.FirstOrDefault(x => x.Email == email);
            
            var model = new TeklifTalep();
            if(kullanici != null)
            {
                model.AdSoyad = kullanici.AdSoyad;
                model.Email = kullanici.Email;
                model.Telefon = kullanici.Telefon;
            }

            return View(model);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TalepGonder([Bind("CikisSehri,VarisSehri,UrunTuru,GonderiTuru,Hacim,Miktar,AgirlikBirimi,AdSoyad,Telefon,Email")] TeklifTalep teklifTalep)
        {
            if (!string.IsNullOrEmpty(teklifTalep.GonderiTuru) && !teklifTalep.GonderiTuru.ToLower().Contains("palet"))
            {
                if (teklifTalep.Miktar == null)
                {
                    ModelState.AddModelError("Miktar", "Dökme yük veya koli gönderimlerinde ağırlık miktarı zorunludur.");
                }
                if (string.IsNullOrEmpty(teklifTalep.AgirlikBirimi))
                {
                    ModelState.AddModelError("AgirlikBirimi", "Dökme yük veya koli gönderimlerinde ağırlık birimi zorunludur.");
                }
            }

            if (ModelState.IsValid)
            {
                teklifTalep.TalepDurumu = "Bekliyor";
                teklifTalep.OlusturulmaTarihi = DateTime.Now;
                teklifTalep.AdminCevabi = "";

                _context.Add(teklifTalep);
                await _context.SaveChangesAsync();
                
                TempData["Mesaj"] = "Başarılı! Talebiniz yapay zeka destekli sistemimize iletilmiştir.";
                return RedirectToAction(nameof(GonderilenTalepler));
            }
            
            return View(teklifTalep);
        }

        [HttpPost]
        public async Task<IActionResult> Sil(int id)
        {
            var talep = await _context.TeklifTalepleri.FindAsync(id);
            if (talep != null && talep.Email == User.FindFirstValue(ClaimTypes.Email))
            {
                if (talep.TalepDurumu == "[AdminSilindi]") 
                {
                    _context.TeklifTalepleri.Remove(talep);
                } 
                else 
                {
                    talep.TalepDurumu = "[KullaniciSilindi]";
                }
                await _context.SaveChangesAsync();
                TempData["Mesaj"] = "Talep başarıyla silindi.";
            }
            return RedirectToAction(nameof(GonderilenTalepler));
        }

        
        public IActionResult GelenMesajlar()
        {
            string email = User.FindFirstValue(ClaimTypes.Email) ?? "";

            
            var talepler = _context.TeklifTalepleri
                .Where(t => t.Email == email && !string.IsNullOrEmpty(t.FirmaEmail) && !t.MusteriMesajSildiMi)
                .OrderByDescending(t => t.OlusturulmaTarihi)
                .ToList();

            return View(talepler);
        }

        [HttpPost]
        public async Task<IActionResult> MesajSil(int id)
        {
            var talep = await _context.TeklifTalepleri.FindAsync(id);
            if (talep != null && talep.Email == User.FindFirstValue(ClaimTypes.Email))
            {
                talep.MusteriMesajSildiMi = true;
                await _context.SaveChangesAsync();
                TempData["Mesaj"] = "Görüşme listenizden kaldırıldı.";
            }
            return RedirectToAction(nameof(GelenMesajlar));
        }

        [HttpGet]
        public IActionResult Sohbet(int id)
        {
            string email = User.FindFirstValue(ClaimTypes.Email) ?? "";
            
            var talep = _context.TeklifTalepleri.FirstOrDefault(t => t.Id == id && t.Email == email);
            if (talep == null || string.IsNullOrEmpty(talep.FirmaEmail)) return NotFound();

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

            string musteriEmail = User.FindFirstValue(ClaimTypes.Email) ?? "";
            var talep = _context.TeklifTalepleri.FirstOrDefault(t => t.Id == talepId && t.Email == musteriEmail);
            
            if (talep != null && !string.IsNullOrEmpty(talep.FirmaEmail))
            {
                var yeniMesaj = new SohbetMesaji
                {
                    TeklifTalepId = talepId,
                    GonderenEmail = musteriEmail,
                    AliciEmail = talep.FirmaEmail, 
                    Mesaj = mesaj
                };
                
                _context.SohbetMesajlari.Add(yeniMesaj);
                _context.SaveChanges();
            }

            return RedirectToAction("Sohbet", new { id = talepId });
        }
        [HttpPost]
        public async Task<IActionResult> BaskaFirmaOner(int id)
        {
            var talep = await _context.TeklifTalepleri.FindAsync(id);
            if (talep != null && talep.Email == User.FindFirstValue(ClaimTypes.Email))
            {
                var allFirms = new List<string> { "a", "b", "c", "d", "e", "f" };
                var currentFirm = talep.FirmaEmail?.ToLower();
                var remainingFirms = allFirms.Where(f => f != currentFirm).ToList();
                
                var rnd = new Random();
                var newFirm = remainingFirms[rnd.Next(remainingFirms.Count)];
                
                talep.FirmaEmail = newFirm;
                talep.TalepDurumu = "Bekliyor";
                talep.FirmaSildiMi = false; 
                
                var systemMesaj = new SohbetMesaji {
                    TeklifTalepId = id,
                    GonderenEmail = "Sistem",
                    AliciEmail = newFirm,
                    Mesaj = "Bilgilendirme: Müşteri, anlaşma sağlanamadığı için sistemi kullanarak bu talebi size yönlendirdi. Geçmiş konuşmaları yukarıda görebilirsiniz."
                };
                _context.SohbetMesajlari.Add(systemMesaj);

                await _context.SaveChangesAsync();
                TempData["Mesaj"] = $"Talebiniz başarıyla yeni bir firmaya (Firma {newFirm.ToUpper()}) yönlendirildi.";
            }
            return RedirectToAction(nameof(GelenMesajlar));
        }
    }
}
