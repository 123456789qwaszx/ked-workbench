using Ked.Workbench;

namespace Kwb.Core;

public sealed partial class WorkbenchSession
{
    public Tool? FindTool(string role) => Spec.Tools.SingleOrDefault(t => t.Role == role);
    public bool SelectManuscript(string file)
    {
        var tool = FindTool("writer");
        if (tool == null || Saving || OwnedEditor("writer") != null ||
            Project().Project?.Stories.SingleOrDefault(s => s.Name == Spec.Story)?.Manuscripts.Contains(file) != true)
            return false;
        Spec.Tools[Array.IndexOf(Spec.Tools,tool)] = tool with { Target = file, Problem = null };
        return true;
    }

    public async Task<bool> Prepare(string role)
    {
        var current = FindTool(role);
        if (current == null || current.Problem != null || current.Target == null || current.Program != null) return true;
        var reply = await Request("Install",role,300000);
        if (reply?.Resolved is not { Program: not null } tool || tool.Id != current.Id ||
            tool.Target != current.Target || tool.Role != current.Role || tool.Problem != null || FindTool(role) != current) return false;
        Spec.Tools[Array.IndexOf(Spec.Tools,current)] = tool;
        return true;
    }

    public RunResult OpenTool(string role, WorkbenchView expected, PlayerReading? reading = null)
    {
        try
        {
            if (expected.Folder != Spec.Root || FindTool(role) is not { } tool || tool.Target == null || tool.Problem != null)
                return new(false,FindTool(role)?.Problem ?? "런처의 프로젝트 도구에서 편집할 대상을 선택하세요.");
            CheckSelection();
            Start.CheckPath(tool.Target);
            var story = Project().Project?.Stories.SingleOrDefault(s => s.Name == Spec.Story);
            bool matches = role switch
            {
                "writer" => story?.Manuscripts.Contains(tool.Target) == true,
                "assets" => tool.Target == Spec.Root,
                "stager" => story is { CanStage: true } && story.Folder == tool.Target,
                _ => false
            };
            if (!matches) return new(false,"열 대상이 바뀌었습니다. 런처에서 다시 확인하세요.");
            return LaunchEditor(expected,tool,tool.Target,reading);
        }
        catch (Exception e) when (ContentError(e)) { return new(false,e.Message); }
    }
}
