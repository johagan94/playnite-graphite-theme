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
    public override void OnApplicationStarted(OnApplicationStartedEventArgs args)
    {
        string root = Path.GetFullPath(PlayniteApi.Paths.ConfigurationPath);
        string db = Path.GetFullPath(PlayniteApi.Database.DatabasePath);
        if (!Path.GetFileName(root).StartsWith("GraphiteQA-") ||
            !File.Exists(Path.Combine(root, "fixture.only")) ||
            !String.Equals(Path.Combine(root, "library"), db, StringComparison.OrdinalIgnoreCase)) return;
        Application.Current.Dispatcher.BeginInvoke(new Action(delegate {
            try {
                if (PlayniteApi.Database.Games.Count == 0) {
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
                };
                timer.Start();
            } catch (Exception e) { File.WriteAllText(Path.Combine(root,"fixture.error"),e.Message); }
        }));
    }
}
