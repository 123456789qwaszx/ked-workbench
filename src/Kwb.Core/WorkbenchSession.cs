using Ked.Workbench;
namespace Kwb.Core;

public sealed partial class WorkbenchSession(Start spec, IProcessStarter? starter = null)
{
    private readonly IProcessStarter _starter = starter ?? new SystemProcessStarter();
    public Manifest Manifest { get; } = spec.CheckProject();
    public Start Spec { get; } = spec;
    public Task<Status?> Request(string action, string? value = null, int timeout = 3000) =>
        Control.Send(Wire.Pipe(Spec.Settings, true), new(2,Spec.Id,Spec.ProjectId,Start.NewId(),action,new(value)), timeout);

    public static IDisposable Claim(Start start)
    {
        start.Validate();
        CastingBatch.RequireRecovered(start.Root);
        // 빈 작품도 조회만으로 디렉터리를 만들지 않고 동일 루트의 두 번째 제어자를 막는다.
        var root = OperatingSystem.IsWindows() ? start.Root.ToUpperInvariant() : start.Root;
        var owner = new Mutex(false,Wire.Pipe(root) + "-project",out bool first);
        if (first) return owner;
        owner.Dispose();
        throw new IOException("이미 열린 작업 공간입니다.");
    }
}
