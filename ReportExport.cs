using System.Globalization;
using System.Text;
using System.Text.Json;
using BipoSniffer.Game;

namespace BipoSniffer;

public static class ReportExport
{
    public static string ToCsv(FightReport r)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(",", "Boss", "Map", "Start", "Seconds", "Result", "Boss max HP",
            "Rank", "Player", "Class", "Raw damage", "Share %", "Hits", "Damage taken",
            "Weapon", "Ability", "Armor", "Ring", "Tracking", "Status", "Guarded"));
        int rank = 0;
        foreach (var p in r.Players)
        {
            string Gear(int i) => i < p.Gear.Count && p.Gear[i].Type > 0
                ? p.Gear[i].Name + (p.Gear[i].Tag.Length > 0 ? $" ({p.Gear[i].Tag})" : "") : "";
            sb.AppendLine(string.Join(",", new[]
            {
                r.Boss, r.Map, r.Start.ToString("yyyy-MM-dd HH:mm:ss"), r.Seconds.ToString("0", CultureInfo.InvariantCulture),
                r.Result, r.MaxHp.ToString(CultureInfo.InvariantCulture),
                (++rank).ToString(), p.Name, p.Class, p.Damage.ToString(CultureInfo.InvariantCulture),
                (p.Share * 100).ToString("0.0", CultureInfo.InvariantCulture), p.Hits.ToString(CultureInfo.InvariantCulture),
                p.DamageTaken.ToString(CultureInfo.InvariantCulture), Gear(0), Gear(1), Gear(2), Gear(3),
                p.Accuracy, p.StatusText, p.GuardedDamage.ToString(CultureInfo.InvariantCulture),
            }.Select(Csv)));
        }
        return sb.ToString();
    }

    private static string Csv(string v)
    {
        // Quote when needed, and stop spreadsheet apps from treating names as formulas.
        if (v.Length > 0 && "=+-@".Contains(v[0]) && !double.TryParse(v, NumberStyles.Any, CultureInfo.InvariantCulture, out _)) v = "'" + v;
        return v.IndexOfAny(new[] { ',', '"', '\n', '\r' }) >= 0 ? "\"" + v.Replace("\"", "\"\"") + "\"" : v;
    }

    // ---------- JSON ----------

    public static string ToJson(IEnumerable<FightReport> fights)
    {
        var list = fights.ToList();
        var bundle = new
        {
            app = "Bipo Sniffer",
            appVersion = typeof(ReportExport).Assembly.GetName().Version?.ToString(),
            exportedAt = DateTime.UtcNow.ToString("o"),
            fightCount = list.Count,
            fights = list,
        };
        return JsonSerializer.Serialize(bundle, new JsonSerializerOptions { WriteIndented = true });
    }
}
