using Avalonia;
using Ked.Workbench;
using Kwb.Core;

namespace Kwb.App;

internal static class Program
{
    internal static WorkbenchSession Session { get; private set; } = null!;

    [STAThread]
    public static int Main(string[] args)
    {
        if (args is not ["--session", var path]) return 2;
        try
        {
            string? ticket = Environment.GetEnvironmentVariable(Start.Ticket);
            Environment.SetEnvironmentVariable(Start.Ticket, null);
            var spec = Start.Read(path, ticket);
            Session = new(spec);
            using var mutex = new Mutex(false, Wire.Pipe(spec.Settings) + "-owner", out bool first);
            if (!first)
            {
                var pipe = Wire.Pipe(spec.Settings);
                var current = Control.Send(pipe,new(2,null,null,Start.NewId(),"GetState",new())).GetAwaiter().GetResult();
                if (current == null || current.ProjectId != spec.ProjectId || current.ProjectHash != spec.ProjectHash ||
                    !string.Equals(current.Root,spec.Root,StringComparison.OrdinalIgnoreCase)) return 3;
                var active = Control.Send(pipe,new(2,current.Session,current.ProjectId,Start.NewId(),"Activate",new()));
                return active.GetAwaiter().GetResult()?.Result == "ok" ? 0 : 3;
            }
            using var lease = WorkbenchSession.Claim(spec);
            return AppBuilder.Configure<App>().UsePlatformDetect().WithInterFont().LogToTrace()
                .StartWithClassicDesktopLifetime([]);
        }
        catch (Exception e)
        {
            Console.Error.WriteLine(e.Message);
            return 1;
        }
    }
}
