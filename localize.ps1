$viewsDir = "c:\Users\PC\source\repos\atacngz\LogAI\LogAI\Views"
$trResx = "c:\Users\PC\source\repos\atacngz\LogAI\LogAI\Resources\SharedResource.tr.resx"
$enResx = "c:\Users\PC\source\repos\atacngz\LogAI\LogAI\Resources\SharedResource.en.resx"

$translations = @(
    @{ Tr = "Ana Sayfa"; Key = "Home"; En = "Home" },
    @{ Tr = "Hakkımızda"; Key = "AboutUs"; En = "About Us" },
    @{ Tr = "İletişim"; Key = "Contact"; En = "Contact" },
    @{ Tr = "Giriş Yap"; Key = "Login"; En = "Log In" },
    @{ Tr = "Kayıt Ol"; Key = "Register"; En = "Sign Up" },
    @{ Tr = "Admin Panel"; Key = "AdminPanel"; En = "Admin Panel" },
    @{ Tr = "Firma Panel"; Key = "CompanyPanel"; En = "Company Panel" },
    @{ Tr = "Taleplerim"; Key = "MyRequests"; En = "My Requests" },
    @{ Tr = "Profilim"; Key = "MyProfile"; En = "My Profile" },
    @{ Tr = "Çıkış Yap"; Key = "Logout"; En = "Log Out" },
    @{ Tr = "Hesap Bilgilerim"; Key = "MyAccount"; En = "My Account" },

    @{ Tr = "LogAI'nin"; Key = "LogAINin"; En = "LogAI's" },
    @{ Tr = "Dijital İkizi"; Key = "DigitalTwin"; En = "Digital Twin" },
    @{ Tr = "Bu site LogAI şirketinin tamamen yapay zeka ile dönüştürülmüş dijital versiyonudur. Kurumsal hafızamız, süreçlerimiz ve uzmanlığımız güvenle işlenir; müşterilerimiz ekibimizin en iyi haliyle 7/24 konuşur, teklif alır ve çözüme ulaşır."; Key = "HomeDesc"; En = "This site is the fully AI-transformed digital version of LogAI. Our corporate memory, processes, and expertise are securely processed; our customers speak with the best version of our team 24/7, get quotes, and reach solutions." },
    @{ Tr = "Giriş Yaparak Sohbete Başla"; Key = "LoginToChat"; En = "Log in to Start Chatting" },
    @{ Tr = "Giriş Yaparak Talep Gönder"; Key = "LoginToRequest"; En = "Log in to Send Request" },
    @{ Tr = "Akıllı Gönderi İçin"; Key = "ForSmartShipping"; En = "For Smart Shipping" },
    @{ Tr = "İhtiyacınız Olan Her Şey"; Key = "EverythingYouNeed"; En = "Everything You Need" },
    @{ Tr = "Gelişmiş yapay zeka teknolojisi, onlarca yıllık lojistik deneyimiyle buluşuyor."; Key = "SmartShippingDesc"; En = "Advanced AI technology meets decades of logistics experience." },
    @{ Tr = "Anlık Gönderi Teklifleri"; Key = "Feature1Title"; En = "Instant Shipping Quotes" },
    @{ Tr = "Türkiye'den uluslararası gönderiler için anında optimum fiyatlandırma ve rota hesaplaması."; Key = "Feature1Desc2"; En = "Instant optimal pricing and route calculation for international shipments from Turkey." },
    @{ Tr = "Küresel Kapsama"; Key = "Feature2Title"; En = "Global Coverage" },
    @{ Tr = "Bölge bazlı algoritmalar ile dünyanın her ülkesine, en avantajlı taşıma modlarıyla gönderim."; Key = "Feature2Desc2"; En = "Shipping to every country in the world with the most advantageous transport modes using region-based algorithms." },
    @{ Tr = "Akıllı Hesaplamalar"; Key = "Feature3Title2"; En = "Smart Calculations" },
    @{ Tr = "Otomatik hacimsel ağırlık hesaplaması ve anlık döviz kurlarıyla entegre fiyatlandırma."; Key = "Feature3Desc2"; En = "Automatic volumetric weight calculation and integrated pricing with live exchange rates." },
    @{ Tr = "Uygunluk Kontrolü"; Key = "Feature4Title"; En = "Compliance Check" },
    @{ Tr = "Gönderilecek ürünlerin gümrük kurallarına ve tehlikeli madde yönetmeliklerine otomatik uygunluk denetimi."; Key = "Feature4Desc"; En = "Automatic compliance check of shipped products with customs rules and dangerous goods regulations." },
    @{ Tr = "Yapay Zeka Destekli Ekip"; Key = "Feature5Title"; En = "AI-Powered Team" },
    @{ Tr = "7/24 hizmet veren akıllı asistanımız ile tüm sorularınıza anında yanıt alın."; Key = "Feature5Desc"; En = "Get instant answers to all your questions with our 24/7 smart assistant." },
    @{ Tr = "10+ Yıllık Deneyim"; Key = "Feature6Title"; En = "10+ Years of Experience" },
    @{ Tr = "Fiziksel dünyadaki lojistik uzmanlığımızın, dijital zeka ile harmanlanmış hali."; Key = "Feature6Desc"; En = "Our logistics expertise in the physical world, blended with digital intelligence." },
    @{ Tr = "Neden LogAI?"; Key = "WhyLogAI"; En = "Why LogAI?" },
    @{ Tr = "Yenilikçi"; Key = "Innovative"; En = "Innovative" },
    @{ Tr = "Geleneksel lojistik süreçlerini yapay zeka ile dönüştürerek sektörde fark yaratıyoruz."; Key = "InnovativeDesc"; En = "We make a difference in the sector by transforming traditional logistics processes with artificial intelligence." },
    @{ Tr = "Hızlı"; Key = "Fast"; En = "Fast" },
    @{ Tr = "Saniyeler içinde fiyat teklifi alın, operasyonel bekleme sürelerini sıfıra indirin."; Key = "FastDesc"; En = "Get a price quote in seconds, reduce operational waiting times to zero." },
    @{ Tr = "Güvenilir"; Key = "Reliable"; En = "Reliable" },
    @{ Tr = "Yılların getirdiği sektör tecrübesini, hatasız çalışan yapay zeka algoritmalarıyla birleştiriyoruz."; Key = "ReliableDesc"; En = "We combine years of industry experience with flawlessly working AI algorithms." },
    @{ Tr = "Tüm hakları saklıdır."; Key = "AllRightsReserved"; En = "All rights reserved." },

    @{ Tr = "Dashboard & Fiyat Yönetimi"; Key = "DashboardPriceManagement"; En = "Dashboard & Price Management" },
    @{ Tr = "Toplam Talep Sayısı"; Key = "TotalRequestsCount"; En = "Total Requests Count" },
    @{ Tr = "Bekleyen Onaylar"; Key = "PendingApprovals"; En = "Pending Approvals" },
    @{ Tr = "Tamamlanan Teslimatlar"; Key = "CompletedDeliveries"; En = "Completed Deliveries" },
    @{ Tr = "Tahmini Aylık Ciro"; Key = "EstimatedMonthlyRevenue"; En = "Estimated Monthly Revenue" },
    @{ Tr = "Yeni Fiyat Ekle"; Key = "AddNewPrice"; En = "Add New Price" },
    @{ Tr = "Excel'e Aktar"; Key = "ExportToExcel"; En = "Export to Excel" },
    @{ Tr = "PDF Oluştur"; Key = "ExportToPDF"; En = "Export to PDF" },
    @{ Tr = "Çıkış Yeri"; Key = "Origin"; En = "Origin" },
    @{ Tr = "Varış Yeri"; Key = "Destination"; En = "Destination" },
    @{ Tr = "Taşıma Tipi"; Key = "TransportType"; En = "Transport Type" },
    @{ Tr = "Min. Ağırlık (kg)"; Key = "MinWeightKg"; En = "Min. Weight (kg)" },
    @{ Tr = "Maks. Ağırlık (kg)"; Key = "MaxWeightKg"; En = "Max. Weight (kg)" },
    @{ Tr = "Fiyat (₺)"; Key = "PriceTRY"; En = "Price (₺)" },
    @{ Tr = "İşlemler"; Key = "Actions"; En = "Actions" },
    @{ Tr = "Düzenle"; Key = "Edit"; En = "Edit" },
    @{ Tr = "Detaylar"; Key = "Details"; En = "Details" },
    @{ Tr = "Sil"; Key = "Delete"; En = "Delete" },
    @{ Tr = "Fiyat bulunamadı."; Key = "NoPriceFound"; En = "No price found." },
    
    @{ Tr = "Taleplerim (Müşteri Paneli)"; Key = "MyRequestsCustomer"; En = "My Requests (Customer Panel)" },
    @{ Tr = "LogAI'ye gönderdiğiniz lojistik talepleri ve mevcut durumları."; Key = "SentRequestsDesc"; En = "Logistics requests you sent to LogAI and their current statuses." },
    @{ Tr = "Talep ID"; Key = "RequestID"; En = "Request ID" },
    @{ Tr = "Yük Tipi"; Key = "CargoType"; En = "Cargo Type" },
    @{ Tr = "Ağırlık"; Key = "Weight"; En = "Weight" },
    @{ Tr = "Durum"; Key = "Status"; En = "Status" },
    @{ Tr = "Tarih"; Key = "Date"; En = "Date" },
    @{ Tr = "Sohbete Git"; Key = "GoToChat"; En = "Go to Chat" },
    @{ Tr = "Henüz gönderilmiş bir talebiniz bulunmamaktadır."; Key = "NoSentRequests"; En = "You have no sent requests yet." },

    @{ Tr = "Firma Paneli - Gelen Talepler"; Key = "CompanyPanelRequests"; En = "Company Panel - Received Requests" },
    @{ Tr = "Müşteriler tarafından LogAI asistanı üzerinden gönderilen tüm talepler."; Key = "ReceivedRequestsDesc"; En = "All requests sent by customers via LogAI assistant." },
    @{ Tr = "Gelen"; Key = "Received"; En = "Received" },
    @{ Tr = "Teklif İletildi"; Key = "QuoteSent"; En = "Quote Sent" },
    @{ Tr = "Müşteri İncelemesinde"; Key = "UnderCustomerReview"; En = "Under Customer Review" },
    @{ Tr = "Onaylandı"; Key = "Approved"; En = "Approved" },
    @{ Tr = "Reddedildi"; Key = "Rejected"; En = "Rejected" },
    @{ Tr = "Müşteri"; Key = "Customer"; En = "Customer" },
    @{ Tr = "İletişim"; Key = "ContactText"; En = "Contact" },

    @{ Tr = "Hoş Geldiniz"; Key = "Welcome"; En = "Welcome" },
    @{ Tr = "Email adresiniz"; Key = "YourEmail"; En = "Your email address" },
    @{ Tr = "Şifreniz"; Key = "YourPassword"; En = "Your password" },
    @{ Tr = "Beni Hatırla"; Key = "RememberMe"; En = "Remember Me" },
    @{ Tr = "Hesabınız yok mu?"; Key = "DontHaveAccount"; En = "Don't have an account?" },
    @{ Tr = "Şifrenizi mi unuttunuz?"; Key = "ForgotYourPassword"; En = "Forgot your password?" },

    @{ Tr = "Yeni Hesap Oluştur"; Key = "CreateNewAccount"; En = "Create New Account" },
    @{ Tr = "Adınız Soyadınız"; Key = "FullName"; En = "Full Name" },
    @{ Tr = "Ad Soyad"; Key = "FullNamePlaceholder"; En = "Full Name" },
    @{ Tr = "Telefon Numaranız"; Key = "PhoneNumber"; En = "Phone Number" },
    @{ Tr = "Telefon"; Key = "Phone"; En = "Phone" },
    @{ Tr = "Zaten hesabınız var mı?"; Key = "AlreadyHaveAccount"; En = "Already have an account?" },

    @{ Tr = "Profil Bilgileri"; Key = "ProfileInfo"; En = "Profile Information" },
    @{ Tr = "Hesap Ayarlarınız"; Key = "AccountSettings"; En = "Your Account Settings" },
    @{ Tr = "Ad Soyad Güncelle"; Key = "UpdateFullName"; En = "Update Full Name" },
    @{ Tr = "Şifre Güncelle"; Key = "UpdatePassword"; En = "Update Password" },
    @{ Tr = "Şifreyi Güncelle"; Key = "UpdatePasswordBtn"; En = "Update Password" },
    @{ Tr = "Yeni Şifreniz"; Key = "YourNewPassword"; En = "Your New Password" },
    @{ Tr = "Yeni Şifre (Tekrar)"; Key = "YourNewPasswordConfirm"; En = "Your New Password (Confirm)" },
    @{ Tr = "Hesabı Sil"; Key = "DeleteAccount"; En = "Delete Account" },

    @{ Tr = "Bekliyor"; Key = "StatusWaiting"; En = "Waiting" },
    @{ Tr = "Sonuçlandı"; Key = "StatusCompleted"; En = "Completed" },
    @{ Tr = "İptal Edildi"; Key = "StatusCancelled"; En = "Cancelled" }
)

function Update-Resx {
    param ($filePath, $key, $value)
    [xml]$doc = Get-Content $filePath
    $exists = $false
    foreach ($node in $doc.root.data) {
        if ($node.name -eq $key) {
            $node.value = $value
            $exists = $true
            break
        }
    }
    if (-not $exists) {
        $newNode = $doc.CreateElement("data")
        $newNode.SetAttribute("name", $key)
        $newNode.SetAttribute("xml:space", "preserve")
        $valNode = $doc.CreateElement("value")
        $valNode.InnerText = $value
        $newNode.AppendChild($valNode) | Out-Null
        $doc.root.AppendChild($newNode) | Out-Null
    }
    $doc.Save($filePath)
}

foreach ($t in $translations) {
    Update-Resx -filePath $trResx -key $t.Key -value $t.Tr
    Update-Resx -filePath $enResx -key $t.Key -value $t.En
}

$files = Get-ChildItem -Path $viewsDir -Recurse -Filter *.cshtml
$sortedTranslations = $translations | Sort-Object @{Expression={$_.Tr.Length}; Descending=$true}

$count = 0
foreach ($file in $files) {
    $content = Get-Content $file.FullName -Raw -Encoding UTF8
    $orig = $content
    
    foreach ($t in $sortedTranslations) {
        $tr = $t.Tr
        $key = $t.Key
        
        $content = $content.Replace(">$tr<", ">@SharedLocalizer[""$key""]<")
        $content = $content.Replace("placeholder=""$tr""", "placeholder=""@SharedLocalizer[""$key""]""")
        $content = $content.Replace("value=""$tr""", "value=""@SharedLocalizer[""$key""]""")
        $content = $content.Replace("> $tr <", "> @SharedLocalizer[""$key""] <")
        
        # Multiline formatted tags
        $content = $content.Replace(">`r`n                                $tr`r`n                            <", ">`r`n                                @SharedLocalizer[""$key""]`r`n                            <")
        $content = $content.Replace(">`n                                $tr`n                            <", ">`n                                @SharedLocalizer[""$key""]`n                            <")

        if ($tr.Length -gt 15) {
            $content = $content.Replace($tr, "@SharedLocalizer[""$key""]")
        }
    }
    
    if ($content -ne $orig) {
        [IO.File]::WriteAllText($file.FullName, $content, [System.Text.Encoding]::UTF8)
        $count++
    }
}
Write-Host "Modified $count files."
