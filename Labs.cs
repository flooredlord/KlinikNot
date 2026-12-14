using System.Text.RegularExpressions;

record Word(string Text, int X, int Y, float Confidence = 100);
static class Labs
{
    static string Key(Word w) => w.Text.Trim(':','|').Replace('İ','i').ToLowerInvariant().Replace('ı','i');
    public static string Extract(List<List<Word>> lines)
    {
        lines=lines.TakeWhile(l=>!l.Any(w=>Key(w).StartsWith("bekleyen"))).ToList();
        var anchors=lines.SelectMany(l=>l).Where(w=>Key(w) is "sonuç" or "sonuc")
            .Where(w=>lines.SelectMany(l=>l).Any(h=>Math.Abs(h.Y-w.Y)<=38 &&
                (Key(h)=="birim" || Key(h).StartsWith("referans")))).ToList();
        if (anchors.Count!=1) return "";
        var result=anchors[0];
        var header=lines.SelectMany(l=>l).Where(w=>Math.Abs(w.Y-result.Y)<=38).ToList();
        var names=header.Where(w=>Key(w) is "test" or "tetkik" or "parametre" or "analiz" or "tetkikadi").ToList();
        var refs=header.Where(w=>Key(w).StartsWith("referans")).ToArray();
        var units=header.Where(w=>Key(w)=="birim").ToArray();
        if (refs.Length>1 || units.Length>1 || (refs.Length==0 && units.Length!=1)) return "";
        // Octomed repeats Tetkik in the request-time column.
        if (refs.Length==1 && names.Count>1 && names.Any(w=>w.X<result.X))
            names.RemoveAll(w=>w.X>refs[0].X && Key(w)=="tetkik");
        if (names.Count!=1) return "";
        var name=names[0];
        if (refs.Length==0 && !(name.X<result.X && result.X<units[0].X)) return "";
        var columns=new[]{name,result}.Concat(refs).Concat(units).OrderBy(w=>w.X).ToList();
        if (columns.Any(w=>w.Confidence<70) || columns.Select(w=>w.X).Distinct().Count()!=columns.Count) return "";
        bool InColumn(Word cell,Word column) =>
            columns.Where(c=>c!=column).All(c=>Math.Abs(cell.X-column.X)<Math.Abs(cell.X-c.X))
            && Math.Abs(cell.X-column.X)<columns.Where(c=>c!=column).Min(c=>Math.Abs(c.X-column.X))*0.85;
        var rows=new List<string>();
        foreach(var line in lines.SkipWhile(l=>!l.Contains(result)).Skip(1))
        {
            if (line.Any(w=>Key(w) is "barkodlu" or "önceki" or "tıklayınız")) continue;
            var label=line.Where(w=>InColumn(w,name) && w.Text is not ("•" or "*" or "|")).OrderBy(w=>w.X).ToArray();
            var value=line.Where(w=>InColumn(w,result)).ToArray();
            if(label.Length is <1 or >5 || label.Any(w=>w.Confidence<75) ||
               value.Length!=1 || value[0].Confidence<85) continue;
            var test=string.Join(" ",label.Select(w=>w.Text)).TrimStart('*','•');
            var v=value[0].Text;
            bool numeric=Regex.IsMatch(v,@"^[<>]?\d+([.,]\d+)?$");
            if (!numeric && !(Regex.IsMatch(test,@"(?i)^(renk|görünüm)$") &&
                Regex.IsMatch(v,@"^\p{L}{3,20}$"))) continue;
            if(!Regex.IsMatch(test,@"^\p{L}[\p{L}\d% ./()-]*$")) continue;
            var unit=units.Length==1 ? line.Where(w=>InColumn(w,units[0])).ToArray() : [];
            string suffix=unit.Length==1 && unit[0].Confidence>=80 && Regex.IsMatch(unit[0].Text,@"^(?:%|[µμ\p{L}][\p{L}\d/%²³.]*)$") ? " "+unit[0].Text : "";
            bool marked=line.Any(w=>w.Text.StartsWith('*') && w.X<result.X && w.X<=label[0].X);
            var limits=refs.Length==1 ? line.Where(w=>InColumn(w,refs[0])).OrderBy(w=>w.X).ToArray() : [];
            string interval=limits.Length>0 && limits.All(w=>w.Confidence>=85)
                ? " | "+string.Join(" ",limits.Select(w=>w.Text)) : "";
            rows.Add($"{(marked?"* ":"")}{test} = {v}{suffix}{interval}");
        }
        return string.Join("\n",rows);
    }
}
