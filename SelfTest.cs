using System.Drawing;
using System.IO;

// Only generated fixtures. No live desktop, microphone or patient data.
static class SelfTest
{
    public static int Run()
    {
        try
        {
            using var bmp=new Bitmap(880,240);
            using (var g=Graphics.FromImage(bmp))
            using (var font=new Font("Arial",18))
            {
                g.Clear(Color.White);
                string[][] table=[["Tetkik","Sonuç","Birim","Referans"],["Glukoz","105","mg/dl","74 - 100"],["Kreatinin","1.05","mg/dl","0.67 - 1.17"]];
                g.FillRectangle(Brushes.AliceBlue,0,85,880,60);
                for(int r=0;r<table.Length;r++)
                    for(int c=0;c<table[r].Length;c++)
                        g.DrawString(table[r][c],font,Brushes.Black,40+200*c,30+70*r);
            }
            using var buffer=new MemoryStream();
            bmp.Save(buffer,System.Drawing.Imaging.ImageFormat.Png);
            var result=Capture.Recognize(buffer.ToArray());
            File.WriteAllText("fixture.txt",result.raw+"\n---\n"+result.labs);
            if(!result.labs.Contains("Glukoz = 105") || result.labs.Contains("= 74")) return 2;
            var text=Models.Arrange("Bilinen hiper tanesiyon tanısı mevcut. Ateşi yok.").GetAwaiter().GetResult();
            if (!text.Contains("hipertansiyon") || !text.Contains("Ateşi yok.")) return 3;
            Models.Listen(new float[32000]).GetAwaiter().GetResult();
            return 0;
        }
        catch(Exception ex)
        {
            File.WriteAllText("fixture-error.txt",ex.ToString());
            return 4;
        }
    }
}
