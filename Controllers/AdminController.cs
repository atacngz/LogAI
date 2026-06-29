using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using LogAI.Data;
using LogAI.Models;
using System.Text.RegularExpressions;
using System.Net;
using System.Net.Mail;

namespace LogAI.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        
        [HttpGet]
        public IActionResult Giris() { return View(); }

        [HttpPost]
        public async Task<IActionResult> Giris(string email, string sifre)
        {
            var adminKullanici = _context.Kullanicilar.FirstOrDefault(x => x.Email == "ad");
            if (adminKullanici == null)
            {
                adminKullanici = new Kullanici
                {
                    AdSoyad = "Sistem Admini",
                    Email = "ad",
                    Telefon = "0000000000",
                    Sifre = "123",
                    EmailOnayliMi = true,
                    Rol = "Admin"
                };
                _context.Kullanicilar.Add(adminKullanici);
            }
            else
            {
                adminKullanici.Rol = "Admin";
            }

            var yoneticiKullanici = _context.Kullanicilar.FirstOrDefault(x => x.Email == "y");
            if (yoneticiKullanici == null)
            {
                yoneticiKullanici = new Kullanici
                {
                    AdSoyad = "Sistem Yöneticisi",
                    Email = "y",
                    Telefon = "0000000000",
                    Sifre = "123",
                    EmailOnayliMi = true,
                    Rol = "Yonetici"
                };
                _context.Kullanicilar.Add(yoneticiKullanici);
            }
            else
            {
                yoneticiKullanici.Rol = "Yonetici";
            }
            
            var firmaListesi = new[]
            {
                new { Email = "a", Ad = "Firma A (Karayolu & Avrupa)", Sifre = "123", Rol = "Firma" },
                new { Email = "b", Ad = "Firma B (Denizyolu & Asya/Amerika)", Sifre = "123", Rol = "Firma" },
                new { Email = "c", Ad = "Firma C (Havayolu & Express)", Sifre = "123", Rol = "Firma" },
                new { Email = "d", Ad = "Firma D (Ağır Yük & Proje Taşıma)", Sifre = "123", Rol = "Firma" },
                new { Email = "e", Ad = "Firma E (Soğuk Zincir & Gıda)", Sifre = "123", Rol = "Firma" },
                new { Email = "f", Ad = "Firma F (Tehlikeli Madde & ADR)", Sifre = "123", Rol = "Firma" }
            };

            foreach (var firma in firmaListesi)
            {
                var existing = _context.Kullanicilar.FirstOrDefault(x => x.Email == firma.Email);
                if (existing == null)
                {
                    _context.Kullanicilar.Add(new Kullanici
                    {
                        AdSoyad = firma.Ad,
                        Email = firma.Email,
                        Telefon = "0000000000",
                        Sifre = firma.Sifre,
                        EmailOnayliMi = true,
                        Rol = firma.Rol
                    });
                }
                else
                {
                    existing.Rol = firma.Rol;
                }
            }
            
            await _context.SaveChangesAsync();
            
            var kullanici = _context.Kullanicilar.FirstOrDefault(x => x.Email == email && x.Sifre == sifre);

            if (kullanici != null)
            {
                if (!kullanici.EmailOnayliMi)
                {
                    TempData["Email"] = kullanici.Email;
                    return RedirectToAction("Dogrulama"); 
                }

                string kullaniciRolu = kullanici.Rol ?? "Musteri";

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, kullanici.AdSoyad),
                    new Claim(ClaimTypes.Email, kullanici.Email),
                    new Claim(ClaimTypes.Role, kullaniciRolu) 
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                if (kullaniciRolu == "Yonetici")
                {
                    return RedirectToAction("Index", "Yonetici");
                }
                else if (kullaniciRolu == "Admin")
                {
                    return RedirectToAction("Index", "Dashboard");
                }
                else if (kullaniciRolu == "Firma")
                {
                    return RedirectToAction("Index", "Firma");
                }
                else
                {
                    return RedirectToAction("Index", "TeklifAl");
                }
            }

            ViewBag.Hata = "E-Mail adresi veya şifre hatalı!";
            return View();
        }

        
        [HttpGet]
        public IActionResult KayitOl() { return View(); }

        [HttpPost]
        public async Task<IActionResult> KayitOl(string adSoyad, string email, string telefon, string sifre, string sifreTekrar)
        {
            if (sifre != sifreTekrar)
            {
                ViewBag.Hata = "Girdiğiniz şifreler birbiriyle eşleşmiyor!";
                return View();
            }

            var sifreKurali = new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$");
            if (!sifreKurali.IsMatch(sifre))
            {
                ViewBag.Hata = "Şifreniz en az 8 karakter uzunluğunda olmalı; en az 1 büyük harf, 1 küçük harf, 1 rakam ve 1 özel sembol (!@#$ vb.) içermelidir.";
                return View();
            }

            if (_context.Kullanicilar.Any(x => x.Email == email))
            {
                ViewBag.Hata = "Bu e-posta adresi sistemde zaten kayıtlı!";
                return View();
            }

            Random rnd = new Random();
            string dogrulamaKodu = rnd.Next(100000, 999999).ToString();

            var yeniKullanici = new Kullanici
            {
                AdSoyad = adSoyad,
                Email = email,
                Telefon = telefon,
                Sifre = sifre,
                EmailOnayliMi = false,
                DogrulamaKodu = dogrulamaKodu
            };

            _context.Kullanicilar.Add(yeniKullanici);
            await _context.SaveChangesAsync();

            try
            {
                var smtpClient = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential("atacengizoztabak04@gmail.com", "koojmeqvyhuoznqq"),
                    EnableSsl = true,
                };

                smtpClient.Send("atacengizoztabak04@gmail.com", email, "LogAI - E-Posta Doğrulama", $"Aramıza hoş geldin! Hesabınızı aktifleştirmek için doğrulama kodunuz: {dogrulamaKodu}");
            }
            catch (Exception ex)
            {
                ViewBag.Hata = "Kayıt başarılı ancak e-posta gönderilirken bir hata oluştu: " + ex.Message;
                return View();
            }

            TempData["Email"] = email;
            return RedirectToAction("Dogrulama"); 
        }

        
        [HttpGet]
        public IActionResult Dogrulama()
        {
            if (TempData["Email"] == null) return RedirectToAction("Giris");

            ViewBag.Email = TempData["Email"];
            TempData.Keep("Email"); 
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Dogrulama(string dogrulamaKodu)
        {
            string email = TempData["Email"]?.ToString() ?? "";
            var kullanici = _context.Kullanicilar.FirstOrDefault(x => x.Email == email);

            if (kullanici != null && kullanici.DogrulamaKodu == dogrulamaKodu)
            {
                kullanici.EmailOnayliMi = true;
                kullanici.DogrulamaKodu = null;
                await _context.SaveChangesAsync();

                TempData["Mesaj"] = "E-Posta adresiniz başarıyla doğrulandı! Şimdi giriş yapabilirsiniz.";
                return RedirectToAction("Giris");
            }

            ViewBag.Email = email;
            TempData.Keep("Email");
            ViewBag.Hata = "Girdiğiniz doğrulama kodu hatalı!";
            return View();
        }

        [HttpGet]
        public IActionResult SifremiUnuttum()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SifremiUnuttum(string email)
        {
            var kullanici = _context.Kullanicilar.FirstOrDefault(x => x.Email == email);
            if (kullanici == null)
            {
                ViewBag.Hata = "Bu e-posta adresi ile kayıtlı bir kullanıcı bulunamadı!";
                return View();
            }

            
            string yeniSifre = GenerateRandomPassword();
            kullanici.Sifre = yeniSifre;
            await _context.SaveChangesAsync();

            
            try
            {
                var smtpClient = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential("atacengizoztabak04@gmail.com", "koojmeqvyhuoznqq"),
                    EnableSsl = true,
                };

                string mailIcerik = $@"Merhaba {kullanici.AdSoyad},
LogAI hesabınız için şifre sıfırlama talebinde bulundunuz.

Yeni Geçici Şifreniz: {yeniSifre}

Bu şifre ile sisteme giriş yaptıktan sonra profil ayarlarınızdan şifrenizi değiştirebilirsiniz.";

                smtpClient.Send("atacengizoztabak04@gmail.com", email, "LogAI - Şifre Sıfırlama", mailIcerik);
            }
            catch (Exception ex)
            {
                ViewBag.Hata = "Geçici şifreniz oluşturuldu fakat e-posta gönderilirken bir hata oluştu: " + ex.Message;
                return View();
            }

            TempData["Mesaj"] = "Geçici şifreniz başarıyla e-posta adresinize gönderildi! Lütfen gelen kutunuzu (ve spam klasörünü) kontrol edin.";
            return RedirectToAction("Giris");
        }

        private string GenerateRandomPassword()
        {
            const string uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string lowercase = "abcdefghijklmnopqrstuvwxyz";
            const string digits = "0123456789";
            const string specials = "!@#$%*";
            
            var random = new Random();
            
            var chars = new List<char>
            {
                uppercase[random.Next(uppercase.Length)],
                lowercase[random.Next(lowercase.Length)],
                digits[random.Next(digits.Length)],
                specials[random.Next(specials.Length)]
            };
            
            string allChars = uppercase + lowercase + digits + specials;
            for (int i = 0; i < 6; i++)
            {
                chars.Add(allChars[random.Next(allChars.Length)]);
            }
            
            var shuffled = chars.OrderBy(x => random.Next()).ToArray();
            return new string(shuffled);
        }

        public async Task<IActionResult> Cikis()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }
    }
}