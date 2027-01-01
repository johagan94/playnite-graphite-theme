// SDK callback contract only. The actual Playnite dialog requires a desktop smoke test.
using System;
using System.IO;
using System.Threading;
using System.Windows.Threading;
using Playnite.SDK;

internal static class ProgressTest
{
    [STAThread]
    static void Main()
    {
        string root = Path.Combine(Path.GetTempPath(), "GraphiteProgress-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        string request = Path.Combine(root, "fixture.progress");
        string log = request + ".log";
        foreach (bool cancel in new[] { true, false })
        {
            File.WriteAllText(request, "1");
            int calls = 0;
            Func<Action<GlobalProgressActionArgs>, GlobalProgressOptions, GlobalProgressResult> run =
                (action, options) => {
                    calls++;
                    if (!options.Cancelable || options.IsIndeterminate) throw new Exception("Progress options");
                    using (var source = new CancellationTokenSource())
                    {
                        if (cancel) source.Cancel();
                        var args = new GlobalProgressActionArgs(new SynchronizationContext(),
                            Dispatcher.CurrentDispatcher, source.Token);
                        action(args);
                        if (args.ProgressMaxValue != 1 || args.CurrentProgressValue != (cancel ? 0 : 1))
                            throw new Exception("Progress callback");
                        return new GlobalProgressResult(true, false, null);
                    }
                };
            Fixture.RunProgress(root, run);
            Fixture.RunProgress(root, run);
            if (calls != 1 || File.Exists(request) || File.ReadAllLines(log)[1] != (cancel ? "canceled" : "completed"))
                throw new Exception("One-shot progress request");
        }
        Console.WriteLine("Synthetic SDK cancellation, completion and one-shot checks passed.");
    }
}
