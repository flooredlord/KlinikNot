using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using Tesseract;

static class Capture
{
    [DllImport("user32")] public static extern IntPtr GetForegroundWindow();
    [DllImport("user32")] static extern bool GetClientRect(IntPtr h, out Rectangle r);
    [DllImport("user32")] static extern bool ClientToScreen(IntPtr h, ref Point p);
    [DllImport("user32")] public static extern bool RegisterHotKey(IntPtr h,int id,uint mods,uint key);
    [DllImport("user32")] public static extern bool SetProcessDpiAwarenessContext(IntPtr mode);

    public static byte[] Read(IntPtr target)
    {
        var p = new Point();
        if (!GetClientRect(target,out var r) || !ClientToScreen(target,ref p) ||
            target != GetForegroundWindow() || r.Width < 10 || r.Height < 10)
            throw new InvalidOperationException();
        using var bmp = new Bitmap(r.Width,r.Height);
        using (var g = Graphics.FromImage(bmp)) g.CopyFromScreen(p,Point.Empty,r.Size);
        if (target != GetForegroundWindow()) throw new InvalidOperationException();
        using var buffer = new MemoryStream();
        bmp.Save(buffer,System.Drawing.Imaging.ImageFormat.Png);
        return buffer.ToArray();
    }

    public static (string raw,string labs,double quality) Recognize(byte[] bytes)
    {
        using var engine = new TesseractEngine(Path.Combine(AppContext.BaseDirectory,"tessdata"),"tur+eng",EngineMode.LstmOnly);
        using var pix = Pix.LoadFromMemory(bytes);
        using var gray = pix.ConvertRGBToGray(0.25f,0.45f,0.30f);
        using var aligned = gray.Deskew();
        float factor = pix.Width* (long)pix.Height <= 2500000 ? 2f : 1f;
        using var scaled = aligned.Scale(factor,factor);
        var first=ReadLines(engine,scaled,PageSegMode.SparseText);
        if(first.labs.Length>0) return first;
        var second=ReadLines(engine,scaled,PageSegMode.SingleBlock);
        return second.labs.Length>0 || second.quality>first.quality ? second : first;
    }

    static (string raw,string labs,double quality) ReadLines(TesseractEngine engine, Pix image, PageSegMode mode)
    {
        using var page = engine.Process(image,mode);
        using var it = page.GetIterator();
        var words = new List<Word>();
        it.Begin();
        const PageIteratorLevel level = PageIteratorLevel.Word;
        do
        {
            if (it.GetText(level) is string text && it.TryGetBoundingBox(level,out var box))
                words.Add(new(text.Trim(),(box.X1+box.X2)/2,(box.Y1+box.Y2)/2,it.GetConfidence(level)));
        } while (it.Next(level));
        var lines = new List<List<Word>>();
        foreach (var w in words.OrderBy(w=>w.Y))
        {
            if (lines.Count == 0 || w.Y-lines[^1][0].Y > 10) lines.Add([]);
            lines[^1].Add(w);
        }
        var raw = string.Join("\n", lines.Select(l=>string.Join(" ",l.OrderBy(w=>w.X).Select(w=>w.Text))));
        return (raw,Labs.Extract(lines),words.Where(w=>w.Confidence>65).Sum(w=>w.Text.Length));
    }
}
