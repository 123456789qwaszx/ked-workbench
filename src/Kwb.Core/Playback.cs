using System.Text.Json;
using Ked.Workbench;

namespace Kwb.Core;

public sealed record GameAction(GameState State,string Note);
public sealed record StandTarget(string Character,string? Outfit,string? Expression,string? Background,string? Beside);

public sealed partial class WorkbenchSession
{
    private const string SelectionFile = "ked-player.json";
    private PlayerLink? _link;
    private PlayerLink _player => _link ??= new(_starter);
    public ProjectRead Project() => KedProject.Read(Spec.Root);
    internal static bool ContentError(Exception e) => e is IOException or UnauthorizedAccessException or
        InvalidDataException or JsonException or InvalidOperationException or ArgumentException or KeyNotFoundException;
    public IStartedProcess? OwnedGame(string folder) => _player.Owned(folder);
    public GameState InspectGame(string folder)
    {
        bool locked = PlayerLink.IsRunning(folder);
        return _player.Alive(folder) ? locked ? GameState.Running : GameState.Starting :
            locked ? GameState.Unknown : GameState.Closed;
    }

    public string ShowGame(string folder) => folder == Spec.Root && _player.ShowGame(folder)
        ? "게임 창으로 이동했습니다." : "게임 창을 열 수 없습니다. Alt+Tab으로 전환하세요.";

    public GameAction EnterGame(string? returnTo = null)
    {
        var state = InspectGame(Spec.Root);
        if (state == GameState.Running) return new(state,ShowGame(Spec.Root));
        if (state == GameState.Unknown) return new(state,"이미 열린 Player를 확인하세요. Alt+Tab으로 전환할 수 있습니다.");
        if (state == GameState.Starting) return new(state,"실행 요청 중");
        if (returnTo != null) return new(state,"게임이 종료되었습니다. 게임 열기로 다시 시작하세요.");
        var play = Play("studioHome");
        return new(play.Ok ? GameState.Starting : state,play.Message);
    }

    public PlayResult PreviewLine(string folder,string story,string id,long? atUs = null) =>
        folder == Spec.Root && story == Spec.Story ? Play(atUs == null ? "previewLine" : "seek",id,atUs)
            : new(PlayOutcome.Failed,"작품과 이야기를 다시 확인하세요.");

    internal void CheckSelection()
    {
        string file = ContentUnit.Resolve(Spec.Root, SelectionFile);
        if ((File.Exists(file) ? Binary.Capture(file).Hash : null) != Spec.SelectionHash)
            throw new InvalidDataException("작품의 Player 선택이 바뀌었습니다. 런처에서 다시 여세요.");
    }

    public PlayResult Play(string intent, string? line = null,long? atUs = null,StandTarget? stand = null,
        string? fromHome = null, DateTime? expected = null, string? storyOverride = null)
    {
        static PlayResult Fail(string message) => new(PlayOutcome.Failed,message);
        try
        {
            if (Spec.Problem != null || Spec.Player == null) return Fail(Spec.Problem ?? "런처에서 Player를 확인하세요.");
            if (intent != "studioHome" && !Spec.Features.Contains(intent)) return Fail("이 Player에서는 지원하지 않는 동작입니다.");
            if (Project().Project is not { } project || (intent == "story" ? storyOverride ?? Spec.Story : Spec.Story) is not { } story ||
                !project.Stories.Any(s => s.Name == story && s.HasGame)) return Fail("게임 구성에서 재생할 이야기를 선택하세요.");
            CheckSelection();
            var binding = Spec.Binding == null ? null : TemplateBinding.Read(System.Text.Encoding.UTF8.GetBytes(Spec.Binding));
            if (binding != null && binding.Story != story) return Fail("템플릿에서 사용하는 이야기를 선택하세요.");
            var folder = Spec.Root;
            StorySync.CheckCurrent(folder,story);
            if (binding != null && intent == "studioHome") new DistributionStory(folder,story).Inspect(false);
            if (intent is "previewLine" or "line" or "seek")
            {
                var raw = line?.StartsWith("line:",StringComparison.Ordinal) == true ? line[5..] : line;
                if (string.IsNullOrWhiteSpace(raw) || !DistributionStory.HasUniqueLine(project,story,raw) ||
                    intent == "seek" && atUs is null or < 0) return Fail("선택한 줄과 시간을 확인하세요.");
                line = "line:" + raw;
            }
            string id = Start.NewId();
            ReadingRequest? request = null;
            if (binding != null || _observe && Spec.Features.Contains("reading"))
            {
                string? source = null;
                try { source = SourceVersion(folder,story); } catch (Exception e) when (ContentError(e)) { }
                request = new(id,intent == "stand" ? null : story,intent is "previewLine" or "seek" ? line : null,
                    source,binding,intent,Spec.Features.Contains("replaceText"),
                    Spec.Features.Contains("dialogue") ? report => Report(id, report) : null, fromHome);
            }
            Spec.Player.Verify();
            string exe = Spec.Player.Path;
            var result = intent switch
            {
                "studioHome" => _player.Title(folder,exe,request),
                "story" => _player.StudioStory(folder,story,exe,request),
                "previewLine" => _player.PreviewLine(folder,line!,exe,request),
                "line" => _player.GoToLine(folder,line!,exe,request),
                "seek" => _player.Seek(folder,line!,atUs!.Value,exe,request),
                "stand" when stand != null => _player.ShowStand(folder,stand,exe,expected,request),
                _ => Fail("실행할 동작을 확인하세요.")
            };
            if (result.Ok) _ = Request("Used",intent == "story" ? "story:"+story : intent);
            return result;
        }
        catch (Exception e) when (ContentError(e)) { return Fail(e.Message); }
    }

    private (string,DialogueResult)? _reported;
    private void Report(string id, DialogueResult result)
    {
        if (result.State == "pending" || _reported == (id,result) || !PlayerLink.IsRunning(Spec.Root)) return;
        _reported = (id,result);
        _ = Request("Dialogue", JsonSerializer.Serialize(new { id,result }));
    }
}
