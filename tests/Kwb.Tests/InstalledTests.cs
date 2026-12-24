using Ked.Workbench;
using System.Text.Json;
namespace Kwb.Core.Tests;

public sealed class InstalledFactAttribute : FactAttribute
{
    public InstalledFactAttribute()
    {
        if (Environment.GetEnvironmentVariable("KWB_CLASSIC") == null) Skip = "Set KWB_CLASSIC to a Classic template folder";
    }
}

public sealed class InstalledTests : IDisposable
{
    private readonly TempFolder temp = new();
    private string Root => temp.Root;
    private readonly string template = Environment.GetEnvironmentVariable("KWB_CLASSIC")!;
    public void Dispose() => temp.Dispose();

    private Start Sample()
    {
        var source = Path.Combine(template,"sample-project");
        foreach (var file in Directory.EnumerateFiles(source,"*",SearchOption.AllDirectories))
        {
            string dest = Path.Combine(Root,Path.GetRelativePath(source,file));
            Directory.CreateDirectory(Path.GetDirectoryName(dest)!);
            File.Copy(file,dest);
        }
        string story = "summer_frequency";
        var pin = new TemplateBinding(TemplateBinding.Protocol,Start.NewId(),Start.NewId(),"ked-template-classic",
            "0.7.2",new string('a',64),1,1,story);
        string json = JsonSerializer.Serialize(pin,PlayerTemplate.Json);
        var fileName = Path.Combine(Root,"ked-player.json");
        File.WriteAllText(fileName,json);
        return new(1,Start.NewId(),Start.Now+60,Root,"여름 주파수",story,Root,true,"Classic","",null,
            Binary.Capture(Path.Combine(template,"Player","KedPlayer.exe")),["previewLine","seek","stand","replaceText","dialogue"],
            json,Binary.Capture(fileName).Hash,[]);
    }

    [InstalledFact]
    public async Task RealTitle()
    {
        var starter = new PreviewStarter();
        var session = new WorkbenchSession(WithEditors(),starter);
        session.ObservePlayer(true);
        try
        {
            var play = session.Play("studioHome");
            Assert.True(play.Ok,play.Message);
            for (int i=0;i<150 && session.PositionLabel(session.InspectGame(Root)).Label != "게임 홈 표시 확인";i++)
                await Task.Delay(200);
            Assert.Equal(GameState.Running,session.InspectGame(Root));
            Assert.Equal("게임 홈 표시 확인",session.PositionLabel(GameState.Running).Label);
            Assert.False(session.Play("story").Ok);
            var line = DistributionStory.DialogueExample(Root,"summer_frequency");
            Assert.NotNull(line);
            Assert.True(session.PreviewLine(Root,"summer_frequency",line).Ok);
            for (int i=0;i<100 && session.CurrentReading()?.Line == null;i++) await Task.Delay(150);
            Assert.Equal(line,session.CurrentReading(true)?.Line);
            await StagePreview(session,starter.Editor,line);
        }
        finally
        {
            if (session.OwnedGame(Root) is { } game)
            {
                game.RequestClose();
                for(int i=0;i<50 && !game.HasExited;i++) await Task.Delay(100);
                Assert.True(game.HasExited);
            }
            session.ObservePlayer(false);
        }
    }
    private sealed class PreviewStarter : IProcessStarter
    {
        internal readonly FakeStarter Editor = new();
        public StartResult Start(string file,string dir,IReadOnlyList<string> args) => throw new NotSupportedException();
        public string? Open(string url) => throw new NotSupportedException();
        public StartResult StartStudioPlayer(string file,string dir,IReadOnlyList<string> args,string? ticket)
            => new SystemProcessStarter().StartStudioPlayer(file,dir,args,ticket);
        public StartResult StartEditor(string file,string dir,IReadOnlyList<string> args,string id)
            => Editor.StartEditor(file,dir,args,id);
    }

    private static async Task StagePreview(WorkbenchSession session,FakeStarter starter,string line)
    {
        var current = session.CurrentReading(true)!;
        Assert.Contains("바뀌었습니다",await session.LocateStage(current with { Revision = current.Revision + 1 }));
        Assert.Contains("연출 열기 요청",await session.LocateStage(current));
        string target = session.FindTool("stager")!.Target!;
        var wire = new Ked.Workspace.WorkspaceWire(starter.EditorSession!, "stager",target);
        using var stop = new CancellationTokenSource();
        var calls = new List<(string,string?)>();
        var server = wire.Serve(["hello","locate","follow"],call =>
        {
            calls.Add((call.Command,call.Value));
            return Task.FromResult("completed");
        },stop.Token);
        try
        {
            session.Suspended = true;
            Assert.Null(await session.FollowPlayerLine());
            Assert.Empty(calls);
            session.Suspended = false;
            Assert.Null(await session.FollowPlayerLine());
            Assert.Null(await session.FollowPlayerLine());
            Assert.Equal(("follow",line),Assert.Single(calls));
            Assert.Contains("연출 이동 확인",await session.LocateStage(session.CurrentReading(true)!));
            Assert.Equal(("locate",line),calls.Last());
            var port = new Ked.Workspace.WorkspaceWire(starter.EditorSession!+"-play","stagePreview",target);
            Assert.Equal("failed",(await port.Send(port.Create("preview","missing",1)))?.Result);
            Assert.Equal("sent",(await port.Send(port.Create("preview",line,2)))?.Result);
            Assert.Equal("rejected",(await port.Send(port.Create("preview",line,2)))?.Result);
        }
        finally { session.StopWorkspaceSave(); stop.Cancel(); await server; }
    }
    private Start WithEditors()
    {
        var spec = Sample();
        var tools = Path.GetFullPath(Path.Combine(template,"../../../tools"));
        string folder = Path.Combine(Root,"stories",spec.Story!);
        Binary FileAt(string relative) => Binary.Capture(Path.GetFullPath(Path.Combine(tools,relative)));
        return spec with { Tools = [
            new("writer","ked-story-director","스토리","0.14.1",Path.Combine(folder,spec.Story+".vnproject.json"),
                FileAt("ked-story-director/0.14.1/StoryDirector.exe"),null),
            new("assets","ked-story-assets","리소스","0.7.0",Root,FileAt("ked-story-assets/0.7.0/KedStoryAssets.exe"),null),
            new("stager","ked-story-tools","연출","0.4.1",folder,FileAt("ked-story-tools/0.4.1/St.App.exe"),null,
                FileAt("ked-story-tools/0.4.1/st.exe"))
        ] };
    }

    [InstalledFact]
    public async Task RealEditors()
    {
        var session = new WorkbenchSession(WithEditors());
        foreach (var tool in session.Spec.Tools)
        {
            var result = session.OpenTool(tool.Role, session.Workbench());
            Assert.True(result.Ok,result.Reason);
            var process = session.OwnedEditor(tool.Role)!;
            try
            {
                var reply = await session.ContactEditor(tool.Role,"hello");
                Assert.True(reply == "completed" || tool.Role == "stager" && reply == "preparing",tool.Role+" "+reply);
            }
            finally
            {
                process.RequestClose();
                for (int i=0;i<80 && !process.HasExited;i++) await Task.Delay(100);
                Assert.True(process.HasExited,tool.Role);
            }
        }
        session.StopWorkspaceSave();
    }
    [InstalledFact]
    public async Task SaveWithRealComposer()
    {
        var spec = WithEditors();
        var starter = new FakeStarter();
        var session = new WorkbenchSession(spec,starter);
        string? note = null;
        session.SaveStatus = message => note = message;
        var open = session.OpenTool("writer",session.Workbench());
        Assert.True(open.Ok,open.Reason);
        string path = spec.Tools[0].Target!;
        var wire = new Ked.Workspace.WorkspaceWire(starter.EditorSession!, "writer",path);
        using var stop = new CancellationTokenSource();
        var server = wire.Serve(["export"], call =>
            Task.FromResult(File.Exists(Path.Combine(Root,".ked-cast-"+call.Value,"copy",Path.GetRelativePath(Root,path)))
                ? "completed" : "rejected"),stop.Token);
        try
        {
            var port = new Ked.Workspace.WorkspaceWire(starter.EditorSession!+"-save","save",path);
            var line = DistributionStory.DialogueExample(Root,spec.Story!);
            var answer = await port.Send(port.Create("save",line,1,50000));
            Assert.True(answer?.Result is "saved" or "review",answer?.Result+" "+note);
            Assert.Equal("rejected",(await port.Send(port.Create("save",line,1,50000)))?.Result);
            StorySync.CheckCurrent(Root,spec.Story!);
        }
        finally { session.StopWorkspaceSave(); stop.Cancel(); await server; }
    }
}
