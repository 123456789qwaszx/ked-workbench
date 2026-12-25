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
            desktop.ShutdownMode = ShutdownMode.OnExplicitShutdown;
            var session = Program.Session;
            var spec = session.Spec;
            var stop = new CancellationTokenSource();
            var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(400) };
            CompanionWindow? window = null;
            CompanionWindow Create(bool play)
            {
                var created = new CompanionWindow(session, play);
                created.Closed += (_,_) =>
                {
                    window = null;
                    _ = session.Request("Show");
                    timer.Start();
                };
                return created;
            }
            window = Create(spec.OpenHome);
            desktop.MainWindow = window;
            timer.Tick += (_,_) =>
            {
                if (window != null) timer.Stop();
                else if (session.OwnedGame(spec.Root) == null && !session.ActiveEditors && !session.Saving)
                    desktop.Shutdown();
            };
            desktop.Exit += (_,_) =>
            {
                timer.Stop();
                session.StopWorkspaceSave();
                session.ObservePlayer(false);
                stop.Cancel();
            };
            bool closing = false;
            Status Handle(Command cmd)
            {
                if (closing && cmd.Action is not ("Close" or "GetState") || cmd.Deadline <= Environment.TickCount64 || (cmd.Action != "GetState" || cmd.Session != null) && (cmd.Session != spec.Id || cmd.ProjectId != spec.ProjectId))
                    throw new InvalidDataException();
                string result = "ok";
                bool Blocked() => session.Saving || session.ActiveEditors || window?.Busy == true;
                if (cmd.Action is not ("CloseGame" or "Close" or "CloseToolbar" or "GetState"))
                    spec.CheckProject();
                switch(cmd.Action)
                {
                    case "GetState": break;
                    case "Active": session.LauncherActive = cmd.Value == "True"; break;
                    case "Settings":
                    case "Activate":
                        if (window == null)
                        {
                            window = Create(false);
                            desktop.MainWindow = window;
                            window.Show();
                        }
                        if (cmd.Action == "Settings") window.ShowSettings();
                        else window.ReturnToGame();
                        break;
                    case "Key":
                        if (!int.TryParse(cmd.Value,out int key) || window?.Forward(key) != true) result = "ignored";
                        break;
                    case "CloseToolbar":
                        if (window?.Busy == true || session.Saving || session.OwnedEditor("writer") != null) result = "blocked";
                        else window?.Close();
                        break;
                    case "Editor":
                        if (window == null || cmd.Value == null || session.FindTool(cmd.Value) == null) result = "blocked";
                        else window.RequestEditor(cmd.Value);
                        break;
                    case "Game":
                        result = session.EnterGame(cmd.Value).Note;
                        break;
                    case "PreviewStart":
                        result = session.Play("previewStart").Message;
                        break;
                    case "CloseGame":
                        if (Blocked() || session.OwnedGame(spec.Root)?.RequestClose() != true) result = "blocked";
                        break;
                    case "Close":
                        if (Blocked() || session.WorkspaceInUse(spec.Root)) result = "blocked";
                        else { closing = true; window?.Close(); timer.Start(); }
                        break;
                    default: result = "unsupported"; break;
                }
                return new(spec.Id,spec.ProjectId,spec.ProjectHash,spec.Root,window?.IsVisible == true,session.InspectGame(spec.Root).ToString(),
                    session.Saving,session.ActiveEditors,window?.Busy == true,result,window?.Keys,Environment.ProcessId);
            }
            _ = Ked.Workbench.Control.Listen(Wire.Pipe(spec.Settings),
                async cmd => await Dispatcher.UIThread.InvokeAsync(() => Handle(cmd)),stop.Token);
        }
        base.OnFrameworkInitializationCompleted();
    }
}
