using Ked.Workbench;
namespace Kwb.Core;

public sealed partial class WorkbenchSession(Start spec, IProcessStarter? starter = null)
{
    private readonly IProcessStarter _starter = starter ?? new SystemProcessStarter();
    public Start Spec { get; } = spec;
    public Task<Status?> Request(string action, string? value = null, int timeout = 3000) =>
        Control.Send(Wire.Pipe(Spec.Settings, true), new(Spec.Id, action, value), timeout);

    public static FileStream Claim(Start start)
    {
        start.Validate();
        CastingBatch.RequireRecovered(start.Root);
        return new FileStream(Path.Combine(start.Root, ".ked-workbench.lock"), FileMode.CreateNew,
            FileAccess.ReadWrite, FileShare.None, 1, FileOptions.DeleteOnClose);
    }
}
