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

    private string Fixture(string name)
    {
        var source = Path.Combine(Environment.GetEnvironmentVariable("KWB_L08")!,"fixtures",name);
        var root = temp.Sub("한글 사본 " + name);
        foreach (var file in Directory.EnumerateFiles(source,"*",SearchOption.AllDirectories))
        {
            var to = Path.Combine(root,Path.GetRelativePath(source,file));
            Directory.CreateDirectory(Path.GetDirectoryName(to)!);
            File.Copy(file,to);
        }
        return root;
    }

    private Start Sample()
    {
        var source = Path.Combine(template,"sample-project");
        foreach (var file in Directory.EnumerateFiles(source,"*",SearchOption.AllDirectories))
        {
            string dest = Path.Combine(Root,Path.GetRelativePath(source,file));
            Directory.CreateDirectory(Path.GetDirectoryName(dest)!);
            File.Copy(file,dest);
        }
        var path = Path.Combine(template,"ked-template.json");
        using var doc = JsonDocument.Parse(File.ReadAllBytes(path));
        var package = doc.RootElement;
        var manifest = new Manifest("ked-project/2",Start.NewId(),"여름 주파수",
            new(package.GetProperty("templateId").GetString()!,package.GetProperty("version").GetString()!,Binary.Capture(path).Hash,1,1));
        File.WriteAllBytes(Path.Combine(Root,"ked-project.json"),JsonSerializer.SerializeToUtf8Bytes(manifest,Wire.Json));
        return FakeProject.Spec(Root) with {
            Player = Binary.Capture(Path.GetFullPath(Path.Combine(template,package.GetProperty("executable").GetString()!))), Problem = null,
            Features = package.GetProperty("features").Deserialize<string[]>()! };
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
            var line = session.Spec.Features.Contains("schedule") ? "cy_alone_002" : "sf01_007";
            Assert.True(session.PreviewLine(Root,line).Ok);
            for (int i=0;i<100 && session.CurrentReading()?.CanReplace != true;i++) await Task.Delay(150);
            Assert.Equal(line,session.CurrentReading(true)?.Line);
            {
                var reading = session.CurrentReading(true)!;
                Assert.True(reading.CanReplace);
                Assert.Null(session.TryDisplayText(reading,"화면 수정 확인"));
                for (int i=0;i<60 && session.CurrentReading()?.Edit == 0;i++) await Task.Delay(100);
                Assert.Equal(1,session.CurrentReading()?.Edit);
                Assert.Contains("반영됨",session.CurrentReading()!.Message);
                Assert.NotNull(session.TryDisplayText(reading,"이전 줄"));
            }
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
        string target = KedProject.Target(session.Spec.Root,"stager");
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
        string ToolPath(string variable) => Environment.GetEnvironmentVariable(variable)
            ?? throw new InvalidOperationException(variable);
        Binary FileAt(string variable) => Binary.Capture(ToolPath(variable));
        return spec with { Tools = [
            new("writer","ked-story-director","스토리","0.14.1",FileAt("KWB_WRITER"),null,null),
            new("assets","ked-story-assets","리소스","0.7.0",FileAt("KWB_ASSETS"),null,null),
            new("stager","ked-story-tools","연출","0.4.1",FileAt("KWB_STAGER"),null,FileAt("KWB_COMPOSER"))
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
        var root = Fixture("classic");
        var spec = FakeProject.Spec(root) with { Tools = WithEditors().Tools };
        var starter = new FakeStarter();
        var session = new WorkbenchSession(spec,starter);
        string? note = null;
        session.SaveStatus = message => note = message;
        var open = session.OpenTool("writer",session.Workbench());
        Assert.True(open.Ok,open.Reason);
        string path = KedProject.Target(root,"writer");
        var wire = new Ked.Workspace.WorkspaceWire(starter.EditorSession!, "writer",path);
        using var stop = new CancellationTokenSource();
        var assembly = System.Reflection.Assembly.LoadFrom(Path.Combine(Path.GetDirectoryName(spec.Tools[0].Program!.Path)!,"Vn.Authoring.dll"));
        var load = assembly.GetType("Vn.Authoring.Serialization.ProjectStore")!.GetMethod("Load")!;
        var export = assembly.GetType("Vn.Authoring.Serialization.DirectorSave")!.GetMethod("ExportCopy")!;
        int exports = 0;
        var server = wire.Serve(["export"], call =>
        {
            Assert.Equal(exports+1,call.Revision);
            Assert.True(session.Saving);
            Assert.True(session.WorkspaceInUse(root));
            var copy = Path.Combine(root,".ked",call.Value!,"copy");
            var chapter = Path.Combine(copy,"story/chapters/sf_00000001.vnstory.json");
            File.WriteAllText(chapter,File.ReadAllText(chapter).Replace("두 장","세 장"));
            var manifest = KedProject.Target(copy,"writer");
            var result = load.Invoke(null,[manifest])!;
            var project = result.GetType().GetProperty("Project")!.GetValue(result);
            export.Invoke(null,[manifest,project,spec.ProjectHash,false]);
            if (++exports == 1)
            {
                var stage = Path.Combine(copy,"story/staging/z_depart_room.yarn");
                File.WriteAllText(stage,File.ReadAllText(stage).Replace("demo_001","missing_001"));
            }
            return Task.FromResult("completed");
        },stop.Token);
        try
        {
            var port = new Ked.Workspace.WorkspaceWire(starter.EditorSession!+"-save","save",path);
            var line = "demo_001";
            var original = File.ReadAllBytes(Path.Combine(root,"game/script/z_depart_room.yarn"));
            var failed = port.Create("save",line,1,50000);
            Assert.Equal("failed",(await port.Send(failed))?.Result);
            Assert.Equal("duplicate",(await port.Send(failed))?.Result);
            Assert.False(File.Exists(Path.Combine(root,"story/.ked-sync.json")));
            Assert.Equal(original,File.ReadAllBytes(Path.Combine(root,"game/script/z_depart_room.yarn")));
            var answer = await port.Send(port.Create("save",line,2,50000));
            Assert.True(answer?.Result is "saved" or "review",answer?.Result+" "+note);
            Assert.Equal("rejected",(await port.Send(port.Create("save",line,1,50000)))?.Result);
            Assert.Equal(2,exports);
            StorySync.CheckCurrent(root);
            var game = File.ReadAllText(Path.Combine(root,"game/script/z_depart_room.yarn"));
            Assert.Contains("세 장",game);
            Assert.Contains("shot_zoom",game);
            Assert.Contains("shot_reset_all",game);
            Assert.Equal(File.ReadAllBytes(Path.Combine(root,"story/exported/yarn/a_arrive_room.yarn")),
                File.ReadAllBytes(Path.Combine(root,"game/script/a_arrive_room.yarn")));
        }
        finally { session.StopWorkspaceSave(); stop.Cancel(); await server; }
    }
    [InstalledFact]
    public void L08FixturesAndLateDisplay()
    {
        var empty = Fixture("empty");
        var spec = FakeProject.Spec(empty);
        var session = new WorkbenchSession(spec);
        Assert.False(session.OpenTool("writer",session.Workbench()).Ok);
        Assert.False(session.Play("studioHome").Ok);
        Assert.Empty(Directory.GetDirectories(empty));
        var dialogue = Fixture("dialogue");
        var classic = Fixture("classic");
        var cycle = Fixture("cycle");
        foreach (var folder in new[]{dialogue,classic,cycle})
        {
            StorySync.CheckCurrent(folder);
            new DistributionStory(folder).Inspect(false);
        }
        var first = FakeProject.Spec(dialogue);
        var next = FakeProject.Spec(classic);
        var request = new ReadingRequest(Start.NewId(),first.ProjectId,"line:demo_001",null,"previewLine",true);
        using var previous = new ReadingChannel(dialogue,request);
        var late = new DisplayReport(2,previous.Ticket.Split(':')[1],first.ProjectId,request.Id,1,
            request.Line,"previewLine",true,0,null,1234);
        previous.Dispose();
        using var current = new ReadingChannel(classic,request with { Id = Start.NewId(), ProjectId = next.ProjectId });
        current.Attach(new FakeStarter().Start("","",[]).Process!);
        current.Receive(late);
        Assert.Null(current.Read().Report);
        Assert.False(current.Queue(request.Id,1,0,"덮어쓰기"));
        Assert.Contains("두 장",File.ReadAllText(Path.Combine(classic,"story/chapters/sf_00000001.vnstory.json")));
        var schedule = Path.Combine(cycle,"game/cycle/schedule.json");
        File.WriteAllText(schedule,File.ReadAllText(schedule).Replace("ch_open","unknown"));
        Assert.Throws<InvalidDataException>(()=>new DistributionStory(cycle).Inspect(false));
    }
    [InstalledFact]
    public void L08DisplayAndStudioArguments()
    {
        var examples = Path.Combine(Environment.GetEnvironmentVariable("KWB_L08")!,"examples");
        using var display = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(examples,"display.json")));
        foreach (var item in display.RootElement.GetProperty("cases").EnumerateArray())
        {
            var pending = item.GetProperty("consumed").GetBoolean() ? null :
                display.RootElement.GetProperty("pending").Deserialize<DisplayReport>(Wire.Json);
            var reply = item.GetProperty("reply").Deserialize<DisplayReport>(Wire.Json)!;
            Assert.Equal(item.GetProperty("accept").GetBoolean(),reply.TryConsume(ref pending));
            Assert.False(reply.TryConsume(ref pending));
        }
        var root = Fixture("classic");
        var spec = FakeProject.Spec(root) with { Player = Binary.Capture(Environment.GetEnvironmentVariable("KWB_WRITER")!),
            Problem = null, Features = ["studioHome","previewStart","previewLine","seek","stand","display"] };
        using var cli = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(examples,"cli.json")));
        foreach (var entry in cli.RootElement.EnumerateArray().Where(x=>x.GetProperty("accept").GetBoolean() &&
            !x.GetProperty("distribution").GetBoolean()))
        {
            var args = entry.GetProperty("argv").Deserialize<string[]>()!;
            args[1] = root;
            var starter = new FakeStarter();
            var session = new WorkbenchSession(spec,starter);
            var play = args[3] switch
            {
                "stand" => session.Play("stand",stand:new("actor",null,null,"room",null)),
                "seek" => session.PreviewLine(root,"demo_001",600000),
                "previewLine" => session.PreviewLine(root,"demo_001"),
                _ => session.Play(args[3])
            };
            Assert.True(play.Ok,play.Message);
            Assert.Equal(args,Assert.Single(starter.Arguments));
            session.ObservePlayer(false);
        }
    }
}
