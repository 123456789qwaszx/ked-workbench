using System.Text.Json;
namespace Kwb.Core.Tests;

public sealed class StorySyncTests
{
    private static string Game(TempFolder bench,bool staged = true)
    {
        var root = FakeProject.Make(bench.Root);
        FakeProject.AddManuscript(root);
        void Write(string path,string text)
        {
            var file = Path.Combine(root,path);
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllText(file,text);
        }
        const string graph = """{"ChapterId":"a","StartEpisodeId":"one","Nodes":[{"EpisodeId":"one","DialogueEntryId":"Start","NextOptions":[]}]}""";
        const string yarn = "title: Start\n---\n비가 오네. #line:rain_1\n===\n";
        Write("game/script/index.json","""{"format":"ked-script/1","startChapterId":"a","chapters":["a.progression.json"]}""");
        Write("game/script/a.progression.json",graph);
        Write("game/script/story.yarn",yarn);
        Write("story/exported/a.progression.json",graph);
        Write("story/exported/yarn/story.yarn",yarn);
        string Hash(string name) => CastingBatch.Fingerprint(Path.Combine(root,"game/script",name))!;
        var files = new List<object>();
        void Claim(string name,string format) => files.Add(new { format,folder="../../game/script",name,sha256=Hash(name) });
        Claim("index.json","ScriptIndex");
        Claim("a.progression.json","Progression");
        if (staged)
        {
            Write("story/staging/story.yarn",yarn);
            Write("story/staging/.composed.json",JsonSerializer.Serialize(new {
                files = new Dictionary<string,string> { ["story.yarn"] = Hash("story.yarn") } }));
        }
        else Claim("story.yarn","DialogueYarn");
        Write("story/exported/.delivered.json",JsonSerializer.Serialize(new {files}));
        return root;
    }

    private static StageCheck Done(string copy) => new([],null,[]);

    [Fact]
    public void OpenWriterUsesLatestStageAndRejectsExternalWrites()
    {
        using TempFolder bench = new();
        var root = Game(bench);
        var sync = new StorySync(root);
        var stage = Path.Combine(root,"story/staging/story.yarn");
        File.AppendAllText(stage,"// 연출");
        Assert.True(sync.Save("rain_1",_=>{},copy =>
        {
            Assert.Equal(File.ReadAllText(stage),File.ReadAllText(Path.Combine(copy,"story/staging/story.yarn")));
            return Done(copy);
        }).Saved);
        File.AppendAllText(Path.Combine(root,"game/script/story.yarn"),"// 수동 변경");
        Assert.Throws<InvalidDataException>(()=>sync.Save("rain_1",_=>{},Done));
    }

    [Fact]
    public void EmptyDialogueStillHasAnId()
    {
        using TempFolder bench = new();
        var root = Game(bench);
        var file = Path.Combine(root,"game/script/story.yarn");
        const string blank = "title: Start\n---\n  \u00a0 #line:rain_1\n===\n";
        File.WriteAllText(file,blank);
        Assert.Equal("rain_1",DistributionStory.DialogueExample(root));
        File.WriteAllText(file,blank.Replace("\u00a0",""));
        Assert.Null(DistributionStory.DialogueExample(root));
        File.WriteAllText(file,blank.Replace("===","  \u00a0 #line:rain_1\n==="));
        Assert.Throws<InvalidDataException>(()=>new DistributionStory(root).Inspect(false));
    }

    [Fact]
    public void FailedExportCompositionAndExternalEditPreserveOriginal()
    {
        using TempFolder bench = new();
        var root = Game(bench);
        var sync = new StorySync(root);
        var game = Path.Combine(root,"game/script/story.yarn");
        var original = File.ReadAllText(game);
        void Edit(string copy) => File.AppendAllText(KedProject.Target(copy,"writer")," ");
        Assert.Throws<IOException>(()=>sync.Save("rain_1",copy=>{ Edit(copy); throw new IOException(); },Done));
        Assert.Throws<InvalidDataException>(()=>sync.Save("rain_1",Edit,copy=>{
            File.AppendAllText(Path.Combine(copy,"game/script/story.yarn"),"<<bgm missing>>");
            return Done(copy);
        }));
        Assert.Equal(original,File.ReadAllText(game));
        Assert.True(sync.Save("rain_1",Edit,Done).Saved);
        Assert.Throws<IOException>(()=>sync.Save("rain_1",Edit,copy=>{
            File.AppendAllText(game,"// 외부");
            return Done(copy);
        }));
        Assert.Equal(original+"// 외부",File.ReadAllText(game));
        Assert.Equal("{} ",File.ReadAllText(KedProject.Target(root,"writer")));
        Assert.Empty(Directory.GetDirectories(Path.Combine(root,".ked")));
    }

    [Fact]
    public void 보관소를_비운_뒤_교체가_실패하면_보관한_연출도_복구한다()
    {
        using TempFolder bench = new();
        string archive = Path.Combine(bench.Root, "scene.retired.yarn");
        File.WriteAllText(archive, "기존 연출");
        using var batch = new CastingBatch(bench.Root);
        batch.Remove(archive, CastingBatch.Fingerprint(archive)!);
        batch.Add(Path.Combine(batch.Root, "missing"), Path.Combine(bench.Root, "new.yarn"));
        Assert.ThrowsAny<IOException>(() => batch.Commit());
        Assert.Equal("기존 연출", File.ReadAllText(archive));
    }

    [Fact]
    public void CorruptCompositionAndChangedYarnAreRejectedBeforeFirstSave()
    {
        using TempFolder bench = new();
        var root = Game(bench);
        var path = Path.Combine(root,"story/staging/.composed.json");
        var saved = File.ReadAllText(path);
        File.WriteAllText(path,"{}");
        Assert.Throws<JsonException>(()=>StorySync.CheckCurrent(root));
        File.WriteAllText(path,saved);
        StorySync.CheckCurrent(root);
        File.AppendAllText(Path.Combine(root,"game/script/story.yarn")," ");
        Assert.Throws<InvalidDataException>(()=>StorySync.CheckCurrent(root));
    }

    [Fact]
    public void ManuscriptChangeBlocksReplay()
    {
        using TempFolder bench = new();
        var root = Game(bench,false);
        var sync = new StorySync(root);
        Assert.True(sync.Save("rain_1",_=>{},_=>throw new InvalidOperationException()).Saved);
        File.AppendAllText(KedProject.Target(root,"writer")," ");
        Assert.True(sync.Changed);
        Assert.Throws<InvalidDataException>(()=>StorySync.CheckCurrent(root));
    }

    [Fact]
    public void StandAndPreviewAreExclusive()
    {
        using TempFolder bench = new();
        var root = Game(bench);
        var starter = new FakeStarter();
        var link = new PlayerLink(starter) { ExclusivePreview = true };
        Assert.True(link.ShowStand(root,new("rain",null,null,"bridge","sun"),"player",null,new("a","id",null,null,"stand")).Ok);
        using (File.Open(Path.Combine(root,PlayerLink.LockFileName),FileMode.Create,FileAccess.Write,FileShare.None))
            Assert.False(link.PreviewLine(root,"line:rain_1","player",new("b","id","line:rain_1",null,"previewLine")).Ok);
        Assert.Single(starter.Started);
    }
}
