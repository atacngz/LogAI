using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using LogAI.Data;

namespace LogAI.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var talepler = await _context.TeklifTalepleri
                .Where(t => t.TalepDurumu != "[AdminSilindi]" && string.IsNullOrEmpty(t.FirmaEmail))
                .ToListAsync();
            
            var toplamTalep = talepler.Count;
            var bekleyenOnaylar = talepler.Count(x => x.TalepDurumu == "Bekliyor");
            var islemeAlinanlar = talepler.Count(x => x.TalepDurumu == "İşleme Alındı");
            var tamamlananTeslimatlar = talepler.Count(x => x.TalepDurumu == "Sonuçlandı" || x.TalepDurumu == "Tamamlandı" || x.TalepDurumu == "Onaylandı");
            
            ViewBag.ToplamTalep = toplamTalep;
            ViewBag.BekleyenOnaylar = bekleyenOnaylar;
            ViewBag.IslemeAlinanlar = islemeAlinanlar;
            ViewBag.TamamlananTeslimatlar = tamamlananTeslimatlar;

            return View();
        }
    }
}
