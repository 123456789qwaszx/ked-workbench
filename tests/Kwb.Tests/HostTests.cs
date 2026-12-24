using Ked.Workbench;
using Kwb.Core;

namespace Kwb.Tests;

public sealed class HostTests : IDisposable
{
    readonly string root = Directory.CreateTempSubdirectory().FullName;
    public void Dispose() => Directory.Delete(root,true);
    Start Spec()
    {
        File.WriteAllText(Path.Combine(root,"ked-project.json"),"{}");
        return new(1,Start.NewId(),Start.Now+60,root,"작품",null,root,true,"기본","",null,null,[],null,null,[]);
    }

    [Fact]
    public void ExclusiveProject()
    {
        var spec = Spec();
        using var first = WorkbenchSession.Claim(spec);
        Assert.Throws<IOException>(() => WorkbenchSession.Claim(spec));
        Assert.Throws<InvalidDataException>(() => (spec with { Expires = 0 }).Validate());
        Assert.Throws<InvalidDataException>(() => (spec with { Story = ".." }).Validate());
    }

    [Fact]
    public async Task ReverseRequestWhileSaving()
    {
        var spec = Spec();
        using var stop = new CancellationTokenSource();
        var main = Wire.Pipe(root);
        var editor = Wire.Pipe(root,true);
        var export = Control.Listen(editor, cmd => Task.FromResult(new Status(cmd.Session,root,true,"Closed",
            true,true,false,cmd.Action)),stop.Token);
        var save = Control.Listen(main, async cmd =>
            await Control.Send(editor,new(cmd.Session,"export")) ?? throw new IOException(),stop.Token);
        Assert.Equal("export",(await Control.Send(main,new(spec.Id,"save")))?.Result);
        stop.Cancel();
        await Task.WhenAll(export,save);
    }
}
