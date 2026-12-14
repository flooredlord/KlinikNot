using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Windows;

namespace Lite;

static class Portable
{
    // The manifest travels inside the application. No model cache or temporary copies.
    internal static int Verify()
    {
        using var reader=new StreamReader(typeof(Portable).Assembly.GetManifestResourceStream("SHA256SUMS")!);
        int count=0;
        while(reader.ReadLine() is string line)
        {
            if(string.IsNullOrWhiteSpace(line)) continue;
            var pair=line.Split(' ',2,StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries);
            using var file=File.OpenRead(pair[1]);
            if(!CryptographicOperations.FixedTimeEquals(Convert.FromHexString(pair[0]),SHA256.HashData(file)))
                return 10+count;
            count++;
        }
        return count==4 ? 0 : 14;
    }

    internal static string Describe(int code) => code switch
    {
        0 => "Paket testi geçti. Model dosyaları, örnek tablo, ilaç listesi, Qwen ve Whisper çalıştı. Mikrofon ayrıca denenmeli.",
        1 => "Arayüz veya ekran geçmişi testi başarısız.",
        2 => "OCR testi başarısız. tessdata ve x64 klasörlerini kontrol edin.",
        3 => "Qwen testi başarısız. Bellek ve işlemci uyumluluğunu kontrol edin.",
        4 => "Whisper testi başarısız. Ses motoru veya işlemci uyumluluğunu kontrol edin.",
        5 => "İlaç kataloğu okunamadı.",
        10 => "models/base.bin eksik veya bozuk.",
        11 => "models/qwen.gguf eksik veya bozuk.",
        12 or 13 => "tessdata klasöründeki dil dosyalarını yeniden kopyalayın.",
        14 => "Model veya dil dosyaları okunamadı. Tam paket klasörünü kontrol edin.",
        15 => "Uygulama klasörüne erişilemiyor.",
        _ => $"Test tamamlanamadı ({code}). Tam paketi ve Windows x64 uyumluluğunu kontrol edin."
    };
}

public partial class Main
{
    void TestPackage(object sender,RoutedEventArgs e)
    {
        if(mic!=null) { Status.Text="Önce dikteyi durdurun."; return; }
        Run(async ()=>{
            Status.Text="Paket ve modeller kontrol ediliyor. USB belleği çıkarmayın…";
            try
            {
                using var child=Process.Start(new ProcessStartInfo(Environment.ProcessPath!,"--self-test")
                {
                    WorkingDirectory=AppContext.BaseDirectory,
                    UseShellExecute=false
                })!;
                await child.WaitForExitAsync();
                Status.Text=Portable.Describe(child.ExitCode);
            }
            catch(Exception ex) {Status.Text="Paket testi başlatılamadı. "+ex.GetType().Name;}
        });
    }
}
