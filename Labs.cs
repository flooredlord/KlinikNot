using System.Text.RegularExpressions;

record Word(string Text, int X, int Y, float Confidence = 100);
static class Labs
{
    static string Key(Word w) => w.Text.Trim(':','|').Replace('İ','i').ToLowerInvariant().Replace('ı','i');
    public static string Extract(List<List<Word>> lines)
    {
        var anchors=lines.SelectMany(l=>l).Where(w=>Key(w) is "sonuç" or "sonuc").ToList();
        if (anchors.Count!=1) return "";
        var result=anchors[0];
        var header=lines.SelectMany(l=>l).Where(w=>Math.Abs(w.Y-result.Y)<=38).ToList();
        var names=header.Where(w=>Key(w) is "test" or "tetkik" or "parametre" or "analiz" or "tetkikadi").ToList();
        var refs=header.Where(w=>Key(w).StartsWith("referans")).ToArray();
        var units=header.Where(w=>Key(w)=="birim").ToArray();
        if (refs.Length!=1 || units.Length>1) return "";
        // Octomed repeats Tetkik in the request-time column.
        if (names.Count>1 && names.Any(w=>w.X<result.X))
            names.RemoveAll(w=>w.X>refs[0].X && Key(w)=="tetkik");
        if (names.Count!=1) return "";
        var name=names[0];
        var columns=new[]{name,result,refs[0]}.Concat(units).OrderBy(w=>w.X).ToList();
        if (columns.Any(w=>w.Confidence<70) || columns.Select(w=>w.X).Distinct().Count()!=columns.Count) return "";
        bool InColumn(Word cell,Word column) =>
            columns.Where(c=>c!=column).All(c=>Math.Abs(cell.X-column.X)<Math.Abs(cell.X-c.X))
            && Math.Abs(cell.X-column.X)<columns.Where(c=>c!=column).Min(c=>Math.Abs(c.X-column.X))*0.85;
        var rows=new List<string>();
        foreach(var line in lines.SkipWhile(l=>!l.Contains(result)).Skip(1))
        {
            var label=line.Where(w=>InColumn(w,name) && w.Text is not ("•" or "*" or "|")).OrderBy(w=>w.X).ToArray();
            var value=line.Where(w=>InColumn(w,result)).ToArray();
            if(label.Length is <1 or >3 || label.Any(w=>w.Confidence<75) ||
               value.Length!=1 || value[0].Confidence<85 ||
               !Regex.IsMatch(value[0].Text,@"^[<>]?\d+([.,]\d+)?$")) continue;
            var test=string.Join(" ",label.Select(w=>w.Text));
            if(!Regex.IsMatch(test,@"^\p{L}[\p{L}\d% _()-]*$")) continue;
            var unit=units.Length==1 ? line.Where(w=>InColumn(w,units[0])).ToArray() : [];
            string suffix=unit.Length==1 && unit[0].Confidence>=80 && Regex.IsMatch(unit[0].Text,@"^\p{L}[\p{L}\d/%²³.]*$") ? " "+unit[0].Text : "";
            rows.Add($"{test} = {value[0].Text}{suffix}");
        }
        return string.Join("\n",rows);
    }
}
