using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LogAI.Data;
using System.Security.Claims;
using System.Net.Mail;
using System.Net;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace LogAI.Controllers
{
    [Authorize] 
    public class ProfilController : Controller
    {
        private readonly AppDbContext _context;

        public ProfilController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            string email = User.FindFirstValue(ClaimTypes.Email) ?? "";
            var kullanici = _context.Kullanicilar.FirstOrDefault(x => x.Email == email);
            return View(kullanici);
        }

        [HttpPost]
        public async Task<IActionResult> Index(string adSoyad, string telefon, string yeniEmail, string mevcutSifre, string? yeniSifre, string? yeniSifreTekrar)
        {
            string aktifEmail = User.FindFirstValue(ClaimTypes.Email) ?? "";
            var kullanici = _context.Kullanicilar.FirstOrDefault(x => x.Email == aktifEmail);

            if (kullanici == null || kullanici.Sifre != mevcutSifre)
            {
                TempData["Hata"] = "Mevcut şifrenizi yanlış girdiniz. Değişiklikler kaydedilmedi.";
                return RedirectToAction("Index");
            }

            
            if (!string.IsNullOrEmpty(yeniSifre))
            {
                if (yeniSifre != yeniSifreTekrar)
                {
                    TempData["Hata"] = "Yeni girdiğiniz şifreler birbiriyle eşleşmiyor!";
                    return RedirectToAction("Index");
                }

                var sifreKurali = new System.Text.RegularExpressions.Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$");
                if (!sifreKurali.IsMatch(yeniSifre))
                {
                    TempData["Hata"] = "Yeni şifreniz en az 8 karakter uzunluğunda olmalı; en az 1 büyük harf, 1 küçük harf, 1 rakam ve 1 özel sembol (!@#$ vb.) içermelidir.";
                    return RedirectToAction("Index");
                }

                kullanici.Sifre = yeniSifre;
            }

            kullanici.AdSoyad = adSoyad;
            kullanici.Telefon = telefon;

            if (aktifEmail != yeniEmail)
            {
                if (_context.Kullanicilar.Any(x => x.Email == yeniEmail))
                {
                    TempData["Hata"] = "Bu yeni e-posta adresi başka bir kullanıcı tarafından kullanılıyor.";
                    return RedirectToAction("Index");
                }

                Random rnd = new Random();
                string dogrulamaKodu = rnd.Next(100000, 999999).ToString();

                kullanici.Email = yeniEmail;
                kullanici.EmailOnayliMi = false;
                kullanici.DogrulamaKodu = dogrulamaKodu;

                await _context.SaveChangesAsync();
                MailGonder(yeniEmail, "LogAI - Yeni E-Posta Doğrulama", $"E-posta adresinizi değiştirdiniz. Yeni doğrulama kodunuz: {dogrulamaKodu}");

                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                TempData["Email"] = yeniEmail;
                return RedirectToAction("Dogrulama", "Admin");
            }

            await _context.SaveChangesAsync();
            TempData["Basari"] = "Hesap bilgileriniz başarıyla güncellendi.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult HesapSilTalep()
        {
            string email = User.FindFirstValue(ClaimTypes.Email) ?? "";
            var kullanici = _context.Kullanicilar.FirstOrDefault(x => x.Email == email);

            if (kullanici != null)
            {
                Random rnd = new Random();
                kullanici.DogrulamaKodu = rnd.Next(100000, 999999).ToString();
                _context.SaveChanges();

                MailGonder(kullanici.Email, "LogAI - Hesap Silme Onayı", $"Hesabınızı kalıcı olarak silmek istediniz. İşlemi onaylamak için silme kodunuz: {kullanici.DogrulamaKodu}");
            }

            return RedirectToAction("HesapSilDogrulama");
        }

        [HttpGet]
        public IActionResult HesapSilDogrulama() { return View(); }

        [HttpPost]
        public async Task<IActionResult> HesapSilDogrulama(string dogrulamaKodu)
        {
            string email = User.FindFirstValue(ClaimTypes.Email) ?? "";
            var kullanici = _context.Kullanicilar.FirstOrDefault(x => x.Email == email);

            if (kullanici != null && kullanici.DogrulamaKodu == dogrulamaKodu)
            {
                _context.Kullanicilar.Remove(kullanici);
                await _context.SaveChangesAsync();
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

                return RedirectToAction("Index", "Home"); 
            }

            ViewBag.Hata = "Hatalı doğrulama kodu girdiniz!";
            return View();
        }

        private void MailGonder(string kime, string konu, string icerik)
        {
            try
            {
                var smtpClient = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential("atacengizoztabak04@gmail.com", "koojmeqvyhuoznqq"), 
                    EnableSsl = true,
                };
                smtpClient.Send("atacengizoztabak04@gmail.com", kime, konu, icerik);
            }
            catch (Exception ex) 
            {
                Console.WriteLine("Mail gönderme hatası: " + ex.Message);
            }
        }
    }
}