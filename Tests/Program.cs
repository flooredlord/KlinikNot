static List<Word> Row(params string[] cells) =>
    cells.Select((s,i)=>new Word(s,i*150,0)).ToList();
static void Verify(List<Word> header,List<Word> data,string expected="")
{
    if (Labs.Extract([header,data]) != expected) throw new Exception("Laboratuvar testi başarısız");
}
var h=Row("Tetkik","Sonuç","Referans");
Verify(h,Row("CRP","15,5","0-5"),"CRP = 15,5");
Verify(Row("Test","Referans","SONUÇ"),Row("Hb","12-16","11.2"),"Hb = 11.2");
Verify(Row("Test","Birim","Referans"),Row("Hb","g/dL","12-16"));
Verify(h,Row("K","3.5-5.1","4.1"));
Verify(h,[new("Hb",0,0),new("14",150,0,40)]);
Verify(h,[new("K",0,0),new("5",140,0),new("7",165,0)]);
Verify(Row("Test","Sonuç","Sonuç","Referans"),Row("K","5","7","3-5"));
Console.WriteLine("7 test geçti.");
