namespace Kwb.Core;
public sealed partial class WorkbenchSession
{
    public IStartedProcess? OwnedEditor(string role) => null;
    public Task<string> ContactEditor(string role,string action) => Task.FromResult("closed");
    public Task<string?> FollowPlayerLine() => Task.FromResult<string?>(null);
    public RunResult OpenTool(string role,WorkbenchView expected) => new(false);
    public Task<string> LocateStage(PlayerReading reading) => Task.FromResult("연출 연결을 확인하세요.");
    public void StopWorkspaceSave() { }
}
