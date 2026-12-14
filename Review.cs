using System.Windows;
using System.Windows.Controls;

namespace Lite;
public partial class Main
{
    sealed record Page(string Title,string Raw,string Labs);
    readonly List<Page> pages=[];
    int current=-1;
    int serial;
    bool reviewing;
    readonly Dictionary<string,string> presets=new(Clinical.Profiles);
    string profile="Genel";

    void SavePage()
    {
        if(current>=0) pages[current]=pages[current] with {Raw=Raw.Text,Labs=Lab.Text};
    }
    void SwitchPage(object sender,SelectionChangedEventArgs args)
    {
        SavePage();
        current=History.SelectedIndex;
        if(current<0) return;
        Raw.Text=pages[current].Raw;
        Lab.Text=pages[current].Labs;
        Tabs.SelectedIndex=Lab.Text.Length>0 ? 2 : 0;
        Status.Text="Ekran değişti. Tarih ve hastayı kontrol edin.";
    }
    void Forget(object sender,RoutedEventArgs args)
    {
        if(current<0) return;
        int old=current;
        current=-1;
        History.SelectedIndex=-1;
        pages.RemoveAt(old);
        History.Items.RemoveAt(old);
        Raw.Clear(); Lab.Clear();
        if(pages.Count>0) History.SelectedIndex=pages.Count-1;
        Status.Text="Ekran kaldırıldı. Nota aktarılmış metin korunur.";
    }
    internal void TestHistory()
    {
        KeepPage("Kre 1 mg/dL","");
        Lab.Text="Kre = 1 mg/dL";
        KeepPage("CRP 7 mg/L","");
        KeepPage("CRP 7 mg/L","");
        if(pages.Count!=2 || !Lab.Text.StartsWith("? CRP")) throw new InvalidOperationException("Capture");
        History.SelectedIndex=0;
        if(Raw.Text!="Kre 1 mg/dL" || Lab.Text!="Kre = 1 mg/dL") throw new InvalidOperationException("History");
        Source.Text="Deneme";
        Note.Text="Deneme";
        Reset(this,new RoutedEventArgs());
        if(pages.Count!=0 || Raw.Text+Lab.Text+Source.Text+Note.Text!="") throw new InvalidOperationException("Reset");
    }

    void KeepPage(string raw,string labs)
    {
        SavePage();
        int same=pages.FindIndex(p=>p.Raw==raw);
        if(same>=0) { History.SelectedIndex=same; Status.Text="Aynı ekran zaten var."; return; }
        var page=new Page($"Ekran {++serial} · {DateTime.Now:HH:mm:ss}",raw,Clinical.Recover(raw,labs));
        pages.Add(page);
        History.Items.Add(page.Title);
        History.SelectedIndex=pages.Count-1;
        Status.Text=page.Labs.Length>0 ? "Adaylar hazır. ? işaretli satırlar ayrıca onay gerektirir." :
            "Tablo bulunamadı. Ekran metnini düzeltip Yeniden ayır düğmesine basın.";
    }
    void Retry(object sender,RoutedEventArgs args)
    {
        Lab.Text=Clinical.Recover(Raw.Text,Lab.Text);
        Tabs.SelectedIndex=2;
        Status.Text=Lab.Text.Length>0 ? "Mevcut adaylar korundu. ? satırlarını doğrulayın." :
            "Örnek satır biçimi: Glukoz 95 mg/dL. Elle de girebilirsiniz.";
    }

    static CheckBox Tick(string label,bool selected=false) => new() {
        Content=new TextBlock { Text=label,TextWrapping=TextWrapping.Wrap },
        IsChecked=selected, Margin=new Thickness(6),VerticalContentAlignment=VerticalAlignment.Center
    };

    bool Review(string title,string details,StackPanel options,string action)
    {
        var dialog=new Window {Owner=this,Title=title,Width=515,Height=490,
            WindowStartupLocation=WindowStartupLocation.CenterOwner};
        var container=new DockPanel {Margin=new Thickness(16)};
        var message=new TextBlock {Text=details,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(4,4,4,10)};
        var buttons=new WrapPanel();
        var ok=new Button {Content=action,Padding=new Thickness(12,7,12,7)};
        ok.Click+=(_,_)=>dialog.DialogResult=true;
        buttons.Children.Add(ok);
        buttons.Children.Add(new Button { Content="Vazgeç",IsCancel=true,Padding=new Thickness(12,7,12,7) });
        DockPanel.SetDock(message,Dock.Top);
        DockPanel.SetDock(buttons,Dock.Bottom);
        container.Children.Add(message);
        container.Children.Add(buttons);
        container.Children.Add(new ScrollViewer {Content=options, VerticalScrollBarVisibility=ScrollBarVisibility.Auto});
        dialog.Content=container;
        reviewing=true;
        try { return dialog.ShowDialog()==true; }
        finally { reviewing=false; }
    }

    void Configure(object sender,RoutedEventArgs args)
    {
        var options=new StackPanel();
        var branch=new ComboBox {ItemsSource=presets.Keys.ToArray(),SelectedItem=profile};
        options.Children.Add(branch);
        var grid=new WrapPanel();
        options.Children.Add(grid);
        var local=new Dictionary<string,string>(presets);
        local[profile]=Routine.Text;
        var names=local.Values.Concat(Clinical.Profiles.Values).Append("TSH, HDL, LDL, TG, Demir, B12, Folat, LDH, PTH, PSA, T4, INR")
            .SelectMany(x=>x.Split(',',StringSplitOptions.TrimEntries|StringSplitOptions.RemoveEmptyEntries))
            .Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        var checks=names.Select(n=>Tick(n)).ToArray();
        foreach(var c in checks) { c.Width=116; grid.Children.Add(c); }
        string active=profile;
        void Show()
        {
            var values=local[active].Split(',',StringSplitOptions.TrimEntries);
            for(int i=0;i<names.Length;i++) checks[i].IsChecked=values.Contains(names[i],StringComparer.OrdinalIgnoreCase);
        }
        void Save()=>local[active]=string.Join(", ",names.Where((_,i)=>checks[i].IsChecked==true));
        Show();
        branch.SelectionChanged+=(_,_)=>{Save(); active=(string)branch.SelectedItem; Show();};
        if(!Review("Branş ve tetkikler","Normal olsa bile ön seçilecek tetkikler. Örnek listeler bu oturumda düzenlenebilir.",options,"Uygula")) return;
        Save();
        foreach(var pair in local) presets[pair.Key]=pair.Value;
        profile=active;
        Routine.Text=presets[profile];
        ProfileButton.Content=profile+" ▾";
    }

    void Medicines(object sender,RoutedEventArgs args)
    {
        SavePage();
        var options=new StackPanel();
        var candidates=new List<(CheckBox check,Medicine med)>();
        void Collect(string title,string text)
        {
            foreach(var med in Clinical.Drugs(text).Distinct())
            {
                var check=Tick((med.Uncertain?"? ":"")+med.Label);
                candidates.Add((check,med));
                options.Children.Add(check);
                options.Children.Add(new TextBlock { Text=title+" · "+med.Evidence, TextWrapping=TextWrapping.Wrap,
                    Margin=new Thickness(24,0,4,8), FontSize=12 });
            }
        }
        Collect("Dikte / kaynak",Source.Text);
        foreach(var page in pages) Collect(page.Title,page.Raw);
        if(current<0) Collect("Ekran",Raw.Text);
        if(candidates.Count==0) { Status.Text="Seçili ilaç gruplarından eşleşme yok. Marka yazımını kontrol edin."; return; }
        if(!Review("Düzenli ilaçlar · TİTCK 11.12.2026",
            "Reçete kaydı kullanım kanıtı değildir. Yalnız aynı hasta için halen kullanıldığını, ürünü ve gücü doğruladıklarınızı seçin. ? olası eşleşme. Kaynak satırı aşağıdadır.",
            options,"Kullanımı doğruladım, nota ekle")) return;
        var chosen=candidates.Where(c=>c.check.IsChecked==true).Select(c=>c.med).DistinctBy(m=>m.Label).ToArray();
        if(chosen.GroupBy(m=>m.Brand).Any(g=>g.Count()>1)) {
            Status.Text="Aynı marka için farklı doz veya içerik seçildi. Tekrar doğrulayın."; return;
        }
        var labels=chosen.Select(m=>m.Label).Where(l=>!Note.Text.Contains(l,StringComparison.OrdinalIgnoreCase)).ToArray();
        if(labels.Length==0) { Status.Text="Eklenecek yeni ilaç seçilmedi."; return; }
        if(Note.Text.Trim().Length==0 && Source.Text.Trim().Length>0) Note.Text=Draft.Paragraph(Source.Text);
        Note.AppendText((Note.Text.Length==0?"":" ")+"Düzenli ilaçlar: "+string.Join("; ",labels)+".");
        Status.Text="İlaçlar eklendi. Ham dikteyle tekrarları ve çelişkileri kontrol edin.";
    }

    void Append(object s,RoutedEventArgs e)
    {
        Tabs.SelectedIndex=2;
        SavePage();
        var options=new StackPanel();
        var candidates=new List<(CheckBox tick,string value)>();
        void Collect(string title,string labs)
        {
            foreach(var row in labs.Split('\n',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries))
            {
                bool uncertain=row.StartsWith('?');
                var pair=row.TrimStart('?',' ','*').Split('|')[0].Split('=',2,StringSplitOptions.TrimEntries);
                if(pair.Length!=2 || pair.Any(string.IsNullOrWhiteSpace)) continue;
                var entry=Selection.Short(pair[0])+" "+pair[1];
                bool auto=!uncertain && Selection.Filter(row,Routine.Text).text.Length>0;
                var tick=Tick(title+" · "+row+"  →  "+entry,auto && (current<0 || title==pages[current].Title));
                candidates.Add((tick,entry));
                options.Children.Add(tick);
            }
        }
        foreach(var page in pages) Collect(page.Title,page.Labs);
        if(current<0) Collect("Elle girilen",Lab.Text);
        if(candidates.Count==0) { Status.Text="Aday yok. Örnek giriş: Kre = 0,9 mg/dL"; return; }
        if(!Review("Tetkik seçimi · "+profile,
            "Yalnız etkin ekrandaki rutin ve işaretli/aralık dışı sonuçlar ön seçilir. ? başlıksız satırdır. Hasta, tarih, referans ve birimleri kaynaktan doğrulayın.",
            options,"Kontrol ettim, ekle")) return;
        var selected=candidates.Where(x=>x.tick.IsChecked==true).Select(x=>x.value).Distinct().ToArray();
        if(selected.Length==0) return;
        if(selected.Any(v=>Note.Text.Contains(v,StringComparison.OrdinalIgnoreCase)) &&
           MessageBox.Show("Taslakta benzer bir sonuç var. Yine de eklensin mi?", "Tekrar kontrolü", MessageBoxButton.YesNo,
                           MessageBoxImage.Question,MessageBoxResult.No)!=MessageBoxResult.Yes) return;
        if(Note.Text.Trim().Length==0 && Source.Text.Trim().Length>0) Note.Text=Draft.Paragraph(Source.Text);
        Note.Text=Draft.WithLabs(Note.Text,string.Join("\n",selected));
        Status.Text=$"{selected.Length} sonuç eklendi. Tarihleri ve tekrarları kontrol edin.";
    }
}
