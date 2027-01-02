// Validate the exact game definitions used by the opt-in Desktop fixture, without starting Playnite.
using System;
using System.IO;
using System.Linq;
using System.Threading;
using GraphiteLocal;
using Playnite.SDK.Plugins;
using Idx = GraphiteLocal.Index;

internal static class TonightTest
{
    [STAThread]
    static void Main(string[] args)
    {
        var root = args.Single();
        var games = Fixture.ReadTonight(root).ToDictionary(game => game.Id);
        var dir = Path.Combine(root, "Extensions", "OfflineTimes_Jack");
        var library = Snapshot.Read(Path.Combine(dir, "library.tsv"), true);
        var archive = Snapshot.Read(Path.Combine(dir, "times.tsv"), false);
        if (library.Notice != "" || archive.Notice != "" || library.Records.Count != games.Count ||
            archive.Records.Count != 6 || !games.Keys.All(id => library.Records.ContainsKey(id.ToString())))
            throw new Exception("Invalid paired Tonight files");
        var rows = Idx.Build(library, library);
        foreach (var row in rows) {
            string[] source;
            if (!archive.Records.TryGetValue(row.d[6], out source) ||
                !row.d.Skip(3).Take(3).SequenceEqual(source.Skip(3).Take(3)))
                throw new Exception("Source or duration mismatch");
        }
        Guid selected = Guid.Empty;
        var context = new Tonight(id => games[id], id => selected = id);
        Func<string, SearchItem[]> find = q => context.Results(q, CancellationToken.None, rows).ToArray();
        var pair = find("60m #7101");
        if (pair.Length != 2 || find("60m").Length != 2 || find("90m").Length != 3 ||
            find("Northern Port").Single().Name != "North Harbor" ||
            find("59m").Single().PrimaryAction.Name != "Browse times")
            throw new Exception("Wrong time, alias, installation or hidden-game filter");
        pair[1].PrimaryAction.Action();
        if (games[selected].Name != "North Harbor Deluxe") throw new Exception("Wrong edition selected");
        var stale = games.Values.Single(g => g.Name == "Old Pier Remastered");
        if (Idx.Get(stale, library) != null || find("Old Pier").Single().PrimaryAction.Name != "Browse times")
            throw new Exception("Stale mapping");
        Console.WriteLine("Seven-game Desktop fixture passed export, alias, edition, selection and stale-link checks.");
    }
}
