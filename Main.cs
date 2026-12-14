using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;
using NAudio.Wave;

namespace Lite;
public partial class Main : Window
{
    [STAThread]
    public static void MainEntry()
    {
        Capture.SetProcessDpiAwarenessContext(-4);
        new Application().Run(new Main());
    }

    IntPtr handle;
    WaveInEvent? mic;
    readonly DispatcherTimer limit = new() { Interval=TimeSpan.FromMinutes(5) };

    public Main()
    {
        InitializeComponent();
        LoadDevices();
        SourceInitialized += (_,_) => {
            handle = new WindowInteropHelper(this).Handle;
            HwndSource.FromHwnd(handle).AddHook(Hotkey);
            if (!Capture.RegisterHotKey(handle,1,0x4006,0x45))
                Status.Text="Kısayol meşgul. Zamanlı okumayı kullanın.";
        };
        limit.Tick += (_,_) => Stop();
        Closing += (_,_) => { limit.Stop(); mic?.Dispose(); };
    }

    IntPtr Hotkey(IntPtr h,int msg,IntPtr id,IntPtr data,ref bool handled)
    {
        if (msg == 0x312 && id == 1 && IsEnabled && !reviewing && Panel.IsEnabled && mic == null)
            Run(()=>Scan(false));
        return 0;
    }

    async void Run(Func<Task> job)
    {
        Panel.IsEnabled=false;
        try { await job(); }
        catch (Exception e) {
            Status.Text=Status.Text.StartsWith("Ses yerel") ?
                "Dikte hatası. models/base.bin dosyasını ve klasör yolunu kontrol edin. "+e.GetType().Name :
                "Ekran okuma başarısız. Hedef pencereyi ve tessdata klasörünü kontrol edin. "+e.GetType().Name;
        }
        finally { Panel.IsEnabled=true; }
    }

    void Delay(object s,RoutedEventArgs e) => Run(()=>Scan(true));
    async Task Scan(bool delay)
    {
        if (mic!=null) return;
        if (delay) {
            Status.Text="3 saniye içinde hedef pencereye geçin.";
            await Task.Delay(3000);
        }
        var target=Capture.GetForegroundWindow();
        if (target==handle || target==0) { Status.Text="Önce hedef pencereye geçin."; return; }
        int count=Burst.IsChecked==true ? 3 : 1;
        Burst.IsChecked=false;
        var batch=new List<byte[]>();
        for(int i=0;i<count;i++)
        {
            if (i>0) await Task.Delay(4000);
            if (Capture.GetForegroundWindow()!=target) break;
            Status.Text=$"Çekim {i+1}/{count} · Aynı hastanın sayfasını kaydırabilirsiniz.";
            var bytes=Capture.Read(target);
            if (!batch.Any(b=>b.AsSpan().SequenceEqual(bytes))) batch.Add(bytes);
        }
        bool stopped=Capture.GetForegroundWindow()!=target;
        foreach(var bytes in batch)
        {
            Status.Text="Ekran okunuyor…";
            var result=await Task.Run(()=>Capture.Recognize(bytes));
            if(string.IsNullOrWhiteSpace(result.raw)) { Status.Text="Metin okunamadı. Önceki ekranlar korundu."; continue; }
            KeepPage(result.raw,result.labs);
        }
        if(stopped) Status.Text="Pencere değişti. Seri durdu, alınan ekranları kontrol edin.";
    }

    void Add(object s,RoutedEventArgs e)
    {
        if (Raw.Text.Length==0) { Tabs.SelectedIndex=0; Status.Text="Önce ekranı okuyun."; return; }
        var content = Raw.SelectionLength>0 ? Raw.SelectedText : Raw.Text;
        if (MessageBox.Show("Aşağıdaki metni kontrol edin. Yalnız aynı hastanın hikâyesini ekleyin. Tablo veya yanlış veri varsa iptal edip Ekran sekmesinde metni seçin.\n\n"+content[..Math.Min(content.Length,400)]+(content.Length>400?"…":""), "Anamneze ekle",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)!=MessageBoxResult.Yes) {
            Tabs.SelectedIndex=0; Status.Text="Aktarım iptal edildi. Ekran metnini düzenleyebilirsiniz."; return;
        }
        Source.AppendText("\n"+content.Trim()+"\n");
        Status.Text="Metin kaynağa eklendi. Mevcut dikte korundu.";
        Tabs.SelectedIndex=1;
    }

    void Refresh(object s,RoutedEventArgs e) { if(mic==null) LoadDevices(); }
    void LoadDevices()
    {
        Devices.Items.Clear();
        Devices.Items.Add("Windows varsayılan mikrofonu");
        Devices.SelectedIndex=0;
        try {
            for(int i=0;i<WaveIn.DeviceCount;i++) Devices.Items.Add(WaveIn.GetCapabilities(i).ProductName);
        } catch { Status.Text="Mikrofon listesi alınamadı. Yenile ile tekrar deneyin."; }
    }

    void Record(object s,RoutedEventArgs e)
    {
        if (mic!=null) { Stop(); return; }
        var samples=new List<float>();
        try {
            var device=mic=new WaveInEvent { DeviceNumber=Devices.SelectedIndex-1, WaveFormat=new WaveFormat(16000,16,1) };
            device.DataAvailable += (_,a)=>{
                float peak=0;
                for(int i=0;i+1<a.BytesRecorded;i+=2) {
                    float sample=BitConverter.ToInt16(a.Buffer,i)/32768f;
                    samples.Add(sample);
                    peak=Math.Max(peak,Math.Abs(sample));
                }
                Dispatcher.InvokeAsync(()=>{ if(mic==device) Level.Value=Math.Clamp(100+40*Math.Log10(peak+0.00001),0,100); });
            };
            device.RecordingStopped += (_,a)=>Dispatcher.InvokeAsync(()=>{
                if (mic!=device) return;
                limit.Stop(); mic=null; device.Dispose();
                Mic.Content="Dikte başlat"; Devices.IsEnabled=true; Level.Value=0;
                Run(async ()=>{
                    if (a.Exception!=null) { Status.Text="Mikrofon kaydı kesildi."; return; }
                    if (samples.Count<8000 || !samples.Any(v=>Math.Abs(v)>0.004f)) {
                        Status.Text="Ses çok düşük veya kısa. Mikrofonu seçip seviyeyi kontrol edin."; return;
                    }
                    Status.Text="Ses yerel olarak çözümleniyor…";
                    var text=await Task.Run(()=>Models.Listen(samples.ToArray()));
                    if (string.IsNullOrWhiteSpace(text) || System.Text.RegularExpressions.Regex.IsMatch(text.Trim(), @"^\[[^\]]*\]$")) {
                        Status.Text="Konuşma algılanmadı. Mikrofonu ve ses seviyesini kontrol edin."; return;
                    }
                    Source.AppendText("\n"+text.Trim()+"\n");
                    Tabs.SelectedIndex=1;
                    Status.Text="Dikte metnini kontrol edin.";
                });
            });
            device.StartRecording();
            Devices.IsEnabled=false;
            limit.Start();
            Mic.Content="Durdur";
            Status.Text="● Mikrofon açık · En fazla 5 dakika";
        } catch {
            mic?.Dispose(); mic=null;
            Status.Text="Mikrofon açılamadı.";
        }
    }

    void Stop() { limit.Stop(); mic?.StopRecording(); }
    void Summarize(object s,RoutedEventArgs e)
    {
        if (mic!=null) return;
        var input=Source.Text.Trim();
        if (input.Length==0) { Tabs.SelectedIndex=1; Status.Text="Önce anamnez kaynağı ekleyin."; return; }
        if (Note.Text.Length>0 && MessageBox.Show("Mevcut taslak ve eklenmiş tetkikler değiştirilsin mi?", "Yeni taslak",MessageBoxButton.YesNo)!=MessageBoxResult.Yes) return;
        if (Sections.IsChecked!=true)
        {
            Note.Text=Draft.Paragraph(input);
            Status.Text="Tek paragraf hazır. Hasta bilgilerini ve ilaç adlarını doğrulayın.";
            return;
        }
        Run(async ()=>{
            Status.Text="Yerel model çalışıyor…";
            string result;
            try { result=await Task.Run(()=>Models.Arrange(input)); }
            catch (Exception ex) {
                Note.Text=Draft.Render(Draft.Sentences(input),"");
                Status.Text="Model kullanılamadı. Yalnız yazım düzenlendi. "+ex.GetType().Name;
                return;
            }
            
            Note.Text=result;
            Status.Text="Bölüm, süre ve ilaç adlarını doğrulayın. Şüpheli ilaç adları otomatik değiştirilmez.";
        });
    }

    void Copy(object s,RoutedEventArgs e)
    {
        try { Clipboard.SetText(Note.Text); Status.Text="Windows panosuna kopyalandı. Pano geçmişine dikkat edin."; }
        catch { Status.Text="Pano kullanılamıyor."; }
    }

    void Reset(object s,RoutedEventArgs e)
    {
        if (mic!=null) { Status.Text="Önce dikteyi durdurun."; return; }
        current=-1; History.Items.Clear(); pages.Clear(); serial=0; Burst.IsChecked=false;
        Raw.Clear(); Source.Clear(); Lab.Clear(); Note.Clear();
        Tabs.SelectedIndex=0;
        Status.Text="Alanlar temizlendi. Windows panosu ayrı yönetilir.";
    }
}

static class Startup
{
    [STAThread] static int Main(string[] args)
    {
        bool testing=args.Contains("--self-test");
        // Native libraries receive short ASCII paths relative to the executable.
        try { System.IO.Directory.SetCurrentDirectory(AppContext.BaseDirectory); }
        catch (Exception) {
            if(!testing) MessageBox.Show(Portable.Describe(15));
            return 15;
        }
        if (testing) return SelfTest.Run();
        Lite.Main.MainEntry();
        return 0;
    }
}
