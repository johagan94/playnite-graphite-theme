// Development fixture only. Never package with the desktop theme.
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Playnite.SDK;
using Playnite.SDK.Events;
using Playnite.SDK.Models;
using Playnite.SDK.Plugins;

public sealed class Fixture : GenericPlugin
{
    public override Guid Id { get { return new Guid("64eaa3d4-135a-446c-9b8b-f92131ad559f"); } }
    public Fixture(IPlayniteAPI api) : base(api) {
        Properties = new GenericPluginProperties { HasSettings = false };
    }
    // Optional one-shot SDK progress dialog in an isolated profile only.
    // No metadata providers or library operations occur in the timed workload.
    internal static void RunProgress(string root,
        Func<Action<GlobalProgressActionArgs>, GlobalProgressOptions, GlobalProgressResult> run)
    {
        string request = Path.Combine(root, "fixture.progress");
        if (!File.Exists(request)) return;
        int seconds;
        if (!Int32.TryParse(File.ReadAllText(request).Trim(), out seconds) ||
            seconds < 1 || seconds > 300) throw new InvalidDataException("Invalid QA duration");
        File.Delete(request);
        string log = Path.Combine(root, "fixture.progress.log");
        File.WriteAllText(log, "started " + seconds + "s" + Environment.NewLine);
        bool canceled = false;
        var options = new GlobalProgressOptions("Graphite QA", true) { IsIndeterminate = false };
        var result = run(progress => {
            progress.ProgressMaxValue = seconds;
            for (int i = 0; i < seconds; i++) {
                progress.Text = String.Format("Graphite QA   {0} / {1} s", i, seconds);
                if (progress.CancelToken.WaitHandle.WaitOne(1000)) {
                    canceled = true;
                    return;
                }
                progress.CurrentProgressValue = i + 1;
            }
        }, options);
        string state = result.Error != null ? "error " + result.Error.GetType().Name :
                       canceled || result.Canceled ? "canceled" : "completed";
        File.AppendAllText(log, state + Environment.NewLine);
    }
    internal static Game[] ReadTonight(string root)
    {
        var rows = File.ReadAllLines(Path.Combine(root, "fixture.tonight")).Select(line => {
            var fields = line.Split('\t');
            Guid id;
            if (fields.Length != 3 || !Guid.TryParseExact(fields[0], "D", out id) || id == Guid.Empty ||
                String.IsNullOrWhiteSpace(fields[1]) ||
                !new[] { "ready", "hidden", "uninstalled" }.Contains(fields[2]))
                throw new InvalidDataException("Invalid Tonight game");
            return new Game {
                Id = id, Name = fields[1], Hidden = fields[2] == "hidden",
                IsInstalled = fields[2] != "uninstalled"
            };
        }).ToArray();
        if (rows.Length != 7 || rows.Select(g => g.Id).Distinct().Count() != rows.Length)
            throw new InvalidDataException("Invalid Tonight fixture");
        return rows;
    }
    public override void OnApplicationStarted(OnApplicationStartedEventArgs args)
    {
        string root = Path.GetFullPath(PlayniteApi.Paths.ConfigurationPath);
        string db = Path.GetFullPath(PlayniteApi.Database.DatabasePath);
        if (!Path.GetFileName(root).StartsWith("GraphiteQA-") ||
            !File.Exists(Path.Combine(root, "fixture.only")) ||
            !String.Equals(Path.Combine(root, "library"), db, StringComparison.OrdinalIgnoreCase)) return;
        Application.Current.Dispatcher.BeginInvoke(new Action(delegate {
            try {
                bool empty = PlayniteApi.Database.Games.Count == 0;
                if (empty && File.Exists(Path.Combine(root, "fixture.tonight"))) {
                    foreach (var game in ReadTonight(root)) {
                        var expected = game.Id;
                        PlayniteApi.Database.Games.Add(game);
                        if (PlayniteApi.Database.Games.Get(expected) == null)
                            throw new InvalidDataException("Playnite changed a fixture ID");
                    }
                } else if (empty) {
                    PlayniteApi.Database.Games.Add(new Game {
                        Name = "A Long Journey Beyond the Horizon — The Complete Collection",
                        Description = "A synthetic library entry for checking wrapping, scores and contrast. No cover has been assigned.",
                        CriticScore = 86, CommunityScore = 72, UserScore = 95
                    });
                    PlayniteApi.Database.Games.Add(new Game { Name = "Empty record" });
                }
                File.WriteAllLines(Path.Combine(root, "fixture.ids"),
                    PlayniteApi.Database.Games.OrderBy(g => g.Name).Select(g => g.Id.ToString()));
                var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
                timer.Tick += delegate {
                    timer.Stop();
                    try {
                        var view = (FrameworkElement)Application.Current.MainWindow.Content;
                        var img = new RenderTargetBitmap((int)view.ActualWidth, (int)view.ActualHeight, 96, 96, PixelFormats.Pbgra32);
                        img.Render(view);
                        var enc = new PngBitmapEncoder();
                        enc.Frames.Add(BitmapFrame.Create(img));
                        using (var output = File.Create(Path.Combine(root,"fixture.png"))) enc.Save(output);
                    } catch (Exception e) { File.WriteAllText(Path.Combine(root,"fixture.error"), e.Message); }
                    try { RunProgress(root, (action, options) => PlayniteApi.Dialogs.ActivateGlobalProgress(action, options)); }
                    catch (Exception ex) { File.WriteAllText(Path.Combine(root, "fixture.progress.error"), ex.Message); }
                };
                timer.Start();
            } catch (Exception e) { File.WriteAllText(Path.Combine(root,"fixture.error"),e.Message); }
        }));
    }
}
