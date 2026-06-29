using LogAI.Data;
using LogAI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace LogAI.Controllers
{
    public class ChatController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        
        public ChatController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost]
        public async Task<IActionResult> MesajIsle([FromBody] ChatRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.Mesaj))
            {
                return Json(new { cevap = "Lütfen geçerli bir mesaj girin." });
            }

            string kullaniciMesaji = request.Mesaj;
            string apiKey = _configuration["Gemini:ApiKey"] ?? "";

            
            string systemPrompt = @"Sen bir lojistik asistanısın. Kullanıcının mesajından şu bilgileri çıkar: 
            1. CikisSehri (Örn: İstanbul)
            2. VarisSehri (Örn: Berlin)
            3. UrunTuru (Örn: Gıda, Hammadde)
            4. GonderiTuru (Örn: Palet, Koli)
            5. AgirlikBirimi (Örn: Ton, Kilo)
            6. Miktar (Sayısal değer, Örn: 2)
            7. AdSoyad (Kullanıcı adını ve soyadını verdiyse)
            8. Telefon (Kullanıcı telefon numarası verdiyse)
            9. Email (Kullanıcı e-posta adresi verdiyse)

            Lütfen SADECE geçerli bir JSON formatında cevap ver. Bulamadığın veriler için null döndür. Başka hiçbir metin yazma.
            Format şu şekilde olmalı: {""CikisSehri"": ""..."", ""VarisSehri"": ""..."", ""UrunTuru"": ""..."", ""GonderiTuru"": ""..."", ""AgirlikBirimi"": ""..."", ""Miktar"": 0, ""AdSoyad"": ""..."", ""Telefon"": ""..."", ""Email"": ""...""}";

            
            using (var client = new HttpClient())
            {
                string geminiUrl = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}";

                var requestBody = new
                {
                    system_instruction = new
                    {
                        parts = new[] { new { text = systemPrompt } }
                    },
                    contents = new[]
                    {
                        new { role = "user", parts = new[] { new { text = kullaniciMesaji } } }
                    },
                    generationConfig = new
                    {
                        temperature = 0.1,
                        responseMimeType = "application/json"
                    }
                };

                var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

                try
                {
                    var response = await client.PostAsync(geminiUrl, content);

                    if (response.IsSuccessStatusCode)
                    {
                        var responseString = await response.Content.ReadAsStringAsync();
                        using (JsonDocument doc = JsonDocument.Parse(responseString))
                        {
                            var root = doc.RootElement;
                            var aiResponseText = root.GetProperty("candidates")[0]
                                                     .GetProperty("content")
                                                     .GetProperty("parts")[0]
                                                     .GetProperty("text").GetString();

                            var aiData = JsonSerializer.Deserialize<AiFiyatSorgu>(aiResponseText ?? "{}");

                            
                            if (aiData != null && !string.IsNullOrEmpty(aiData.AdSoyad) && !string.IsNullOrEmpty(aiData.Telefon))
                            {
                                var yeniTalep = new TeklifTalep
                                {
                                    
                                    CikisSehri = !string.IsNullOrEmpty(aiData.CikisSehri) ? aiData.CikisSehri : "Sohbetten Alınamadı",
                                    VarisSehri = !string.IsNullOrEmpty(aiData.VarisSehri) ? aiData.VarisSehri : "Sohbetten Alınamadı",
                                    UrunTuru = !string.IsNullOrEmpty(aiData.UrunTuru) ? aiData.UrunTuru : "Belirtilmedi",
                                    GonderiTuru = !string.IsNullOrEmpty(aiData.GonderiTuru) ? aiData.GonderiTuru : "Belirtilmedi",
                                    AgirlikBirimi = !string.IsNullOrEmpty(aiData.AgirlikBirimi) ? aiData.AgirlikBirimi : "Belirtilmedi",
                                    Hacim = "Belirtilmedi",
                                    Miktar = aiData.Miktar,
                                    AdSoyad = aiData.AdSoyad,
                                    Telefon = aiData.Telefon,
                                    Email = !string.IsNullOrEmpty(aiData.Email) ? aiData.Email : "Belirtilmedi",
                                    TalepDurumu = "Bekliyor",
                                    OlusturulmaTarihi = System.DateTime.Now
                                };

                                _context.TeklifTalepleri.Add(yeniTalep);
                                await _context.SaveChangesAsync(); 

                                return Json(new { cevap = $"✅ Teşekkürler <b>{aiData.AdSoyad}</b>. Talebiniz başarıyla operasyon ekibimize iletildi. En kısa sürede <b>{aiData.Telefon}</b> numarasından size dönüş yapılacaktır." });
                            }

                            
                            if (aiData != null && !string.IsNullOrEmpty(aiData.CikisSehri) && !string.IsNullOrEmpty(aiData.VarisSehri))
                            {
                                var fiyatSorgusu = _context.Fiyatlar.FirstOrDefault(f =>
                                    f.CikisSehri.ToLower() == aiData.CikisSehri.ToLower() &&
                                    f.VarisSehri.ToLower() == aiData.VarisSehri.ToLower() &&
                                    f.YukTipi.ToLower() == (aiData.GonderiTuru ?? "").ToLower() &&
                                    f.MinMiktar <= aiData.Miktar &&
                                    f.MaxMiktar >= aiData.Miktar);

                                if (fiyatSorgusu != null)
                                {
                                    decimal toplamTutar = fiyatSorgusu.Tutar * aiData.Miktar;
                                    string botCevabi = $"✅ <b>Harika haber!</b> {aiData.CikisSehri} - {aiData.VarisSehri} rotası için {aiData.Miktar} {aiData.AgirlikBirimi} {aiData.UrunTuru} taşıma bedelimiz: <br><br> <h3 style='color:green;'>{toplamTutar} {fiyatSorgusu.ParaBirimi}</h3>";
                                    return Json(new { cevap = botCevabi });
                                }
                                else
                                {
                                    string botCevabi = $"⚠️ Maalesef <b>{aiData.CikisSehri} - {aiData.VarisSehri}</b> rotası için otomatik fiyat bulunamadı.<br><br>Operasyon ekibimizin size özel fiyat çalışabilmesi için lütfen <b>Ad, Soyad, Telefon ve E-mail</b> bilgilerinizi tek bir mesajda yazar mısınız?";
                                    return Json(new { cevap = botCevabi });
                                }
                            }

                            return Json(new { cevap = "Mesajınızı tam anlayamadım. Lütfen rotanızı ve yük miktarınızı belirterek tekrar dener misiniz?" });
                        }
                    }
                    else
                    {
                        var errorString = await response.Content.ReadAsStringAsync();
                        return Json(new { cevap = $"Yapay Zeka API Hatası oluştu. Durum Kodu: {response.StatusCode}. Detay: {errorString}" });
                    }
                }
                catch (System.Exception ex)
                {
                    return Json(new { cevap = $"Sistemsel bir hata oluştu: {ex.Message}" });
                }
            }
        }
    }

    public class ChatRequest
    {
        public string? Mesaj { get; set; }
    }

    public class AiFiyatSorgu
    {
        public string? CikisSehri { get; set; }
        public string? VarisSehri { get; set; }
        public string? UrunTuru { get; set; }
        public string? GonderiTuru { get; set; }
        public string? AgirlikBirimi { get; set; }
        public decimal Miktar { get; set; }
        
        public string? AdSoyad { get; set; }
        public string? Telefon { get; set; }
        public string? Email { get; set; }
    }

}