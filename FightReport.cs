namespace BipoSniffer.Game;

public sealed class GearItem
{
    public int Type { get; set; }
    public string Name { get; set; } = "";
    public string Tag { get; set; } = "";
    public bool Shiny { get; set; }
    /// <summary>Enchants on the item and its enchant slots (0/0 = unknown or none).</summary>
    public int Enchants { get; set; }
    public int Slots { get; set; }
}

public sealed class FightPlayerRow
{
    public string Name { get; set; } = "";
    public string Class { get; set; } = "";
    /// <summary>Skin object type (0 = the class's default look).</summary>
    public int Skin { get; set; }
    /// <summary>Player title shown under the name ("the Forgotten Prince"), or "".</summary>
    public string Title { get; set; } = "";
    public long Damage { get; set; }
    public double Share { get; set; }
    public int Hits { get; set; }
    public long DamageTaken { get; set; }
    public List<GearItem> Gear { get; set; } = new();
    public bool IsMe { get; set; }
    /// <summary>Left the map (nexused) before the fight ended.</summary>
    public bool Left { get; set; }
    /// <summary>Died before the fight ended; GraveType = their gravestone object (0 = not seen).</summary>
    public bool Died { get; set; }
    public int GraveType { get; set; }
    /// <summary>O3 only: damage landed while he was Guarded (shield up); included in Damage.</summary>
    public long GuardedDamage { get; set; }
    public int GuardedHits { get; set; }
    public double GuardedShare => Damage > 0 ? Math.Min(1.0, (double)GuardedDamage / Damage) : 0;
    public string StatusText => Died ? "Died" : Left ? "Nexused" : "";
    /// <summary>"Observed" (server-reported), "Estimated" (HP lost minus others) or "Reported".</summary>
    public string Accuracy { get; set; } = "";
}

/// <summary>Who opened the way in: the key, the Wine Cellar Incantation, or a Sword/Shield/Helm rune (placed in the Wine Cellar to open the Sanctuary). Player "" = not observed.</summary>
public sealed class PopInfo
{
    public string Label { get; set; } = "";
    public string Player { get; set; } = "";
    /// <summary>What the popper looked like when the app last saw them ("" / 0 = never seen).</summary>
    public string Class { get; set; } = "";
    public int Skin { get; set; }
    public string Title { get; set; } = "";
    /// <summary>The key / incantation / rune item, for its picture (0 = unknown).</summary>
    public int ItemType { get; set; }
    public string Display => Player.Length > 0 ? Player : "not observed";
}

/// <summary>A boss fight summary.</summary>
public sealed class FightReport
{
    public string Id { get; set; } = "";
    public string Boss { get; set; } = "";
    public int BossType { get; set; }
    public string Map { get; set; } = "";
    public int MaxHp { get; set; }
    public int HpAtEnd { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public double Seconds { get; set; }
    /// <summary>"Completed", "Not finished" or "In progress".</summary>
    public string Result { get; set; } = "";
    public bool KilledByMe { get; set; }
    public string You { get; set; } = "";
    public long TotalTracked { get; set; }
    public List<FightPlayerRow> Players { get; set; } = new();
    /// <summary>Key / incantation / rune poppers for the dungeon this fight was in (empty outside dungeons).</summary>
    public List<PopInfo> Pops { get; set; } = new();
    public string PopsText => string.Join("   ", Pops.Select(p => $"{p.Label}: {p.Display}"));

    public const string WaitingResult = "Waiting for boss";
    /// <summary>A dungeon entry shown before any boss fight starts (no damage yet).</summary>
    public bool IsLobby => Result == WaitingResult;

    /// <summary>Moonlight Village dancer / Kitsune Umi: no real HP pool; scored by spirits instead.</summary>
    public bool IsMv { get; set; }
    /// <summary>Spirits released in this boss's phases, the run's total, and what the run is scored out of (88, or 56 for Umi / Leisurely).</summary>
    public int Spirits { get; set; }
    public int RunSpirits { get; set; }
    public int SpiritMax { get; set; }
    public int SpiritTier => IsMv ? MvTier(RunSpirits, SpiritMax == 56) : 0;
    public string SpiritText => $"{RunSpirits} / {SpiritMax} spirits" + (SpiritTier > 0 ? $"  -  Tier {SpiritTier}" : "");

    /// <summary>O3 fights get a Guarded column.</summary>
    public bool ShowGuarded => BossType == 45363;
    public FightPlayerRow? Me => Players.FirstOrDefault(p => p.IsMe);

    private static int MvTier(int spirits, bool shortScale)
    {
        int[] min = shortScale ? new[] { 48, 36, 24, 2 } : new[] { 78, 58, 40, 2 };
        for (int i = 0; i < 4; i++) if (spirits >= min[i]) return 4 - i;
        return 0;
    }
}
