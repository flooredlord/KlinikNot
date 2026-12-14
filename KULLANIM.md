# KlinikNot Lite 1.5 • Windows x64 • Deneysel

1.0–1.4 için uygulamayı kapatın. Mevcut klasörün yedeğini alın. Güncelleme ZIP'indeki dosyaları KlinikNot.exe yanına çıkarıp aynı adlı dosyaları değiştirin. Modelleri koruyun. İlk kullanım için tam paketi çıkarın. Uygulama kendi klasörünü kullanır. Sabit bir sürücü harfi gerekmez. Güvenlik politikası engellerse kurum BT birimine danışın.

## Taşınabilir kullanım

- USB için ZIP içeriğini tamamen çıkarın. Mevcut kurulumunuzu güncellediyseniz tüm klasörü taşıyın. Yalnız EXE veya güncelleme dosyaları yeterli değildir. 2 GB boş alan bırakın.
- Hedef bilgisayarda Windows x64 ve kurumun uygulama çalıştırma izni gerekir. USB, mikrofon veya ekran görüntüsü kısıtlarını kurum BT birimiyle görüşün.
- Evde ağı kapatıp USB içindeki KlinikNot.exe dosyasını açın. Paketi test et düğmesi dört veri dosyasının SHA-256 değerini, yapay tabloyu, örnek metni ve sessiz ses örneğini kontrol eder. Test yazma izni istemez. Gerçek mikrofonu ayrıca örnek bir cümleyle deneyin.
- Düşük hızlı USB'de model yükleme zaman alabilir. Test ve uygulama tamamen kapanmadan USB'yi çıkarmayın. Çıkarırken Windows'un güvenli kaldır seçeneğini kullanın. Çok uzun yollar, ağ klasörleri ve her donanım kombinasyonu doğrulanmadı.
- Program çevrimdışıdır. Paket testi gerçek hasta verisi kullanmaz. Kurum onayı ve klinik doğrulama öncesinde yalnız sentetik örneklerle deneyin.

## Ekranlar

- İlk denemeleri kurgusal verilerle yapın. Her hastadan önce Yeni hasta düğmesine basın. Hasta kimliği otomatik eşleştirilmez.
- Hedef pencere görünür ve öndeyken Ctrl+Shift+E kullanın. Alternatif olarak 3 sn sonra oku ile pencereye geçin. İşlemin bitmesini bekleyin. Kayıt veya işlem sürerken yeni çekim başlamaz.
- 3 çekim açıkken sonraki işlem en fazla üç kez, dört saniye arayla aynı ön pencereyi okur. Aynı hastanın sayfalarında siz kaydırın. Pencere değişikliği çekim anında kontrol edilir. Tarayıcı sekmesi değişimi veya örtüşen pencereler yakalanabilir. Arka planda sürekli dinleme veya izleme yoktur.
- Farklı OCR metinleri oturumda tutulur. Üst listeden eski ekrana dönün. Kaldır yalnız o ekranı kaldırır. Aktarılmış metinler kalır. Yeni hasta ekranlar, adaylar, kaynak ve taslağı temizler. Pano geçmişi, bulut pano, sistem belleği ve hata dökümleri ayrıca yönetilir.
- Ekran sekmesinde ham metni kontrol edin. Hikâyeyi seçip Metni kaynağa ekle ile aktarın. Seçim yoksa tüm metin eklenir. Önizleme 400 karakterle sınırlıdır. İlaç geçmişini ve laboratuvar tablolarını bu yolla aktarmayın.
- Mikrofonu seçip dikteyi başlatın. Durdur ile en fazla beş dakikalık kayıt yerel işlenir. Anamnez kaynağını doğrulayıp Muayene notu oluştur ile tek paragraf hazırlayın. Başlıklara ayır seçeneğinde model kategori seçer. Sonradan yeniden oluşturmak el ile yapılan değişiklikleri ve ekleri silebilir.

## Tetkikler

1. Tetkik adaylarında Genel düğmesi branş listesini açar. Genel yalnız Kre ön seçer. Diğer örnek listeler klinik kılavuz değildir. Kutuları değiştirin veya özel adları virgülle girin. Seçimler uygulama kapanınca sıfırlanır.
2. Tablo başlığı okunmazsa bilinen adlarla başlayan basit satırlar ? ile işaretlenir. Ekran sekmesinde OCR hatasını düzeltip yeniden ayırabilirsiniz. Bu işlem eski adayları korur. Hatalı adayları silin. Elle giriş örneği “Sodyum = 133 mmol/L | 135 - 145”. Sayısal aralık ekranın kendi aralığıdır. Referans uydurulmaz.
3. Tetkikleri seç ile her ekrandan eklenecek satırları işaretleyin. Yalnız etkin ekranın rutin, yıldızlı veya aralık dışı sonuçları ön seçilir. Yıldız aralıkla çelişirse rutin dışındaki satır ön seçilmez. ? satırları elle seçilir. Tarih otomatik eklenmez. Birim, zaman, hasta ve eksik/tekrar satırları doğrulayın. Okunmayan satırlar ve nitel sonuçlar atlanabilir.

## Düzenli ilaçlar

İlaçları seç düğmesi tüm oturum ekranlarını ve anamnez kaynağını yerel tarar. Adaylar başlangıçta işaretsizdir. Kaynak satırını denetleyin. Eski, bırakılmış veya yalnız reçete edilmiş ilaçları işaretlemeyin. Aynı hastada güncel kullanımı, formu ve ürün gücünü teyit edin. Aynı marka için çelişen seçimler engellenir. Gerekirse eklemeden sonra metni düzenleyin. Kaynak dikte korunur, tekrarları kontrol edin.

- Kaynak [TİTCK Ruhsatlı Ürünler Listesi](https://www.titck.gov.tr/dinamikmodul/85), [11.12.2026 tablosu](https://titck.gov.tr/storage/Archive/2026/dynamicModulesAttachment/RuhsatlBeeriTbbirnlerListesi11.12.2026_64997c6d-828b-4cd4-ba97-577230613edf.xlsx). İlk sayfada askı kodu 0 olan A10A, A10B, C02, C03, C07, C08, C09, C10 ve B01AC öneklerinden türetilen 1006 ad, içerik ve ATC kaydı. Ruhsat, piyasada bulunma veya güncel kullanım kanıtı değildir. Katalog çevrimdışı ve tarihlidir. Kendiliğinden güncellenmez.
- Yalnız eşleşen ticari isimler taranır. Bazı içerikler kaynaktaki dilde kalır. Coveram ve Lipanthyl için ortak etken adları gösterilir. Koveram ve Koraspin dikte yazımları soru işaretli önerilerdir. Tüm marka varyantlarını, dozları veya kullanım sıklığını doğrulayan sistem değildir. Marka sonrasındaki açık rakamlı mg/miligram gücü alınır. Konsantrasyonlar ve insülin üniteleri mg'a çevrilmez.
- Kopyalamadan önce hekim kontrolü gerekir. Gerçek Octomed ve e-Nabız doğruluğu ölçülmedi. Hasta bilgilerini GitHub'a yüklemeyin.

## Derleme

.NET 10 SDK ile dotnet run --project Tests ve dotnet publish -c Release -r win-x64 --self-contained -o ../Lite çalıştırın. bash models.sh ../Lite modelleri indirir. GitHub iş akışı SHA256SUMS ile dosyaları kontrol eder, VC++ bağımlılıklarını alır ve sentetik Windows testi çalıştırır. Kataloğu yeniden üretmek için Python, openpyxl ve tools/catalogue.py kullanın. Yeni sürüm için dosya şeması, tarih ve özet değeri doğrulanmalıdır. Dağıtım öncesinde kurum izinleri ve lisansları kontrol edin.
