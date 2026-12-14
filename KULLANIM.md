# KlinikNot Lite · 1.2 · Windows x64 deneysel sürüm

1.0 ve 1.1 kullanıcıları önce uygulamayı kapatıp mevcut klasörü yedekleyebilir ve Guncelleme ZIP içeriğini KlinikNot.exe yanına, aynı adlı dosyaları değiştirerek çıkarabilir. Modelleri koruyun. İlk kullanımda tam paket gerekir. Kısa bir yol önerilir (C:\KlinikNot).

Tam ZIP'i tamamen çıkarıp KlinikNot.exe'yi çalıştırın. Modeller ve DLL'ler yanındaki klasörlerde kalmalı. Microsoft SmartScreen veya kurum güvenlik politikası engellerse BT'ye başvurun. İlk testte ağ bağlantısını kapatın. Yalnızca sentetik veriler kullanın.

1. Bir metin düzenleyicide örnek bir hikaye açın. Pencereyi tamamen görünür tutun. Ctrl+Shift+E veya KlinikNot'taki 3 saniyelik zamanlayıcı ile yakalayın. Bu işlem o anda öndeki pencerenin ekran koordinatlarını okur. Octomed kimliğini doğrulamaz. Üstteki başka pencereler de görüntüye girebilir. Arkada sürekli izleme yoktur.
2. Ekran sekmesinde OCR çıktısını kontrol edip düzeltin. Metni kaynağa ekle düğmesi onayla metni ekler. Önizleme 400 karakterle sınırlı olduğu için önce Ekran sekmesinde tamamını doğrulayın. Seçim varsa yalnız seçilen metin eklenir. Yeni yakalama ekran ve tetkik adaylarını değiştirir. Kaynak ve taslak korunur.
3. Mikrofonu seçin. Dikte başlat ile sentetik bir örnek söyleyin. Seviye çubuğu konuşmayla hareket etmeli. Durdur ile yerel çözümlemeyi başlatın. Tek kayıt en fazla beş dakikadır. Canlı transkripsiyon ve konuşmacı ayrımı yoktur.
4. Anamnez kaynağını gözden geçirip Muayene notu oluştur düğmesine basın. Varsayılan çıktı başlıksız tek paragraftır. Bu mod Qwen çalıştırmaz. Başlıklara ayır seçeneğinde yerel model devreye girer. Uzun metinlerde kaynağı kısaltın. Model yalnız kategori kodu seçer. Taslak kaynak cümlelerini sınırlı yazım düzeltmeleriyle korur. Kodlar geçersizse tek Anamnez başlığı kullanılır. Başlıklar, dikte, OCR ve düzeltmeler hatalı olabilir. İlaç adlarını doğrulayın.
5. Laboratuvar tablosunu başlıkları görünürken yakalayın. Tetkik adı, Sonuç ve Birim sütunları yeterlidir. Referans sütunu varsa ayrılır. Sonucu Bekleyenler başlığı algılandığında okuma durur. Renk ve görünüm için tek kelimelik sonuçlar da alınabilir. Bazı birimler alınır. Tarih otomatik eklenmez. Bunları ve eksik satırları elle tamamlayın. Tetkikleri taslak oluşturduktan sonra aynı hastaya ait olduklarını kontrol ederek ekleyin. Sonuçlar aynı paragrafın sonuna eklenir. Hasta eşleştirmesi otomatik değildir. Yeniden özetleme taslağın yerine geçer.
6. Yeni hasta alanları temizler. Önceki hastaya ait metinleri karıştırmamak için her seferinde kullanın. Pano geçmişi, bulut pano eşitlemesi, işletim sistemi belleği ve hata dökümleri ayrıca yönetilir. Güvenli bellek silme veya kimlik maskeleme garantisi yoktur.

## Derleme

.NET 10 SDK ile proje dizininde aşağıdaki komutları çalıştırın. Model hazırlığı Bash ve curl ile internet gerektirir.

    dotnet run --project Tests
    dotnet publish -c Release -r win-x64 --self-contained -o ../Lite
    bash models.sh ../Lite

Yeniden derlemede Visual C++ x64 2015–2022 çalışma zamanı veya lisanslı uygulama içi DLL dağıtımı gerekir. Hazır pakette ilgili DLL'ler yer alır. Kurumsal dağıtımdan önce lisansları, işlemci uyumluluğunu ve kurum izinlerini doğrulayın.

OCR Tesseract 5 ve tessdata_fast, dikte Whisper.net ve Whisper Base, metin düzenleme LLamaSharp ve Unsloth Qwen3-1.7B Q4_K_M kullanır. Model kaynakları models.sh içinde. GitHub'a hasta verisi veya gerçek ekran görüntüsü yüklemeyin.
