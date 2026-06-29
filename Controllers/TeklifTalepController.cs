using LogAI.Data;
using LogAI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LogAI.Controllers
{
    [Authorize]
    public class TeklifTalepController : Controller
    {
        private readonly AppDbContext _context;
        private readonly LogAI.Services.IPricingService _pricingService;

        public TeklifTalepController(AppDbContext context, LogAI.Services.IPricingService pricingService)
        {
            _context = context;
            _pricingService = pricingService;
        }

        public async Task<IActionResult> Index(string status = null)
        {
            var query = _context.TeklifTalepleri.Where(t => t.TalepDurumu != "[AdminSilindi]" && string.IsNullOrEmpty(t.FirmaEmail));

            if (status == "Bekliyor")
            {
                query = query.Where(t => t.TalepDurumu == "Bekliyor");
            }
            else if (status == "İşleme Alındı")
            {
                query = query.Where(t => t.TalepDurumu == "İşleme Alındı");
            }
            else if (status == "Tamamlananlar")
            {
                query = query.Where(t => t.TalepDurumu == "Sonuçlandı" || t.TalepDurumu == "Tamamlandı" || t.TalepDurumu == "Onaylandı");
            }

            ViewBag.CurrentStatus = status;
            return View(await query.ToListAsync());
        }

        
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var teklifTalep = await _context.TeklifTalepleri
                .FirstOrDefaultAsync(m => m.Id == id);
            if (teklifTalep == null)
            {
                return NotFound();
            }

            ViewBag.Firmalar = await _context.Kullanicilar.Where(k => k.Rol == "Firma").ToListAsync();

            return View(teklifTalep);
        }

        
        public IActionResult Create()
        {
            return View();
        }

        
        
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,CikisSehri,VarisSehri,UrunTuru,GonderiTuru,Miktar,AgirlikBirimi,Hacim,AdSoyad,Telefon,Email,TalepDurumu,OlusturulmaTarihi")] TeklifTalep teklifTalep)
        {
            if (ModelState.IsValid)
            {
                teklifTalep.AdminCevabi = "";
                _context.Add(teklifTalep);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(teklifTalep);
        }

        
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var teklifTalep = await _context.TeklifTalepleri.FindAsync(id);
            if (teklifTalep == null)
            {
                return NotFound();
            }
            return View(teklifTalep);
        }

        
        
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,CikisSehri,VarisSehri,UrunTuru,GonderiTuru,Miktar,AgirlikBirimi,Hacim,AdSoyad,Telefon,Email,TalepDurumu,OlusturulmaTarihi")] TeklifTalep teklifTalep)
        {
            if (id != teklifTalep.Id)
            {
                return NotFound();
            }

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
                try
                {
                    _context.Update(teklifTalep);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TeklifTalepExists(teklifTalep.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(teklifTalep);
        }

        
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var teklifTalep = await _context.TeklifTalepleri
                .FirstOrDefaultAsync(m => m.Id == id);
            if (teklifTalep == null)
            {
                return NotFound();
            }

            return View(teklifTalep);
        }

        
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var teklifTalep = await _context.TeklifTalepleri.FindAsync(id);
            if (teklifTalep != null)
            {
                if (teklifTalep.TalepDurumu == "[KullaniciSilindi]") 
                {
                    _context.TeklifTalepleri.Remove(teklifTalep);
                } 
                else 
                {
                    teklifTalep.TalepDurumu = "[AdminSilindi]";
                }
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status, string adminCevabi, string? onerilenFirmaEmail)
        {
            var teklifTalep = await _context.TeklifTalepleri.FindAsync(id);
            if (teklifTalep == null)
            {
                return NotFound();
            }

            teklifTalep.TalepDurumu = status;
            if (adminCevabi != null) 
            {
                teklifTalep.AdminCevabi = adminCevabi;
            }

            if (onerilenFirmaEmail != null)
            {
                teklifTalep.OnerilenFirmaEmail = onerilenFirmaEmail == "" ? null : onerilenFirmaEmail;
            }

            var adminEmail = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
            if (!string.IsNullOrEmpty(adminEmail))
            {
                var admin = await _context.Kullanicilar.FirstOrDefaultAsync(k => k.Email == adminEmail);
                if (admin != null)
                {
                    if (status == "İşleme Alındı" && teklifTalep.IslemeAlanAdminId == null)
                    {
                        teklifTalep.IslemeAlanAdminId = admin.Id;
                        teklifTalep.IslemeAlanAdminAdSoyad = admin.AdSoyad;
                    }
                    else if (status == "Sonuçlandı" && teklifTalep.SonuclayanAdminId == null)
                    {
                        teklifTalep.SonuclayanAdminId = admin.Id;
                        teklifTalep.SonuclayanAdminAdSoyad = admin.AdSoyad;
                    }
                }
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = id });
        }

        private bool TeklifTalepExists(int id)
        {
            return _context.TeklifTalepleri.Any(e => e.Id == id);
        }

        [HttpGet]
        public async Task<IActionResult> SmartEstimate(int id)
        {
            var teklifTalep = await _context.TeklifTalepleri.FindAsync(id);
            if (teklifTalep == null)
            {
                return NotFound();
            }

            string yuk = (teklifTalep.UrunTuru + " - " + teklifTalep.GonderiTuru) ?? "";
            decimal miktar = teklifTalep.Miktar ?? 0;
            int paletSayisi = yuk.ToLower().Contains("palet") ? (int)miktar : 0;
            decimal agirlikKg = paletSayisi == 0 ? miktar * 1000 : 0; 
            if (yuk.ToLower().Contains("ton")) {
                agirlikKg = miktar * 1000;
            } else if (paletSayisi == 0) {
                agirlikKg = miktar;
            }

            var fiyatIstek = new LogAI.Models.FiyatHesaplamaRequest
            {
                CikisSehri = teklifTalep.CikisSehri,
                VarisSehri = teklifTalep.VarisSehri,
                PaletSayisi = paletSayisi == 0 ? 10 : paletSayisi, 
                AgirlikKg = agirlikKg == 0 ? 500 : agirlikKg
            };

            var fiyatCevap = await _pricingService.CalculatePriceAsync(fiyatIstek);
            return Json(new { success = true, fiyat = fiyatCevap.SatisFiyati, mesaj = $"Tahmini Fiyat: {fiyatCevap.SatisFiyati:N2} TL" });
        }
    }
}
