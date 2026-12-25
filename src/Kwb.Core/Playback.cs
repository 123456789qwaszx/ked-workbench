using System.Text.Json;
using Ked.Workbench;

namespace Kwb.Core;

public sealed record GameAction(GameState State,string Note);
public sealed record StandTarget(string Character,string? Outfit,string? Expression,string? Background,string? Beside);

public sealed partial class WorkbenchSession
{
    private PlayerLink? _link;
    private PlayerLink _player => _link ??= new(_starter);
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

    public PlayResult PreviewLine(string folder,string id,long? atUs = null) =>
        folder == Spec.Root ? Play(atUs == null ? "previewLine" : "seek",id,atUs)
            : new(PlayOutcome.Failed,"작품을 다시 확인하세요.");

    internal void CheckSelection()
    {
        Spec.CheckProject();
        CastingBatch.RequireRecovered(Spec.Root);
    }

    private PlayResult PlayAfterSave(string line) => PlayCore("previewLine",line);

    public PlayResult Play(string intent, string? line = null,long? atUs = null,StandTarget? stand = null,
        string? fromHome = null, DateTime? expected = null) => Saving
        ? new(PlayOutcome.Failed,"저장이 끝난 뒤 다시 실행하세요.")
        : PlayCore(intent,line,atUs,stand,fromHome,expected);

    private PlayResult PlayCore(string intent, string? line = null,long? atUs = null,StandTarget? stand = null,
        string? fromHome = null, DateTime? expected = null)
    {
        static PlayResult Fail(string message) => new(PlayOutcome.Failed,message);
        try
        {
            if (Spec.Problem != null || Spec.Player == null) return Fail(Spec.Problem ?? "런처에서 Player를 확인하세요.");
            if (!Spec.Features.Contains(intent)) return Fail(intent == "previewStart" ? "처음부터 미리보기를 지원하지 않습니다. 게임 홈에서 시작하세요." : "지원하지 않는 동작입니다.");
            CheckSelection();
            var folder = Spec.Root;
            StorySync.CheckCurrent(folder);
            if (Spec.Features.Contains("schedule") && !File.Exists(ContentUnit.Resolve(folder,"game/cycle/schedule.json")))
                return Fail("일정 파일이 없습니다.");
            var script = new DistributionStory(folder);
            script.Inspect(false);
            if (intent is "previewLine" or "seek")
            {
                var raw = line?.StartsWith("line:",StringComparison.Ordinal) == true ? line[5..] : line;
                if (raw == null || !script.ContainsLine(raw) || !System.Text.RegularExpressions.Regex.IsMatch(raw,@"\A[\w-]+\z") ||
                    stand != null || (intent == "seek" ? atUs is null or < 0 : atUs != null)) return Fail("줄과 시간을 확인하세요.");
                line = "line:" + raw;
            }
            else if (line != null || atUs != null || (intent == "stand") != (stand != null))
                return Fail("실행 인수를 확인하세요.");
            if (stand != null && (stand.Character == null || stand.Outfit != null || stand.Expression != null ||
                new[]{stand.Character,stand.Background,stand.Beside}.Any(k => k != null &&
                (k.StartsWith("--",StringComparison.Ordinal) || !System.Text.RegularExpressions.Regex.IsMatch(k,@"\A[\w-]+\z")))))
                return Fail("인물과 배경 키를 확인하세요.");
            string id = Start.NewId();
            var request = new ReadingRequest(id,Spec.ProjectId,line,SourceVersion(folder),intent,
                Spec.Features.Contains("replaceText"), report => Report(id, report), fromHome);
            Spec.Player.Verify();
            string exe = Spec.Player.Path;
            var result = intent switch
            {
                "studioHome" => _player.Title(folder,exe,request),
                "previewStart" => _player.PreviewStart(folder,exe,request),
                "previewLine" => _player.PreviewLine(folder,line!,exe,request),
                "seek" => _player.Seek(folder,line!,atUs!.Value,exe,request),
                "stand" when stand != null => _player.ShowStand(folder,stand,exe,expected,request),
                _ => Fail("실행할 동작을 확인하세요.")
            };
            if (result.Ok) _ = Request("Used",intent);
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
