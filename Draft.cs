using System.Globalization;
using System.Text.RegularExpressions;

static class Draft
{
    static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");
    static readonly string[] Titles = ["Anamnez", "Hikâye", "Özgeçmiş", "İlaçlar", "Alerji"];

    public static string[] Sentences(string source) =>
        Regex.Split(source.Trim(), @"[\r\n]+|(?<=[.!?])\s+(?=\p{Lu})")
            .Where(s=>!string.IsNullOrWhiteSpace(s)).Select(Clean).ToArray();

    static string Clean(string sentence)
    {
        var s = Regex.Replace(sentence.Trim(), @"\s+", " ");
        s = Regex.Replace(s, @"(?i)\bhiper\s+tan(?:e)?siyon\b", "hipertansiyon");
        s = Regex.Replace(s, @"(?i)\bbildiğinden hipertansiyon tanısı\b","bilinen hipertansiyon tanısı");
        s = Regex.Replace(s, @"\b(Erkek|Kadın|Öksürük|Mevcut|Hasta)\b",m=>m.Value.ToLower(Tr));
        s = Regex.Replace(s, @"\s+([,.;!?])","$1");
        s = Regex.Replace(s, @"\byaşında (erkek|kadın) hasta (?=\d+ gündür)", "yaşında $1 hasta, ");
        s = Regex.Replace(s, @"\bgündür olan öksürük\b","gündür süren öksürük");
        s = Regex.Replace(s, @"\btanısı mevcut (?=\p{Lu})","tanısı mevcut. ");
        if (s.Length>1 && char.IsLower(s[1])) s=char.ToUpper(s[0],Tr)+s[1..];
        return s;
    }

    public static string Paragraph(string source) =>
        string.Join(" ", Sentences(source));

    public static string WithLabs(string note,string labs)
    {
        var entries=labs.Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries);
        if(entries.Length==0) return note;
        var prefix=note.TrimEnd();
        if(prefix.Length>0) prefix += ".!?;:".Contains(prefix[^1]) ? " " : ". ";
        return prefix+"Tetkikler: "+string.Join("; ",entries)+".";
    }

    // Never display model-authored prose. Preserve source order, including unclassified lines.
    public static string Render(string[] sentences,string labels)
    {
        var codes=labels.Trim().Split(',',StringSplitOptions.TrimEntries);
        bool valid=codes.Length==sentences.Length && codes.All(c=>c.Length==1 && c[0] is >= '0' and <= '4');
        var output=new List<string>();
        int last=-1;
        for(int i=0;i<sentences.Length;i++)
        {
            int section=valid ? codes[i][0]-'0' : 0;
            var s=sentences[i];
            if (Regex.IsMatch(s,@"(?i)\bkullanıyor\b") && s.Contains("tanısı")) section=0;
            if (section!=last) output.Add((i==0?"":"\n")+Titles[section].ToUpper(Tr));
            output.Add(s);
            last=section;
        }
        return string.Join("\n",output);
    }
}
