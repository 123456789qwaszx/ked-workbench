using Ked.Workbench;
using Kwb.Core;

namespace Kwb.Tests;

public sealed class HostTests : IDisposable
{
    readonly string root = Directory.CreateTempSubdirectory().FullName;
    public void Dispose() => Directory.Delete(root,true);
    Start Spec()
    {
        return Kwb.Core.Tests.FakeProject.Spec(root);
    }

    [Fact]
    public void ExclusiveProject()
    {
        var spec = Spec();
        using var first = WorkbenchSession.Claim(spec);
        Assert.Throws<IOException>(() => WorkbenchSession.Claim(spec));
        Assert.Throws<InvalidDataException>(() => (spec with { Expires = 0 }).Validate());
        Assert.Throws<InvalidDataException>(() => (spec with { ProjectId = Start.NewId() }).Validate());
    }

    [Fact]
    public async Task ReverseRequestWhileSaving()
    {
        var spec = Spec();
        using var stop = new CancellationTokenSource();
        var main = Wire.Pipe(root);
        var editor = Wire.Pipe(root,true);
        var export = Control.Listen(editor, cmd => Task.FromResult(new Status(cmd.Session!,spec.ProjectId,spec.ProjectHash,root,true,"Closed",
            true,true,false,cmd.Action)),stop.Token);
        var save = Control.Listen(main, async cmd =>
            await Control.Send(editor,new(2,cmd.Session,spec.ProjectId,Start.NewId(),"Show",new())) ?? throw new IOException(),stop.Token);
        Assert.Equal("Show",(await Control.Send(main,new(2,spec.Id,spec.ProjectId,Start.NewId(),"Activate",new())))?.Result);
        stop.Cancel();
        await Task.WhenAll(export,save);
    }
    [Fact]
    public void PendingJournalPreservesRecoveryFiles()
    {
        var spec = Spec();
        string draft = Directory.CreateDirectory(Path.Combine(root,".ked",Start.NewId())).FullName;
        string pending = Path.Combine(draft,"pending.json");
        File.WriteAllText(pending,"[]");
        Assert.Throws<InvalidDataException>(() => WorkbenchSession.Claim(spec));
        Assert.True(File.Exists(pending));
        File.Move(pending,Path.Combine(draft,"committed.json"));
        using var next = WorkbenchSession.Claim(spec);
    }

    [Fact]
    public void ManifestCannotBeReplaced()
    {
        var spec = Spec();
        var path = Path.Combine(root,"session.json");
        File.WriteAllBytes(path,System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(spec,Wire.Json));
        var hash = Binary.Capture(path).Hash;
        Assert.Equal(spec.Id, Start.Read(path,hash).Id);
        Assert.Throws<IOException>(() => Start.Read(path,hash));
        File.AppendAllText(path," ");
        Assert.Throws<InvalidDataException>(() => Start.Read(path,hash));
    }
    [Fact]
    public async Task MissingEditorRequiresMatchingLauncherReply()
    {
        var spec = Spec();
        var starter = new Kwb.Core.Tests.FakeStarter();
        var session = new WorkbenchSession(spec,starter);
        using var stop = new CancellationTokenSource();
        var binary = Binary.Capture(Path.Combine(root,"ked-project.json"));
        var attempts = 0;
        var server = Control.Listen(Wire.Pipe(root,true), cmd =>
        {
            var resolved = new Tool("assets","assets","자료","1.0.0",binary,null,null);
            if (cmd.Action == "Install" && ++attempts == 1)
                resolved = resolved with { Program = binary with { Hash = new string('0',64) } };
            return Task.FromResult(new Status(spec.Id,spec.ProjectId,spec.ProjectHash,root,
                true,"Closed",false,false,false,Resolved:resolved));
        },stop.Token);
        try
        {
            Assert.False(await session.Prepare("assets"));
            Assert.Null(session.FindTool("assets")!.Program);
            Assert.True(await session.Prepare("assets"));
            Assert.True(session.OpenTool("assets",session.Workbench()).Ok);
            Assert.Equal(root,Assert.Single(Assert.Single(starter.Arguments)));
            Assert.False(session.Play("studioHome").Ok);
        }
        finally { stop.Cancel(); await server; }
    }

    [Fact]
    public void ExpiredAndReplacedSessionFilesAreRejected()
    {
        var spec = Spec();
        string path = Path.Combine(root,"session.json");
        void Save(Start s) => File.WriteAllBytes(path,System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(s,Wire.Json));
        Save(spec with { Expires = Start.Now });
        Assert.Throws<InvalidDataException>(()=>Start.Read(path,Binary.Capture(path).Hash));
        Save(spec);
        File.AppendAllText(Path.Combine(root,"ked-project.json")," ");
        Assert.Throws<InvalidDataException>(()=>Start.Read(path,Binary.Capture(path).Hash));
    }
    [Fact]
    public async Task ControlRequestIsConsumedOnce()
    {
        var spec = Spec();
        int calls = 0;
        using var stop = new CancellationTokenSource();
        var pipe = Wire.Pipe(root);
        var server = Control.Listen(pipe,cmd =>
        {
            Interlocked.Increment(ref calls);
            return Task.FromResult(new Status(spec.Id,spec.ProjectId,spec.ProjectHash,root,true,"Closed",false,false,false));
        },stop.Token);
        try
        {
            var request = new Command(2,spec.Id,spec.ProjectId,Start.NewId(),"Activate",new());
            Assert.NotNull(await Control.Send(pipe,request));
            Assert.Null(await Control.Send(pipe,request));
            Assert.Equal(1,calls);
        }
        finally { stop.Cancel(); await server; }
    }
}
