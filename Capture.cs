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

    public static (string raw,string labs) Recognize(byte[] bytes)
    {
        using var engine = new TesseractEngine(Path.Combine(AppContext.BaseDirectory,"tessdata"),"tur+eng",EngineMode.LstmOnly);
        using var pix = Pix.LoadFromMemory(bytes);
        using var page = engine.Process(pix,PageSegMode.SparseText);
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
            if (lines.Count == 0 || w.Y-lines[^1][0].Y > 6) lines.Add([]);
            lines[^1].Add(w);
        }
        var raw = string.Join("\n", lines.Select(l=>string.Join(" ",l.OrderBy(w=>w.X).Select(w=>w.Text))));
        return (raw,Labs.Extract(lines));
    }
}
