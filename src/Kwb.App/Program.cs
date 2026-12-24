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
            if (!first || Session.Request("Hello").GetAwaiter().GetResult()?.Result != "ok") return 3;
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
