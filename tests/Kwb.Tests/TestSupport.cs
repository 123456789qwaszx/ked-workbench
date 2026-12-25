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
    public static string Make(string parent, string folderName = "작품", string name = "지어낸 작품")
    {
        var root = Directory.CreateDirectory(Path.Combine(parent,folderName)).FullName;
        Directory.CreateDirectory(Path.Combine(root,".ked"));
        Spec(root,name);
        return root;
    }

    public static Ked.Workbench.Start Spec(string root,string name = "작품")
    {
        var file = Path.Combine(root,"ked-project.json");
        if (!File.Exists(file))
        {
            var manifest = new Ked.Workbench.Manifest("ked-project/2",Ked.Workbench.Start.NewId(),name,
                new("ked-template-classic","0.7.2",new string('a',64),1,1));
            File.WriteAllBytes(file,System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(manifest,Ked.Workbench.Wire.Json));
        }
        using var doc = System.Text.Json.JsonDocument.Parse(File.ReadAllBytes(file));
        return new(2,Ked.Workbench.Start.NewId(),Ked.Workbench.Start.Now+60,root,
            doc.RootElement.GetProperty("projectId").GetString()!,Ked.Workbench.Binary.Capture(file).Hash,
            root,true,false,null,[],"Player 없음",new[]{"writer","assets","stager"}.Select(role =>
                new Ked.Workbench.Tool(role,role,role,"1.0.0",null,"설치 필요",null)).ToArray());
    }

    public static void AddManuscript(string root)
    {
        Directory.CreateDirectory(Path.Combine(root,"story"));
        File.WriteAllText(KedProject.Target(root,"writer"),"{}");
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
