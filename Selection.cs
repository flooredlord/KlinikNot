using System.Globalization;
using System.Text.RegularExpressions;

static class Selection
{
    static readonly Dictionary<string,string> Names=new(StringComparer.OrdinalIgnoreCase)
    {
        ["Kreatinin"]="Kre", ["Creatinine"]="Kre", ["Kre"]="Kre", ["Kreatinin (Serum/Plazma)"]="Kre",
        ["Sodyum"]="Na", ["Potasyum"]="K", ["Hemoglobin"]="Hb", ["HGB"]="Hb",
        ["Lökosit"]="WBC", ["Trombosit"]="PLT", ["Glukoz"]="Glu",
        ["Alanin aminotransferaz"]="ALT", ["Aspartat aminotransferaz"]="AST",
        ["Magnezyum"]="Mg", ["Kalsiyum"]="Ca", ["Albümin"]="Alb", ["Albumin"]="Alb", ["Fosfor"]="P", ["Trigliserid"]="TG",
        ["C reaktif protein"]="CRP", ["Vitamin B12"]="B12"
    };
    public static string Short(string name) => Names.GetValueOrDefault(name.Replace('İ','i'),name);
    const string Number=@"\d+(?:[.,]\d+)?";
    static bool Parse(string text,out decimal value) =>
        decimal.TryParse(text.Replace(',','.'),NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out value);

    // Use only the displayed interval, never a population default.
    public static bool? Outside(string value,string range)
    {
        if(!Regex.IsMatch(value,"^"+Number+"$") || !Parse(value,out var v)) return null;
        var bounds=Regex.Match(range,$@"^({Number})(?:\s*[-–]\s*|\s+)({Number})$");
        if(bounds.Success && Parse(bounds.Groups[1].Value,out var lo) && Parse(bounds.Groups[2].Value,out var hi) && lo<hi)
            return v<lo || v>hi;
        var limit=Regex.Match(range,$@"^(<=|>=|<|>|≤|≥)\s*({Number})$");
        if(!limit.Success || !Parse(limit.Groups[2].Value,out var threshold)) return null;
        return limit.Groups[1].Value switch {
            "<"=>v>=threshold, ">"=>v<=threshold, "<=" or "≤"=>v>threshold, _=>v<threshold
        };
    }

    public static (string text,int skipped,int unknown) Filter(string source,string routine)
    {
        var keep=routine.Split(',',StringSplitOptions.TrimEntries|StringSplitOptions.RemoveEmptyEntries)
            .Select(Short).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var selected=new List<string>();
        int skipped=0,unknown=0;
        foreach(var line in source.Split('\n',StringSplitOptions.TrimEntries|StringSplitOptions.RemoveEmptyEntries))
        {
            if(line.StartsWith("?")) { skipped++; unknown++; continue; }
            var parts=line.Split('|',StringSplitOptions.TrimEntries);
            var pair=parts[0].Split('=',2,StringSplitOptions.TrimEntries);
            if (pair.Length!=2 || pair[1].Length==0 || parts.Length>2) { skipped++; unknown++; continue; }
            bool marked=pair[0].StartsWith('*');
            var name=Short(pair[0].TrimStart('*').Trim());
            if(name.Length==0) { skipped++; unknown++; continue; }
            var outside=Outside(pair[1].Split(' ')[0],parts.Length==2 ? parts[1] : "");
            if((marked && outside!=false) || outside==true || keep.Contains(name))
                selected.Add($"{name} {pair[1]}");
            else { skipped++; if(outside==null || marked) unknown++; }
        }
        return (string.Join("\n",selected),skipped,unknown);
    }
}
