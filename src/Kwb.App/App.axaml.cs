using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using Ked.Workbench;

namespace Kwb.App;

public sealed partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var session = Program.Session;
            var spec = session.Spec;
            var window = new Window { Title = "KED Studio", Content = new TextBlock { Text = spec.Name } };
            desktop.MainWindow = window;
            var stop = new CancellationTokenSource();
            desktop.Exit += (_,_) => stop.Cancel();
            _ = Ked.Workbench.Control.Listen(Wire.Pipe(spec.Settings), async cmd =>
                await Dispatcher.UIThread.InvokeAsync(() =>
                {
                    if (cmd.Action != "GetState" && cmd.Session != spec.Id) throw new InvalidDataException();
                    if (cmd.Action == "Activate") window.Activate();
                    return new Status(spec.Id, spec.Root, window.IsVisible, "Closed", false, false, false, Pid: Environment.ProcessId);
                }), stop.Token);
        }
        base.OnFrameworkInitializationCompleted();
    }
}
