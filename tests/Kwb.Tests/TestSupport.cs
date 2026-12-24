using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;

namespace Kwb.Core.Tests;

/// <summary>시험마다 쓰고 버리는 폴더.</summary>
internal sealed class TempFolder : IDisposable
{
    public TempFolder()
    {
        Root = Path.Combine(Path.GetTempPath(), "kl-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Root);
    }

    public string Root { get; }

    public string Sub(string name)
    {
        string path = Path.Combine(Root, name);
        Directory.CreateDirectory(path);
        return path;
    }

    public void Dispose()
    {
        try
        {
            Directory.Delete(Root, recursive: true);
        }
        catch (IOException)
        {
            // 임시 폴더다 — 남아도 시험의 결과와 상관없다.
        }
    }
}
internal static class FakeProject
{
    /// <summary>프로젝트의 뿌리를 세운다 — <c>ked-project.json</c>만. 폴더의 경로를 돌려준다.</summary>
    public static string Make(string parent, string folderName = "작품", string? name = "지어낸 작품", string? player = null)
    {
        string project = Path.Combine(parent, folderName);
        Directory.CreateDirectory(project);

        string nameLine = name is null ? string.Empty : $$""", "name": "{{name}}" """;
        string playerLine = player is null ? string.Empty : $$""", "player": "{{player}}" """;
        File.WriteAllText(Path.Combine(project, KedProject.FileName), $$"""{ "format": "ked-project/1"{{nameLine}}{{playerLine}} }""");
        return project;
    }

    /// <summary>이야기 하나를 더한다 — 원고 · 연출 층 · 게임 쪽의 진행 JSON을 고른 대로. 이야기 폴더를 돌려준다.</summary>
    public static string AddStory(string project, string story, bool manuscript = true, bool staging = false, bool game = false)
    {
        string folder = Path.Combine(project, KedProject.StoriesFolderName, story);
        Directory.CreateDirectory(folder);

        if (manuscript)
        {
            File.WriteAllText(Path.Combine(folder, story + KedProject.ManuscriptSuffix), "{}");
        }

        if (staging)
        {
            Directory.CreateDirectory(Path.Combine(folder, KedProject.StagingFolderName));
        }

        if (game)
        {
            string gameFolder = Path.Combine(project, KedProject.GameFolderName, KedProject.GameStoryFolderName, story);
            Directory.CreateDirectory(gameFolder);
            File.WriteAllText(Path.Combine(gameFolder, story + "_01.progression.json"), "{}");
        }

        return folder;
    }

    /// <summary>몸짓 저작본 하나를 더한다 — 파일의 경로를 돌려준다.</summary>
    public static string AddMotions(string project, string name = "cards")
    {
        string folder = Path.Combine(project, KedProject.MotionsFolderName);
        Directory.CreateDirectory(folder);

        string file = Path.Combine(folder, name + KedProject.MotionAuthoringSuffix);
        File.WriteAllText(file, "{}");
        return file;
    }
}

internal sealed class FakeStarter : IProcessStarter
{
    public EditorPresence Presence { get; set; }
    public EditorPresence InspectEditor(string executable, out int[] ids)
    {
        ids = Presence == EditorPresence.ProcessOnly ? [123, 456] : [];
        return Presence;
    }

    public string? StudioTicket { get; private set; }
    public StartResult StartStudioPlayer(string fileName, string workingDirectory, IReadOnlyList<string> arguments, string? ticket)
    {
        StudioTicket = ticket;
        return Start(fileName, workingDirectory, arguments);
    }

    public List<(string File, string Directory)> Started { get; } = [];

    /// <summary>켤 때 넘긴 인자 — <see cref="Started"/>와 같은 차례.</summary>
    public List<IReadOnlyList<string>> Arguments { get; } = [];
    public string? EditorSession { get; private set; }
    public StartResult StartEditor(string file, string directory, IReadOnlyList<string> arguments, string session)
    {
        EditorSession = session;
        return Start(file, directory, arguments);
    }

    public List<string> Opened { get; } = [];

    /// <summary>켠 프로세스가 곧바로 끝난 것으로 보이게 한다 — 꺼 두면 아직 도는 것이다(켜지는 중).</summary>
    public bool ExitsAtOnce { get; set; }
    public Func<bool>? CloseRequested { get; set; }

    /// <summary>켜지 못한 까닭 — 있으면 켜지 않는다.</summary>
    public string? Problem { get; set; }

    public StartResult Start(string fileName, string workingDirectory, IReadOnlyList<string> arguments)
    {
        if (Problem is { } problem)
        {
            return new StartResult(null, problem);
        }

        Started.Add((fileName, workingDirectory));
        Arguments.Add(arguments);
        return new StartResult(new FakeProcess(this), null);
    }

    public string? Open(string url)
    {
        Opened.Add(url);
        return null;
    }

    private sealed class FakeProcess(FakeStarter starter) : IStartedProcess
    {
        public int Id => 1234;
        public bool HasExited => starter.ExitsAtOnce;
        public bool RequestClose() => starter.CloseRequested?.Invoke() ?? false;
    }
}
