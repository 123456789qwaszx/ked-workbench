using Ked.Workbench;

namespace Kwb.Core.Tests;

public sealed class Editors
{
    [Theory]
    [InlineData(EditorPresence.ProcessOnly)]
    [InlineData(EditorPresence.Window)]
    [InlineData(EditorPresence.Unknown)]
    public void ExternalEditorDoesNotGrantOwnership(EditorPresence presence)
    {
        using var temp = new TempFolder();
        var root = FakeProject.Make(temp.Root);
        var fake = new FakeStarter { Presence = presence };
        var binary = Binary.Capture(Path.Combine(root,KedProject.FileName));
        var session = new WorkbenchSession(new(1,Start.NewId(),Start.Now+60,root,"작품",null,root,true,
            "Classic","",null,null,[],null,null,[new("assets","assets","리소스","1",root,binary,null)]),fake);
        Assert.False(session.OpenTool("assets",session.Workbench()).Ok);
        Assert.Empty(fake.Started);
        fake.Presence = EditorPresence.None;
        Assert.True(session.OpenTool("assets",session.Workbench()).Ok);
        Assert.NotNull(session.OwnedEditor("assets"));
        session.OpenTool("assets",session.Workbench());
        Assert.Single(fake.Started);
    }
}
