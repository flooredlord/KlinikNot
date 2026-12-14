using System.Text.RegularExpressions;

record Word(string Text, int X, int Y, float Confidence = 100);
static class Labs
{
    static string Key(Word w) => w.Text.Trim(':').ToLowerInvariant().Replace('ı','i').Replace('İ','i');
    public static string Extract(List<List<Word>> lines)
    {
        var headers = lines.Where(l => l.Any(w => Key(w).StartsWith("referans"))).ToList();
        if (headers.Count != 1) return "";
        var header = headers[0];
        var names = header.Where(w => Key(w) is "test" or "tetkik" or "parametre" or "analiz").ToList();
        var results = header.Where(w => Key(w) is "sonuç" or "sonuc").ToList();
        var refs = header.Where(w => Key(w).StartsWith("referans")).ToList();
        if (names.Count != 1 || results.Count != 1 || refs.Count != 1 ||
            new[]{names[0],results[0],refs[0]}.Any(w => w.Confidence < 75)) return "";
        bool Matches(Word cell, Word column) =>
            Math.Abs(cell.X-column.X) < header.Where(h => h != column)
                .Min(h => Math.Abs(h.X-column.X)) * 0.48;
        var rows = new List<string>();
        foreach (var line in lines.Skip(lines.IndexOf(header)+1))
        {
            var name = line.Where(w => Matches(w,names[0])).ToArray();
            var value = line.Where(w => Matches(w,results[0])).ToArray();
            if (name.Length != 1 || value.Length != 1 || name[0].Confidence < 80 ||
                value[0].Confidence < 85 || !Regex.IsMatch(name[0].Text,@"^\p{L}[\p{L}\d%_-]*$") ||
                !Regex.IsMatch(value[0].Text,@"^[<>]?\d+([.,]\d+)?$")) continue;
            rows.Add($"{name[0].Text} = {value[0].Text}");
        }
        return string.Join("\n",rows);
    }
}
