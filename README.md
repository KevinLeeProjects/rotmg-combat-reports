# RotMG Combat Reports

Review saved Realm of the Mad God encounter data in a terminal. The tool ranks players by damage, recalculates each share of the tracked total and exports a spreadsheet-ready CSV.

This standalone edition extracts the report model and exporter from Bipo Sniffer. It works entirely offline with JSON files. It has no live capture component, game client dependency or bundled player history.

## Try the example

With a .NET SDK and the .NET 9 runtime installed, run the following from the repository root.

```sh
dotnet run -- examples/fight.json
dotnet run -- examples/fight.json results.csv
```

The synthetic training encounter contains two players and 10,000 total damage. Juniper ranks first at 62.5% and Cedar follows at 37.5%. The command refuses to overwrite an existing CSV.

## Data format

Pass a [single encounter](examples/fight.json), a JSON array of encounters or a bundle with a `fights` array. A report needs a boss name. Each player record can include class, damage, hit count, damage taken, gear and an accuracy label.

Damage shares use the sum of player rows, which can differ from boss HP. If nobody dealt damage the share is zero for everyone. Tracking labels are preserved so estimated numbers remain distinguishable from observations.

- [FightReport.cs](FightReport.cs) defines encounters, participants and equipment.
- [ReportExport.cs](ReportExport.cs) formats CSV and JSON, including quoting for spreadsheet fields.
- [Program.cs](Program.cs) reads files, calculates rankings and writes the requested output.

Review names and identifying details before sharing exports. This is an independent fan project.
