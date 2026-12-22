using BipoSniffer;
using BipoSniffer.Game;
using System.Text.Json;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
if (args.Length is < 1 or > 2)
{
    Console.Error.WriteLine("Usage: CombatReports <report.json> [new-output.csv]");
    return 2;
}

try
{
    using var input = File.OpenRead(args[0]);
    using var doc = JsonDocument.Parse(input);
    var root = doc.RootElement;
    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    List<FightReport> fights = root.ValueKind switch
    {
        JsonValueKind.Array => root.Deserialize<List<FightReport>>(options) ?? [],
        JsonValueKind.Object when root.TryGetProperty("fights", out var list)
            => list.Deserialize<List<FightReport>>(options) ?? [],
        JsonValueKind.Object => [root.Deserialize<FightReport>(options)!],
        _ => throw new InvalidDataException("Expected a fight object, array or export bundle.")
    };
    if (fights.Count == 0) throw new InvalidDataException("No fights in the input.");
    foreach (var fight in fights)
    {
        if (fight?.Players is null || string.IsNullOrWhiteSpace(fight.Boss) ||
            fight.Players.Any(p => p?.Gear is null || p.Damage < 0 || p.Gear.Any(g => g is null)))
            throw new InvalidDataException("Each encounter needs a boss name and valid player data.");
        fight.Players = fight.Players.OrderByDescending(p => p.Damage).ToList();
        var total = fight.Players.Sum(p => p.Damage);
        Console.WriteLine($"{fight.Boss} / {fight.Map}    {fight.Seconds:0.#}s    {total:N0} damage");
        foreach (var player in fight.Players)
        {
            player.Share = total > 0 ? (double)player.Damage / total : 0;
            Console.WriteLine($"  {player.Name,-18} {player.Damage,10:N0}  {player.Share,7:P1}  {player.Accuracy}");
        }
    }
    if (args.Length == 2)
    {
        var rows = fights.Select(ReportExport.ToCsv).ToList();
        using var output = new StreamWriter(new FileStream(args[1], FileMode.CreateNew, FileAccess.Write));
        output.Write(rows[0]);
        foreach (var row in rows.Skip(1)) output.Write(row[(row.IndexOf('\n') + 1)..]);
    }
    return 0;
}
catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException or
                          InvalidDataException or OverflowException or ArgumentException or NullReferenceException)
{
    Console.Error.WriteLine("Unable to process report: " + e.Message);
    return 1;
}
