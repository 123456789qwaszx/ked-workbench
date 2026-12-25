using Ked.Workbench;

namespace Kwb.Core;

public sealed partial class WorkbenchSession
{
    public Tool? FindTool(string role) => Spec.Tools.SingleOrDefault(t => t.Role == role);
    public async Task<bool> Prepare(string role)
    {
        var current = FindTool(role);
        if (current == null) return false;
        if (current.Program != null && File.Exists(current.Program.Path)) return true;
        var reply = await Request("Install",role,300000);
        if (reply?.Root != Spec.Root || reply.ProjectHash != Spec.ProjectHash || reply.Resolved is not { Program: not null } tool || tool.Id != current.Id ||
            tool.Role != current.Role || tool.Problem != null || FindTool(role) != current) return false;
        try { CheckSelection(); tool.Validate(); }
        catch (Exception e) when (ContentError(e)) { return false; }
        Spec.Tools[Array.IndexOf(Spec.Tools,current)] = tool;
        return true;
    }

    public RunResult OpenTool(string role, WorkbenchView expected, PlayerReading? reading = null)
    {
        try
        {
            if (expected.Folder != Spec.Root || FindTool(role) is not { } tool || tool.Problem != null)
                return new(false,FindTool(role)?.Problem ?? "런처에서 도구를 확인하세요.");
            CheckSelection();
            var path = KedProject.Target(Spec.Root, role);
            if (role == "writer" && !File.Exists(path))
                return new(false,"런처에서 최초 원고를 생성하거나 기존 원고를 복구하세요.");
            return LaunchEditor(expected,tool,path,reading);
        }
        catch (Exception e) when (ContentError(e)) { return new(false,e.Message); }
    }
}
