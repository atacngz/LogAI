using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using LogAI.Data;
using LogAI.Models;
using System.Security.Claims;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace LogAI.Controllers
{
    [Authorize]
    public class TeklifAlController : Controller
    {
        private static readonly HttpClient _httpClient = new HttpClient();
        private readonly IConfiguration _configuration;
        private readonly AppDbContext _context;
        private readonly LogAI.Services.IPricingService _pricingService;

        public TeklifAlController(IConfiguration configuration, AppDbContext context, LogAI.Services.IPricingService pricingService)
        {
            _configuration = configuration;
            _context = context;
            _pricingService = pricingService;
        }

        public async Task<IActionResult> Index()
        {
            string userEmail = User.FindFirstValue(ClaimTypes.Email) ?? "";
            var sohbetler = await _context.AiSohbetOturumlari
                                          .Where(o => o.KullaniciEmail == userEmail)
                                          .OrderByDescending(o => o.GuncellenmeTarihi)
                                          .ToListAsync();
            ViewBag.Sohbetler = sohbetler;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> MesajIsle([FromBody] ChatIstek model)
        {
            if (string.IsNullOrEmpty(model?.Mesaj))
            {
                return BadRequest("Mesaj boş olamaz.");
            }

            string userEmail = User.FindFirstValue(ClaimTypes.Email) ?? "bilinmeyen@kullanici.com";
            AiSohbetOturumu oturum = null;

            if (model.SessionId.HasValue && model.SessionId.Value > 0)
            {
                oturum = await _context.AiSohbetOturumlari
                                       .Include(o => o.Mesajlar)
                                       .FirstOrDefaultAsync(o => o.Id == model.SessionId.Value && o.KullaniciEmail == userEmail);
            }

            if (oturum == null)
            {
                oturum = new AiSohbetOturumu
                {
                    KullaniciEmail = userEmail,
                    Baslik = model.Mesaj.Length > 30 ? model.Mesaj.Substring(0, 30) + "..." : model.Mesaj,
                    Mesajlar = new List<AiSohbetMesaji>()
                };
                _context.AiSohbetOturumlari.Add(oturum);
            }

            var userMesaj = new AiSohbetMesaji
            {
                Rol = "user",
                Mesaj = model.Mesaj
            };
            if (oturum.Mesajlar == null) oturum.Mesajlar = new List<AiSohbetMesaji>();
            oturum.Mesajlar.Add(userMesaj);
            oturum.GuncellenmeTarihi = DateTime.Now;
            await _context.SaveChangesAsync();

            string apiKey = _configuration["Gemini:ApiKey"]?.Trim() ?? "";

            if (string.IsNullOrEmpty(apiKey))
            {
                return Json(new { cevap = "⚠️ Sistem Hatası: Gemini API Anahtarı okunamadı." });
            }

            string endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}";

            var allFirms = new List<string>
            {
                "- Firma A (a): Karayolu taşımacılığı ve Avrupa rotalarında uzmandır.",
                "- Firma B (b): Denizyolu taşımacılığı ve Asya/Amerika rotalarında uzmandır.",
                "- Firma C (c): Havayolu taşımacılığı ve Express/Acil gönderilerde uzmandır.",
                "- Firma D (d): Ağır yük ve Proje Taşımacılığında uzmandır.",
                "- Firma E (e): Soğuk zincir ve Gıda taşımacılığında uzmandır.",
                "- Firma F (f): Tehlikeli madde (ADR) ve Kimyasal taşımacılığında uzmandır."
            };

            var rnd = new Random();
            var selectedFirms = allFirms.OrderBy(x => rnd.Next()).Take(3).ToList();
            string firmalarMetni = string.Join("\n", selectedFirms);
            
            string exampleFirmKey = selectedFirms[0].Split('(')[1].Split(')')[0];

            string systemPrompt = $@"Sen 'LogAI' adında profesyonel, kibar ve çözüm odaklı bir yapay zeka lojistik asistanısın. 
Görevin müşterilerin lojistik rotalarını analiz edip uygun nakliye firmasını seçmektir. 
Müşteriden şu bilgileri almalısın: Çıkış Şehri, Varış Şehri, Ürün Türü (hammadde, gıda vb.), Gönderi Türü (palet, koli vb.), Miktar ve Ağırlık Birimi (ton, kg vb.).
ÖNEMLİ KURAL: Eğer Gönderi Türü 'palet' ise, Ağırlık Birimi ZORUNLU DEĞİLDİR, müşteriye sorma.
Hacim bilgisi için müşteriye şu kurumsal dille sor: 'Hacim bilgisi isteğe bağlıdır ancak daha doğru sonuçlar için dilerseniz girebilirsiniz.'
Eğer zorunlu bilgiler eksikse nazikçe sor.
Tüm bilgiler tamamlandığında, KESİNLİKLE fiyat veya maliyet hakkında konuşma, hesaplama yapma ve 'sistemde fiyat bulunmuyor' gibi özür cümleleri kurma. SADECE rotasına/ihtiyacına en uygun olan şu 3 firmadan BİRİNİ uzmanlığına göre seçerek öner:
{firmalarMetni}
Tüm bilgiler alındıysa ve uygun firmayı seçtiysen, cevabının en sonuna GİZLİ olarak şu formatta bir etiket ekle: [TALEP_OLUSTUR:FirmaEmail:Çıkış:Varış:ÜrünTürü:GönderiTürü:Miktar:Birim:Hacim]
Hacim veya Birim girilmediyse oraya 'Belirtilmedi' yaz.
Örnek etiket: [TALEP_OLUSTUR:{exampleFirmKey}:İstanbul:Berlin:Demir:Palet:10:Belirtilmedi:Belirtilmedi]
Cevaplarını kısa tut ve önemli kelimeleri markdown kalın (**) yaz.";

            var contentsList = new List<object>();
            var gecmisMesajlar = oturum.Mesajlar.OrderBy(m => m.Tarih).ToList();
            foreach (var m in gecmisMesajlar)
            {
                contentsList.Add(new { role = m.Rol, parts = new[] { new { text = m.Mesaj } } });
            }

            var requestBody = new
            {
                system_instruction = new
                {
                    parts = new[] { new { text = systemPrompt } }
                },
                contents = contentsList,
                generationConfig = new
                {
                    temperature = 0.5,
                }
            };

            string jsonBody = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            
            _httpClient.DefaultRequestHeaders.Clear();

            try
            {
                HttpResponseMessage response = await _httpClient.PostAsync(endpoint, content);
                string responseString = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    
                    using JsonDocument doc = JsonDocument.Parse(responseString);
                    var aiCevabi = doc.RootElement
                                      .GetProperty("candidates")[0]
                                      .GetProperty("content")
                                      .GetProperty("parts")[0]
                                      .GetProperty("text")
                                      .GetString() ?? "";

                    
                    var regex = new Regex(@"\[TALEP_OLUSTUR:(.*?):(.*?):(.*?):(.*?):(.*?):(.*?):(.*?):(.*?)\]");
                    var match = regex.Match(aiCevabi);
                    object? talepBilgileri = null;

                    if (match.Success)
                    {
                        string firmaEmail = match.Groups[1].Value.Trim();
                        string cikis = match.Groups[2].Value.Trim();
                        string varis = match.Groups[3].Value.Trim();
                        string urunTuru = match.Groups[4].Value.Trim();
                        string gonderiTuru = match.Groups[5].Value.Trim();
                        string miktarStr = match.Groups[6].Value.Trim();
                        string birim = match.Groups[7].Value.Trim();
                        string hacim = match.Groups[8].Value.Trim();

                        decimal miktar = 0;
                        var miktarMatch = Regex.Match(miktarStr, @"\d+(\.\d+)?");
                        if (miktarMatch.Success) decimal.TryParse(miktarMatch.Value, out miktar);

                        string yuk = $"{urunTuru} - {gonderiTuru}"; 

                        decimal miktarDegeri = miktar == 0 ? 1 : miktar;
                        int paletSayisi = gonderiTuru.ToLower().Contains("palet") ? (int)miktarDegeri : 0;
                        decimal agirlikKg = paletSayisi == 0 ? miktarDegeri * 1000 : 0; 
                        if (birim.ToLower().Contains("ton")) {
                            agirlikKg = miktarDegeri * 1000;
                        } else if (birim.ToLower().Contains("kg") || birim.ToLower().Contains("kilo")) {
                            agirlikKg = miktarDegeri;
                        } else if (paletSayisi == 0) {
                            agirlikKg = miktarDegeri;
                        }

                        var fiyatIstek = new LogAI.Models.FiyatHesaplamaRequest
                        {
                            CikisSehri = cikis,
                            VarisSehri = varis,
                            PaletSayisi = paletSayisi == 0 ? 10 : paletSayisi, 
                            AgirlikKg = agirlikKg == 0 ? 500 : agirlikKg
                        };

                        var fiyatCevap = await _pricingService.CalculatePriceAsync(fiyatIstek);

                        talepBilgileri = new
                        {
                            FirmaEmail = firmaEmail,
                            CikisSehri = cikis,
                            VarisSehri = varis,
                            UrunTuru = urunTuru,
                            GonderiTuru = gonderiTuru,
                            Miktar = miktar == 0 ? 1 : miktar,
                            AgirlikBirimi = birim,
                            Hacim = hacim,
                            SistemFiyati = fiyatCevap.SatisFiyati
                        };

                        
                        aiCevabi = aiCevabi.Replace(match.Value, "").Trim();
                        
                        
                        string firmaAdi = "Bilinmeyen Firma";
                        switch(firmaEmail.ToLower()) {
                            case "a": firmaAdi = "Firma A"; break;
                            case "b": firmaAdi = "Firma B"; break;
                            case "c": firmaAdi = "Firma C"; break;
                            case "d": firmaAdi = "Firma D"; break;
                            case "e": firmaAdi = "Firma E"; break;
                            case "f": firmaAdi = "Firma F"; break;
                        }
                        aiCevabi = $"**📋 Operasyon Bilgileri:**\n- **Nereden:** {cikis}\n- **Nereye:** {varis}\n- **Ürün Türü:** {urunTuru}\n- **Gönderi Türü:** {gonderiTuru}\n- **Miktar:** {miktarStr} {birim}\n- **Hacim:** {hacim}\n- **Hesaplanan Mesafe:** {fiyatCevap.MesafeKm} KM\n\n" +
                                   $"💰 **Sistemimizin bu operasyon için belirlediği güncel piyasa fiyatı:** **{fiyatCevap.SatisFiyati:N2} TL**\n\n" +
                                   $"🏢 **Önerilen Nakliye Firması:** {firmaAdi}\n\n" +
                                   $"{aiCevabi}\n\n" +
                                   $"Size en uygun bulduğum bu firmaya talep göndermek ister misiniz?";
                    }

                    var botMesaj = new AiSohbetMesaji
                    {
                        AiSohbetOturumuId = oturum.Id,
                        Rol = "model",
                        Mesaj = aiCevabi
                    };
                    _context.AiSohbetMesajlari.Add(botMesaj);
                    oturum.GuncellenmeTarihi = DateTime.Now;
                    await _context.SaveChangesAsync();

                    return Json(new { cevap = aiCevabi, talepBilgileri, sessionId = oturum.Id });
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.ServiceUnavailable)
                {
                    var err = await response.Content.ReadAsStringAsync();
                    return Json(new { cevap = "Şu an sunucularımızda aşırı yoğunluk yaşanıyor, lütfen birazdan tekrar deneyin. ⏳ Detay: " + err });
                }
                else
                {
                    return Json(new { cevap = $"⚠️ Sistem Hatası: Lütfen daha sonra tekrar deneyin." });
                }
            }
            catch (System.Exception ex)
            {
                return Json(new { cevap = "⚠️ Sistemde bir bağlantı hatası oluştu: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> TalepOlustur([FromBody] YeniTalepIstek model)
        {
            if (model == null || string.IsNullOrEmpty(model.FirmaEmail))
            {
                return Json(new { success = false, mesaj = "Eksik bilgi veya firma seçilemedi." });
            }

            try
            {
                string userEmail = User.FindFirstValue(ClaimTypes.Email) ?? "";
                string userAd = User.FindFirstValue(ClaimTypes.Name) ?? "";

                var yeniTalep = new TeklifTalep
                {
                    AdSoyad = string.IsNullOrEmpty(userAd) ? "Müşteri" : userAd,
                    Email = string.IsNullOrEmpty(userEmail) ? "bilinmiyor@logai.com" : userEmail,
                    Telefon = "0000000000",
                    CikisSehri = string.IsNullOrWhiteSpace(model.CikisSehri) ? "Belirtilmedi" : model.CikisSehri,
                    VarisSehri = string.IsNullOrWhiteSpace(model.VarisSehri) ? "Belirtilmedi" : model.VarisSehri,
                    UrunTuru = model.UrunTuru ?? "Belirtilmedi",
                    GonderiTuru = model.GonderiTuru ?? "Belirtilmedi",
                    Miktar = model.Miktar == 0 ? 1 : model.Miktar,
                    AgirlikBirimi = model.AgirlikBirimi ?? "Belirtilmedi",
                    Hacim = model.Hacim ?? "Belirtilmedi",
                    FirmaEmail = model.FirmaEmail,
                    TalepDurumu = "Bekliyor",
                    SistemFiyati = model.SistemFiyati
                };

                _context.TeklifTalepleri.Add(yeniTalep);
                await _context.SaveChangesAsync();

                return Json(new { success = true, mesaj = "✅ Talebiniz ilgili firmaya başarıyla iletildi. Profilinizdeki 'Gelen Mesajlar' kısmından firmanın size ulaşmasını takip edebilirsiniz." });
            }
            catch (System.Exception ex)
            {
                string errorMsg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return Json(new { success = false, mesaj = "Veritabanı hatası: " + errorMsg });
            }
        }
        [HttpPost]
        public async Task<IActionResult> SohbetGetir(int sessionId)
        {
            string userEmail = User.FindFirstValue(ClaimTypes.Email) ?? "";
            var oturum = await _context.AiSohbetOturumlari
                                       .Include(o => o.Mesajlar)
                                       .FirstOrDefaultAsync(o => o.Id == sessionId && o.KullaniciEmail == userEmail);
            if (oturum == null) return NotFound();

            var mesajlar = oturum.Mesajlar.OrderBy(m => m.Tarih).Select(m => new { role = m.Rol, text = m.Mesaj }).ToList();
            return Json(mesajlar);
        }

        [HttpPost]
        public async Task<IActionResult> SohbetSil(int sessionId)
        {
            string userEmail = User.FindFirstValue(ClaimTypes.Email) ?? "";
            var oturum = await _context.AiSohbetOturumlari
                                       .FirstOrDefaultAsync(o => o.Id == sessionId && o.KullaniciEmail == userEmail);
            if (oturum != null)
            {
                _context.AiSohbetOturumlari.Remove(oturum);
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }
    }

    public class ChatIstek
    {
        public string? Mesaj { get; set; }
        public int? SessionId { get; set; }
    }

    public class YeniTalepIstek
    {
        public string? FirmaEmail { get; set; }
        public string? CikisSehri { get; set; }
        public string? VarisSehri { get; set; }
        public string? UrunTuru { get; set; }
        public string? GonderiTuru { get; set; }
        public string? AgirlikBirimi { get; set; }
        public string? Hacim { get; set; }
        public decimal Miktar { get; set; }
        public decimal SistemFiyati { get; set; }
    }
}