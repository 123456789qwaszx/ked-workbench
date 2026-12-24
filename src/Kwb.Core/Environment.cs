namespace Kwb.Core;

public static class ToolsFile
{
    public const string WriterRole = "writer", AssetsRole = "assets", StagerRole = "stager", PlayerRole = "player";
}

public enum GameState { Closed, Starting, Running, Unknown }
public sealed record RunResult(bool Ok, string? Reason = null);
public sealed record WorkbenchView(string Folder)
{
    public static readonly (string,string)[] Order = [("writer","스토리"),("assets","리소스"),("stager","연출")];
}

public sealed partial class WorkbenchSession
{
    public bool Suspended { get; set; }
    public bool LauncherActive { get; set; }
    private bool _follow = spec.Follow;
    public bool FollowPlayer
    {
        get => _follow;
        set { _follow = value; _ = Request("Follow",value.ToString()); ResetFollow(); }
    }
    partial void ResetFollow();
    public Action<string>? SaveStatus { get; set; }
    public Func<string,Task<bool>>? ConfirmBackup { get; set; }
    public bool Saving { get; private set; }
    public WorkbenchView Workbench() => new(Spec.Root);
}
