import os
import re
import xml.etree.ElementTree as ET

VIEWS_DIR = r"c:\Users\PC\source\repos\atacngz\LogAI\LogAI\Views"
TR_RESX = r"c:\Users\PC\source\repos\atacngz\LogAI\LogAI\Resources\SharedResource.tr.resx"
EN_RESX = r"c:\Users\PC\source\repos\atacngz\LogAI\LogAI\Resources\SharedResource.en.resx"

translations = {
    # _Layout.cshtml
    "Ana Sayfa": ("Home", "Home"),
    "Hakkımızda": ("AboutUs", "About Us"),
    "İletişim": ("Contact", "Contact"),
    "Giriş Yap": ("Login", "Log In"),
    "Kayıt Ol": ("Register", "Sign Up"),
    "Admin Panel": ("AdminPanel", "Admin Panel"),
    "Firma Panel": ("CompanyPanel", "Company Panel"),
    "Taleplerim": ("MyRequests", "My Requests"),
    "Profilim": ("MyProfile", "My Profile"),
    "Çıkış Yap": ("Logout", "Log Out"),
    "Hesap Bilgilerim": ("MyAccount", "My Account"),

    # Home/Index.cshtml
    "LogAI'nin": ("LogAINin", "LogAI's"),
    "Dijital İkizi": ("DigitalTwin", "Digital Twin"),
    "Bu site LogAI şirketinin tamamen yapay zeka ile dönüştürülmüş dijital versiyonudur. Kurumsal hafızamız, süreçlerimiz ve uzmanlığımız güvenle işlenir; müşterilerimiz ekibimizin en iyi haliyle 7/24 konuşur, teklif alır ve çözüme ulaşır.": ("HomeDesc", "This site is the fully AI-transformed digital version of LogAI. Our corporate memory, processes, and expertise are securely processed; our customers speak with the best version of our team 24/7, get quotes, and reach solutions."),
    "Giriş Yaparak Sohbete Başla": ("LoginToChat", "Log in to Start Chatting"),
    "Giriş Yaparak Talep Gönder": ("LoginToRequest", "Log in to Send Request"),
    "Akıllı Gönderi İçin": ("ForSmartShipping", "For Smart Shipping"),
    "İhtiyacınız Olan Her Şey": ("EverythingYouNeed", "Everything You Need"),
    "Gelişmiş yapay zeka teknolojisi, onlarca yıllık lojistik deneyimiyle buluşuyor.": ("SmartShippingDesc", "Advanced AI technology meets decades of logistics experience."),
    "Anlık Gönderi Teklifleri": ("Feature1Title", "Instant Shipping Quotes"),
    "Türkiye'den uluslararası gönderiler için anında optimum fiyatlandırma ve rota hesaplaması.": ("Feature1Desc2", "Instant optimal pricing and route calculation for international shipments from Turkey."),
    "Küresel Kapsama": ("Feature2Title", "Global Coverage"),
    "Bölge bazlı algoritmalar ile dünyanın her ülkesine, en avantajlı taşıma modlarıyla gönderim.": ("Feature2Desc2", "Shipping to every country in the world with the most advantageous transport modes using region-based algorithms."),
    "Akıllı Hesaplamalar": ("Feature3Title2", "Smart Calculations"),
    "Otomatik hacimsel ağırlık hesaplaması ve anlık döviz kurlarıyla entegre fiyatlandırma.": ("Feature3Desc2", "Automatic volumetric weight calculation and integrated pricing with live exchange rates."),
    "Uygunluk Kontrolü": ("Feature4Title", "Compliance Check"),
    "Gönderilecek ürünlerin gümrük kurallarına ve tehlikeli madde yönetmeliklerine otomatik uygunluk denetimi.": ("Feature4Desc", "Automatic compliance check of shipped products with customs rules and dangerous goods regulations."),
    "Yapay Zeka Destekli Ekip": ("Feature5Title", "AI-Powered Team"),
    "7/24 hizmet veren akıllı asistanımız ile tüm sorularınıza anında yanıt alın.": ("Feature5Desc", "Get instant answers to all your questions with our 24/7 smart assistant."),
    "10+ Yıllık Deneyim": ("Feature6Title", "10+ Years of Experience"),
    "Fiziksel dünyadaki lojistik uzmanlığımızın, dijital zeka ile harmanlanmış hali.": ("Feature6Desc", "Our logistics expertise in the physical world, blended with digital intelligence."),
    "Neden LogAI?": ("WhyLogAI", "Why LogAI?"),
    "Yenilikçi": ("Innovative", "Innovative"),
    "Geleneksel lojistik süreçlerini yapay zeka ile dönüştürerek sektörde fark yaratıyoruz.": ("InnovativeDesc", "We make a difference in the sector by transforming traditional logistics processes with artificial intelligence."),
    "Hızlı": ("Fast", "Fast"),
    "Saniyeler içinde fiyat teklifi alın, operasyonel bekleme sürelerini sıfıra indirin.": ("FastDesc", "Get a price quote in seconds, reduce operational waiting times to zero."),
    "Güvenilir": ("Reliable", "Reliable"),
    "Yılların getirdiği sektör tecrübesini, hatasız çalışan yapay zeka algoritmalarıyla birleştiriyoruz.": ("ReliableDesc", "We combine years of industry experience with flawlessly working AI algorithms."),
    "Tüm hakları saklıdır.": ("AllRightsReserved", "All rights reserved."),

    # Fiyat/Index (Dashboard)
    "Dashboard & Fiyat Yönetimi": ("DashboardPriceManagement", "Dashboard & Price Management"),
    "Toplam Talep Sayısı": ("TotalRequestsCount", "Total Requests Count"),
    "Bekleyen Onaylar": ("PendingApprovals", "Pending Approvals"),
    "Tamamlanan Teslimatlar": ("CompletedDeliveries", "Completed Deliveries"),
    "Tahmini Aylık Ciro": ("EstimatedMonthlyRevenue", "Estimated Monthly Revenue"),
    "Yeni Fiyat Ekle": ("AddNewPrice", "Add New Price"),
    "Excel'e Aktar": ("ExportToExcel", "Export to Excel"),
    "PDF Oluştur": ("ExportToPDF", "Export to PDF"),
    "Çıkış Yeri": ("Origin", "Origin"),
    "Varış Yeri": ("Destination", "Destination"),
    "Taşıma Tipi": ("TransportType", "Transport Type"),
    "Min. Ağırlık (kg)": ("MinWeightKg", "Min. Weight (kg)"),
    "Maks. Ağırlık (kg)": ("MaxWeightKg", "Max. Weight (kg)"),
    "Fiyat (₺)": ("PriceTRY", "Price (₺)"),
    "İşlemler": ("Actions", "Actions"),
    "Düzenle": ("Edit", "Edit"),
    "Detaylar": ("Details", "Details"),
    "Sil": ("Delete", "Delete"),
    "Fiyat bulunamadı.": ("NoPriceFound", "No price found."),
    
    # MusteriTalep/GonderilenTalepler
    "Taleplerim (Müşteri Paneli)": ("MyRequestsCustomer", "My Requests (Customer Panel)"),
    "LogAI'ye gönderdiğiniz lojistik talepleri ve mevcut durumları.": ("SentRequestsDesc", "Logistics requests you sent to LogAI and their current statuses."),
    "Talep ID": ("RequestID", "Request ID"),
    "Yük Tipi": ("CargoType", "Cargo Type"),
    "Ağırlık": ("Weight", "Weight"),
    "Durum": ("Status", "Status"),
    "Tarih": ("Date", "Date"),
    "Sohbete Git": ("GoToChat", "Go to Chat"),
    "Henüz gönderilmiş bir talebiniz bulunmamaktadır.": ("NoSentRequests", "You have no sent requests yet."),

    # Firma/Index
    "Firma Paneli - Gelen Talepler": ("CompanyPanelRequests", "Company Panel - Received Requests"),
    "Müşteriler tarafından LogAI asistanı üzerinden gönderilen tüm talepler.": ("ReceivedRequestsDesc", "All requests sent by customers via LogAI assistant."),
    "Gelen": ("Received", "Received"),
    "Teklif İletildi": ("QuoteSent", "Quote Sent"),
    "Müşteri İncelemesinde": ("UnderCustomerReview", "Under Customer Review"),
    "Onaylandı": ("Approved", "Approved"),
    "Reddedildi": ("Rejected", "Rejected"),
    "Müşteri": ("Customer", "Customer"),
    "İletişim": ("ContactText", "Contact"),

    # Admin/Giris
    "Hoş Geldiniz": ("Welcome", "Welcome"),
    "Email adresiniz": ("YourEmail", "Your email address"),
    "Şifreniz": ("YourPassword", "Your password"),
    "Beni Hatırla": ("RememberMe", "Remember Me"),
    "Hesabınız yok mu?": ("DontHaveAccount", "Don't have an account?"),
    "Şifrenizi mi unuttunuz?": ("ForgotYourPassword", "Forgot your password?"),

    # Admin/KayitOl
    "Yeni Hesap Oluştur": ("CreateNewAccount", "Create New Account"),
    "Adınız Soyadınız": ("FullName", "Full Name"),
    "Ad Soyad": ("FullNamePlaceholder", "Full Name"),
    "Telefon Numaranız": ("PhoneNumber", "Phone Number"),
    "Telefon": ("Phone", "Phone"),
    "Zaten hesabınız var mı?": ("AlreadyHaveAccount", "Already have an account?"),

    # Admin/Profil
    "Profil Bilgileri": ("ProfileInfo", "Profile Information"),
    "Hesap Ayarlarınız": ("AccountSettings", "Your Account Settings"),
    "Ad Soyad Güncelle": ("UpdateFullName", "Update Full Name"),
    "Şifre Güncelle": ("UpdatePassword", "Update Password"),
    "Şifreyi Güncelle": ("UpdatePasswordBtn", "Update Password"),
    "Yeni Şifreniz": ("YourNewPassword", "Your New Password"),
    "Yeni Şifre (Tekrar)": ("YourNewPasswordConfirm", "Your New Password (Confirm)"),
    "Hesabı Sil": ("DeleteAccount", "Delete Account"),

    # Shared text bits
    "Bekliyor": ("StatusWaiting", "Waiting"),
    "Sonuçlandı": ("StatusCompleted", "Completed"),
    "İptal Edildi": ("StatusCancelled", "Cancelled"),
}

def update_resx(file_path, key, value):
    tree = ET.parse(file_path)
    root = tree.getroot()
    
    # Check if key already exists
    for data in root.findall('data'):
        if data.get('name') == key:
            # Update existing
            data.find('value').text = value
            tree.write(file_path, encoding="utf-8", xml_declaration=True)
            return

    # Add new
    data = ET.SubElement(root, 'data')
    data.set('name', key)
    data.set('xml:space', 'preserve')
    val = ET.SubElement(data, 'value')
    val.text = value
    tree.write(file_path, encoding="utf-8", xml_declaration=True)

# Append to resx
for tr_text, (key, en_text) in translations.items():
    update_resx(TR_RESX, key, tr_text)
    update_resx(EN_RESX, key, en_text)

# Replace in views
count_files = 0
count_replacements = 0

# Sort translations by length descending to replace longest first (avoid partial match issues)
sorted_translations = sorted(translations.items(), key=lambda x: len(x[0]), reverse=True)

for root_dir, dirs, files in os.walk(VIEWS_DIR):
    for f in files:
        if f.endswith('.cshtml'):
            path = os.path.join(root_dir, f)
            with open(path, 'r', encoding='utf-8') as file:
                content = file.read()
            
            original_content = content
            for tr_text, (key, en_text) in sorted_translations:
                # We want to replace >TEXT< or "TEXT" but it's tricky.
                # Let's replace >TEXT<
                content = content.replace(f">{tr_text}<", f">@SharedLocalizer[\"{key}\"]<")
                # Also replace placeholder="TEXT"
                content = content.replace(f"placeholder=\"{tr_text}\"", f"placeholder=\"@SharedLocalizer[\"{key}\"]\"")
                # Also replace value="TEXT"
                content = content.replace(f"value=\"{tr_text}\"", f"value=\"@SharedLocalizer[\"{key}\"]\"")
                # And just plain TEXT if it's the exact inner HTML, wait, plain text replacement could break things like javascript strings.
                # Let's stick to safe replacements for now:
                # But some texts have spaces around them > TEXT <
                content = content.replace(f"> {tr_text} <", f"> @SharedLocalizer[\"{key}\"] <")
                content = content.replace(f">\n                                {tr_text}\n                            <", f">\n                                @SharedLocalizer[\"{key}\"]\n                            <")

                # Handle specific exact replacements without tags if they are highly specific
                if len(tr_text) > 15:
                    content = content.replace(tr_text, f"@SharedLocalizer[\"{key}\"]")

            if content != original_content:
                with open(path, 'w', encoding='utf-8') as file:
                    file.write(content)
                count_files += 1

print(f"Modified {count_files} files.")
