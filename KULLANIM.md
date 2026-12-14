# KlinikNot Lite · Windows x64 deneysel sürüm

ZIP'i tamamen çıkarıp KlinikNot.exe'yi çalıştırın. Modeller ve DLL'ler yanındaki klasörlerde kalmalı. Microsoft SmartScreen veya kurum güvenlik politikası engellerse BT'ye başvurun. İlk testte ağ bağlantısını kapatın. Yalnızca sentetik veriler kullanın.

1. Bir metin düzenleyicide örnek bir hikaye açın. Pencereyi tamamen görünür tutun. Ctrl+Shift+E veya KlinikNot'taki 3 saniyelik zamanlayıcı ile yakalayın. Bu işlem o anda öndeki pencerenin ekran koordinatlarını okur. Octomed kimliğini doğrulamaz. Üstteki başka pencereler de görüntüye girebilir. Arkada sürekli izleme yoktur.
2. Ekran sekmesinde OCR çıktısını kontrol edip düzeltin. Ekranı kaynağa ekle düğmesi varsayılan olarak tüm metni ekler. Seçim varsa yalnız seçilen metin eklenir. Yeni yakalama ekran ve tetkik adaylarını değiştirir. Kaynak ve taslak korunur.
3. Dikte başlat ile sentetik bir örnek söyleyin. Durdur ile yerel çözümlemeyi başlatın. Tek kayıt en fazla beş dakikadır. Canlı transkripsiyon ve konuşmacı ayrımı yoktur.
4. Anamnez kaynağını gözden geçirip Kaynağı düzenle'ye basın. Uzun metinlerde kaynağı kısaltın. Model bilgi uydurabilir, atlayabilir veya olumsuzlukları değiştirebilir.
5. Laboratuvar tablosunu başlıkları görünürken yakalayın. Test/Tetkik/Parametre/Analiz, Sonuç ve Referans başlıkları aranır. Tek sözcüklü test ve sayısal değerler için adaylar üretilir. Birim ve tarih otomatik eklenmez. Bunları ve eksik satırları elle tamamlayın. Tetkikleri taslak oluşturduktan sonra ekleyin. Yeniden özetleme taslağın yerine geçer.
6. Yeni hasta alanları temizler. Önceki hastaya ait metinleri karıştırmamak için her seferinde kullanın. Pano geçmişi, bulut pano eşitlemesi, işletim sistemi belleği ve hata dökümleri ayrıca yönetilir. Güvenli bellek silme veya kimlik maskeleme garantisi yoktur.

## Derleme

.NET 10 SDK ile proje dizininde aşağıdaki komutları çalıştırın. Model hazırlığı Bash ve curl ile internet gerektirir.

    dotnet run --project Tests
    dotnet publish -c Release -r win-x64 --self-contained -o ../Lite
    bash models.sh ../Lite

Yeniden derlemede Visual C++ x64 2015–2022 çalışma zamanı veya lisanslı uygulama içi DLL dağıtımı gerekir. Hazır pakette ilgili DLL'ler yer alır. Kurumsal dağıtımdan önce lisansları, işlemci uyumluluğunu ve kurum izinlerini doğrulayın.

OCR Tesseract 5 ve tessdata_fast, dikte Whisper.net ve Whisper Base, metin düzenleme LLamaSharp ve Unsloth Qwen3-1.7B Q4_K_M kullanır. Model kaynakları models.sh içinde. GitHub'a hasta verisi veya gerçek ekran görüntüsü yüklemeyin.
