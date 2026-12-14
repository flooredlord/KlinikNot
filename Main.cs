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
        if (msg == 0x312 && id == 1 && Panel.IsEnabled && mic == null)
            Run(()=>Scan(false));
        return 0;
    }

    async void Run(Func<Task> job)
    {
        Panel.IsEnabled=false;
        try { await job(); }
        catch (Exception e) {
            Status.Text="İşlem tamamlanamadı. Pencere, model veya cihazı kontrol edin. "+e.GetType().Name;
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
        Status.Text="Pencere okunuyor…";
        Raw.Clear(); Lab.Clear();
        var bytes=Capture.Read(target);
        var result=await Task.Run(()=>Capture.Recognize(bytes));
        Raw.Text=result.raw;
        Lab.Text=result.labs;
        Tabs.SelectedIndex=0;
        Status.Text=Lab.Text.Length>0 ? "Tetkik adaylarını ekrandan doğrulayın." :
            "Güvenilir tetkik ayrımı yok. Ham metni kontrol edin.";
    }

    void Add(object s,RoutedEventArgs e)
    {
        if (Raw.Text.Length==0) { Status.Text="Önce ekranı okuyun."; return; }
        var content = Raw.SelectionLength>0 ? Raw.SelectedText : Raw.Text;
        if (content.Contains("referans", StringComparison.OrdinalIgnoreCase) || Lab.Text.Length>0 && Raw.SelectionLength==0) {
            Status.Text="Tabloyu Tetkik adayları sekmesinde doğrulayın. Yalnız hikaye metnini kaynağa ekleyin.";
            Tabs.SelectedIndex=2;
            return;
        }
        Source.AppendText(content+"\n");
        Tabs.SelectedIndex=1;
    }

    void Record(object s,RoutedEventArgs e)
    {
        if (mic!=null) { Stop(); return; }
        var samples=new List<float>();
        try {
            var device=mic=new WaveInEvent { WaveFormat=new WaveFormat(16000,16,1) };
            device.DataAvailable += (_,a)=>{
                for(int i=0;i+1<a.BytesRecorded;i+=2)
                    samples.Add(BitConverter.ToInt16(a.Buffer,i)/32768f);
            };
            device.RecordingStopped += (_,a)=>Dispatcher.InvokeAsync(()=>{
                if (mic!=device) return;
                limit.Stop(); mic=null; device.Dispose();
                Mic.Content="Dikte başlat";
                Run(async ()=>{
                    if (a.Exception!=null) throw a.Exception;
                    Status.Text="Ses yerel olarak çözümleniyor…";
                    var text=await Task.Run(()=>Models.Listen(samples.ToArray()));
                    Source.AppendText(text+"\n");
                    Tabs.SelectedIndex=1;
                    Status.Text="Dikte metnini kontrol edin.";
                });
            });
            device.StartRecording();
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
        Run(async ()=>{
            Status.Text="Yerel model çalışıyor…";
            var result=await Task.Run(()=>Models.Arrange(input));
            if (result.Length==0) throw new InvalidOperationException();
            Note.Text=result;
            Status.Text="Taslak hatalı veya eksik olabilir. Kaynakla karşılaştırın.";
        });
    }

    void Append(object s,RoutedEventArgs e)
    {
        Tabs.SelectedIndex=2;
        if (Lab.Text.Length>0 && MessageBox.Show("Hasta, tarih, birimler ve değerleri doğruladınız mı?",
            "Tetkikler",MessageBoxButton.YesNo)==MessageBoxResult.Yes)
            Note.AppendText("\nTETKİKLER\n"+Lab.Text+"\n");
    }

    void Copy(object s,RoutedEventArgs e)
    {
        try { Clipboard.SetText(Note.Text); Status.Text="Windows panosuna kopyalandı. Pano geçmişine dikkat edin."; }
        catch { Status.Text="Pano kullanılamıyor."; }
    }

    void Reset(object s,RoutedEventArgs e)
    {
        if (mic!=null) { Status.Text="Önce dikteyi durdurun."; return; }
        Raw.Clear(); Source.Clear(); Lab.Clear(); Note.Clear();
        Tabs.SelectedIndex=0;
        Status.Text="Alanlar temizlendi. Windows panosu ayrı yönetilir.";
    }
}

static class Startup
{
    [STAThread] static void Main() => Lite.Main.MainEntry();
}
