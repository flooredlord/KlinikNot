using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

record Medicine(string Brand,string Ingredient,string Strength,string Evidence,bool Uncertain)
{
    public string Label => $"{Brand}{Strength} ({Ingredient})";
}

static class Clinical
{
    static string Fold(string s) => s.Replace('İ','I').Replace('ı','I').ToUpperInvariant();
    static readonly Dictionary<string,List<(string Name,string Ingredient)>> Index=Load();

    static Dictionary<string,List<(string,string)>> Load()
    {
        var index=new Dictionary<string,List<(string,string)>>();
        using var input=new StreamReader(typeof(Clinical).Assembly.GetManifestResourceStream("Medicines.tsv")!);
        while(input.ReadLine() is string line)
        {
            var fields=line.Split('\t');
            var name=Fold(fields[0]);
            var ingredient=fields[2] switch {
                "C09BB04" when name=="COVERAM"=>"perindopril + amlodipin",
                "C10AB05" when name=="LIPANTHYL"=>"fenofibrat",
                _=>fields[1]
            };
            string first=name.Split(' ')[0];
            if(!index.ContainsKey(first)) index[first]=[];
            if(!index[first].Contains((name,ingredient))) index[first].Add((name,ingredient));
        }
        return index;
    }

    // No fuzzy substitution. Two known dictation variants are displayed as unconfirmed suggestions.
    public static IEnumerable<Medicine> Drugs(string source)
    {
        foreach(string line in source.Split('\n',StringSplitOptions.TrimEntries|StringSplitOptions.RemoveEmptyEntries))
        {
            string text=Fold(Regex.Replace(line,@"\s+"," "));
            int end=0;
            foreach(Match token in Regex.Matches(text,@"[\p{L}\d-]+"))
            {
                if(token.Index<end) continue;
                string key=token.Value switch { "KORASPIN"=>"CORASPIN", "KOVERAM"=>"COVERAM", _=>token.Value };
                if(!Index.TryGetValue(key,out var products)) continue;
                string tail=key+text[(token.Index+token.Length)..];
                var matches=products.Where(p=>tail.StartsWith(p.Name,StringComparison.Ordinal) &&
                    (p.Name.Length==tail.Length || !char.IsLetterOrDigit(tail[p.Name.Length])))
                    .OrderByDescending(p=>p.Name.Length).ToList();
                if(matches.Count==0) continue;
                var brand=matches[0].Name;
                var ingredients=matches.Where(p=>p.Name==brand).Select(p=>p.Ingredient).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                end=token.Index+brand.Length;
                string rest=tail[brand.Length..].TrimStart();
                if(Regex.IsMatch(rest,@"^(PLUS|DUO|COMBI|COMBO|FORTE|XR|SR|MR|HCT)\b")) continue;
                var dose=Regex.Match(rest,@"^\d+(?:[.,]\d+)?(?:\s*(?:MG\s*)?[/+]\s*\d+(?:[.,]\d+)?){0,2}\s*(?:MG|MILIGRAM)\b(?!\s*[/+])");
                string strength=dose.Success ? " "+dose.Value.Replace("MILIGRAM","mg").Replace("MG","mg") : "";
                foreach(string ingredient in ingredients)
                    yield return new(brand,ingredient,strength,line,key!=token.Value || ingredients.Count>1);
            }
        }
    }

    public static readonly Dictionary<string,string> Profiles=new()
    {
        ["Genel"]="Kre",
        ["Dahiliye"]="Kre, Üre, Na, K, Hb, WBC, PLT, CRP, Glu",
        ["Nefroloji"]="Kre, Üre, eGFR, Na, K, Ca, P, Alb",
        ["Kardiyoloji"]="Kre, Na, K, Mg, LDL, Hb",
        ["Endokrinoloji"]="Kre, Glu, HbA1c, TSH, LDL, TG",
        ["Gastroenteroloji"]="Kre, ALT, AST, GGT, ALP, Alb, INR",
        ["Hematoloji"]="Kre, Hb, WBC, PLT, MCV, Ferritin, B12",
        ["Acil"]="Kre, Na, K, Glu, Hb, WBC, PLT"
    };

    // Headerless lines always require explicit selection. Never pick the second number from a range.
    static readonly Regex Row=new(
        @"^\s*[*•]?\s*(?<name>Kreatinin|Kre|Üre|Glukoz|Glu|Sodyum|Potasyum|Na|K|CRP|HGB|Hb|WBC|PLT|ALT|AST|TSH|Ferritin|eGFR|LDL|HDL|Trigliserid|HbA1c|Hemoglobin|Lökosit|Trombosit|Kalsiyum|Albümin|Magnezyum|INR|GGT|ALP|B12|Vitamin B12|Demir|Lipaz|Free T[34]|PSA|CA ?\d+(?:-\d+)?|AFP|PTH|CEA|LDH|MCV)(?:\s*[:=]\s*|\s+)(?<v>[<>]?\d+(?:[.,]\d+)?)(?:\s*(?<u>%|(?:[µμmunpk]?g|[mun]?IU|[mun]?U|mmol|mol|mEq|ng|fL|pg|10\^?[369])/(?:[dmµu]?L|mm3)))?(?:\s+(?:\d+(?:[.,]\d+)?\s*[-–]\s*\d+(?:[.,]\d+)?))?\s*$",
        RegexOptions.IgnoreCase|RegexOptions.CultureInvariant,TimeSpan.FromMilliseconds(150));

    public static string Recover(string raw,string existing)
    {
        var rows=existing.Split('\n',StringSplitOptions.RemoveEmptyEntries).ToList();
        foreach(var line in raw.Split('\n',StringSplitOptions.TrimEntries))
        {
            if(Fold(line).Contains("BEKLEYEN")) break;
            var m=Row.Match(line.Replace('İ','I'));
            if(!m.Success) continue;
            var entry=$"{m.Groups["name"].Value} = {m.Groups["v"].Value}";
            if(rows.Any(r=>r.TrimStart(' ','?','*').StartsWith(entry+" ",StringComparison.OrdinalIgnoreCase) ||
                r.TrimStart(' ','?','*').Equals(entry,StringComparison.OrdinalIgnoreCase))) continue;
            rows.Add(("? "+entry+" "+m.Groups["u"].Value).TrimEnd());
        }
        return string.Join("\n",rows);
    }
}
