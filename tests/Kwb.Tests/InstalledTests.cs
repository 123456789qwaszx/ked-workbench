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
        var session = new WorkbenchSession(Sample());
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
}
