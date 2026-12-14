static List<Word> Row(params string[] cells) =>
    cells.Select((s,i)=>new Word(s,i*150,0)).ToList();
static void Verify(List<Word> header,List<Word> data,string expected="")
{
    if (Labs.Extract([header,data]) != expected) throw new Exception("Laboratuvar testi başarısız");
}
var h=Row("Tetkik","Sonuç","Referans");
Verify(h,Row("CRP","15,5","0-5"),"CRP = 15,5 | 0-5");
Verify(Row("Test","Referans","SONUÇ"),Row("Hb","12-16","11.2"),"Hb = 11.2 | 12-16");
Verify(Row("Test","Birim","Referans"),Row("Hb","g/dL","12-16"));
Verify(h,Row("K","3.5-5.1","4.1"));
Verify(h,[new("Hb",0,0),new("14",150,0,40)]);
Verify(h,[new("K",0,0),new("5",140,0),new("7",165,0)]);
Verify(Row("Test","Sonuç","Sonuç","Referans"),Row("K","5","7","3-5"));
Console.WriteLine("7 test geçti.");
var rows=Labs.Extract([
    [new("Tetkik",100,50),new("Adı",140,50),new("Sonuç",300,50),new("Birim",450,50),new("Referans",650,36),new("Tetkik",900,36)],
    [new("Aralığı",650,65)],
    [new("Glukoz",64,96),new("105",298,96),new("mg/dl",450,96),new("74",600,96),new("100",688,96)]
]);
if(rows!="Glukoz = 105 mg/dl | 74 100") throw new Exception(rows);
var lines=Draft.Sentences("Bilinen hiper tanesiyon tanısı mevcut. Ateşi yok. Koveram 5 mg kullanıyor.");
foreach(var labels in new[]{"2,1,3","Yorum: öneri","1,3,4,5","1,2,3\nÖneri: test"})
{
    var result=Draft.Render(lines,labels);
    if(!result.Contains("hipertansiyon") || !result.Contains("Ateşi yok.") ||
        !result.Contains("Koveram 5 mg") || result.Contains("öneri",StringComparison.OrdinalIgnoreCase))
        throw new Exception("Kaynağa bağlılık testi");
}
Console.WriteLine("Çok satırlı başlık ve dört taslak testi geçti.");
var table=Row("Tetkik","Sonuç","Birim");
Verify(table,Row("*CA15-3","12.0","U/ml"),"* CA15-3 = 12.0 U/ml");
Verify(table,Row("A/B","0.350",""),"A/B = 0.350");
Verify(table,Row("Renk","SARI",""),"Renk = SARI");
Verify(table,Row("B12","120","µg/L"),"B12 = 120 µg/L");
Verify(table,Row("TSH","1-4","mIU/L"));
Verify(Row("Test","Birim","Sonuç"),Row("TSH","mg","12"));
if(Labs.Extract([table,Row("Sonucu","Bekleyenler"),Row("TestA","123","mg")])!="")
    throw new Exception("Bekleyen tetkik");
var paragraph=Draft.Paragraph("Baş ağrısı var.\nAteşi yok.\nDoz 2,5 mg");
if(Draft.WithLabs(paragraph,"X = 2.0\nY = 3")!="Baş ağrısı var. Ateşi yok. Doz 2,5 mg. Tetkikler: X = 2.0; Y = 3.")
    throw new Exception("Tek paragraf");
Console.WriteLine("Sekiz muayene ve tetkik testi geçti.");
var selected=Selection.Filter("""
Kreatinin = 0,82 mg/dL | 0,6 - 1,2
Kreatin = 1
Kreatin kinaz = 35 U/L | 10 - 100
Sodyum = 133 mmol/L | 135 145
Potasyum = 4 mmol/L | 3-5
* Hemoglobin = 10 g/dL
Alb = 7
""","Kre");
if(selected.text!="Kre 0,82 mg/dL\nNa 133 mmol/L\nHb 10 g/dL" || selected.skipped!=4 || selected.unknown!=2)
    throw new Exception("Seçim");
if(Selection.Outside("3.5","3,5-5")!=false || Selection.Outside("6","<6")!=true ||
   Selection.Outside("5","≥5")!=false || Selection.Outside("5","99-1")!=null ||
   Selection.Outside("<4","0-5")!=null) throw new Exception("Sınırlar");
if(Selection.Filter("Potasyum = 4 | 3-5","Kre, K").text!="K 4") throw new Exception("Rutin liste");
Console.WriteLine("Tetkik seçimi, sınırlar ve kısaltmalar geçti.");
var conflict=Selection.Filter("* Test = 5 | 1-8","Kre");
if(conflict.text!="" || conflict.unknown!=1) throw new Exception("Çelişkili yıldız");
static void Check(bool condition,string label)
{
    if(!condition) throw new Exception(label);
}
var meds=Clinical.Drugs("Coraspin 100 mg, Coveram 5/10 mg ve Lipitor 20 miligram").ToArray();
Check(meds.Length==3 && meds[0].Label=="CORASPIN 100 mg (asetilsalisilik asit)" &&
    meds[1].Label=="COVERAM 5/10 mg (perindopril + amlodipin)" &&
    meds[2].Strength==" 20 mg","Marka ve güç");
Check(!Clinical.Drugs("parasetamol 500 mg, krem, ABCORASPIN, Coveram Plus").Any(),"Yanlış pozitif");
Check(Clinical.Drugs("Koveram").Single().Uncertain,"Dikte");
Check(Clinical.Drugs("Lantus 100 IU/ml").Single().Strength=="","İnsülin için mg uydurulmadı");
Check(Clinical.Drugs("Glifor Plus 500 mg").Single().Ingredient.Contains("gliklazid"),"Kombinasyon");
Check(Clinical.Drugs("Coveram ve Coraspin 100 mg").First().Strength=="","Komşu ilaç dozu");
Check(Clinical.Drugs("Lipanthyl 160 mg PLAVIX").Count()==2,"Fibrat ve antiagregan");
Check(Clinical.Drugs("CORASPİN 100 mg/ml").Single().Strength=="","Konsantrasyon");
var recovered=Clinical.Recover("Kreatinin 1,1 mg/dL\nCRP 44 mg/L 0-5\nSaat 11:20\nSonucu Bekleyenler\nGlu 111 mg/dL","");
Check(recovered=="? Kreatinin = 1,1 mg/dL\n? CRP = 44 mg/L","Başlıksız satır "+recovered);
Check(Selection.Filter(recovered,"Kre").text=="","Onaysız sonuç eklenmemeli");
Check(Clinical.Recover("Kre 0.7-1.2\nGlukoz 70 100\nTarih 22.01.2025","")=="","Referans ve tarihler");
Check(Clinical.Recover("Kre 1 mg/dL","Kre = 1 mg/dL")=="Kre = 1 mg/dL","Çift satır");
Check(Selection.Filter("Potasyum = 4 | 3-5",Clinical.Profiles["Nefroloji"]).text=="K 4","Branş seçimi");
Check(Labs.Extract([[new("Sonuç",200,0)],[new("Tetkik",10,100),new("Sonuç",200,100),new("Birim",400,100)],
    [new("CRP",10,160),new("33",200,160),new("mg/L",400,160)]])=="CRP = 33 mg/L","İkinci sonuç başlığı");
Console.WriteLine("İlaç, OCR ve branş testleri geçti.");
