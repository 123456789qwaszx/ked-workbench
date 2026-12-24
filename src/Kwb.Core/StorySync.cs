using System.Text.Json;

namespace Kwb.Core;

public sealed record StageCheck(string[] Conflicts, string? Comparison, string[] Reviews);
public sealed record SyncResult(bool Saved, string Message, string? Confirmation = null);

// 한 번 연 원고의 기준과, 사용자가 실제로 본 충돌만 기억한다. 파일 쓰기는 검사를 마친 사본에서 가져온다.
public sealed class StorySync
{
    private readonly string _root;
    private readonly string _story;
    private string Manuscript => $"stories/{_story}";
    private string Game => $"game/story/{_story}";
    private string Receipt => $"{Manuscript}/.ked-sync.json";
    private string Ledger => $"{Manuscript}/staging/.composed.json";
    private string _version;
    private string _writerVersion;
    private string? _lastLedger;
    private string _opened;


    public StorySync(string root, string story)
    {
        ContentUnit.CheckPath(story);
        if (story.Contains('/')) throw new InvalidDataException("이야기를 다시 선택하세요.");
        _root = root;
        _story = story;
        var snapshot = Snapshot(root);
        _version = Digest(snapshot, sourceOnly: true);
        _writerVersion = WriterVersion(snapshot);
        _lastLedger = snapshot.GetValueOrDefault(Ledger);
        _opened = Digest(snapshot);
    }

    private static string PathOf(string root, string file)
    {
        int split = file.LastIndexOf('/');
        if (split < 0 || file[split + 1] != '.') return ContentUnit.Resolve(root, file);
        string path = Path.Combine(ContentUnit.Resolve(root, file[..split]), file[(split + 1)..]);
        ContentUnit.RejectLink(path);
        return path;
    }

    private SortedDictionary<string, string> Snapshot(string root)
    {
        var result = new SortedDictionary<string, string>(StringComparer.Ordinal);
        var paths = DistributionStory.Walk(root, Manuscript).Concat(DistributionStory.Walk(root, Game))
            .Concat([KedProject.FileName, "game/motions.json", "game/emojis.json", Ledger, Receipt,
                $"{Manuscript}/exported/.delivered.json"]);
        foreach (string path in paths)
        {
            if (!path.EndsWith(".json", StringComparison.OrdinalIgnoreCase) &&
                !path.EndsWith(".yarn", StringComparison.OrdinalIgnoreCase)) continue;
            if (CastingBatch.Fingerprint(PathOf(root, path)) is { } hash) result.Add(path, hash);
        }
        return result;
    }

    private string Digest(SortedDictionary<string, string> files, bool sourceOnly = false)
        => CastingFile.Hash(JsonSerializer.SerializeToUtf8Bytes(files.Where(f => f.Key != Receipt &&
            !(sourceOnly && f.Key.StartsWith(Game + "/", StringComparison.Ordinal) && f.Key.EndsWith(".yarn")))));

    public bool Changed => _opened != Digest(Snapshot(_root));

    // 연출 창에서 합성한 뒤에도 열린 Director의 원고가 유효한지 판별한다.
    // 원고, 내보낸 대사, 분기, 연출 보관소와 파일 목록은 처음 연 그대로여야 한다.
    private string WriterVersion(SortedDictionary<string, string> files)
    {
        string stage = Manuscript + "/staging/";
        bool Output(string path) => path.EndsWith(".yarn", StringComparison.Ordinal) &&
            !path.EndsWith(".retired.yarn", StringComparison.Ordinal) &&
            path.StartsWith(Game + "/", StringComparison.Ordinal);
        // 첫 연출은 기존 게임 대본과 같은 이름의 staging 파일을 만든다.
        // 짝이 없는 파일, 보관소, 설정은 여전히 변경으로 취급한다.
        bool Paired(string path) => path.StartsWith(stage, StringComparison.Ordinal) &&
            Output(Game + "/" + path[stage.Length..]) && files.ContainsKey(Game + "/" + path[stage.Length..]);
        return CastingFile.Hash(JsonSerializer.SerializeToUtf8Bytes(files
            .Where(p => p.Key != Receipt && p.Key != Ledger && !Paired(p.Key))
            .Select(p => new { p.Key, Hash = Output(p.Key) ? null : p.Value })));
    }

    // 원본과 일치하는 임시 사본에서 이름만 변경한 직후에 호출한다.
    internal static void RenameCopy(string root, string story)
    {
        string stamp = PathOf(root, $"stories/{story}/.ked-sync.json");
        if (File.Exists(stamp))
            File.WriteAllBytes(stamp, JsonSerializer.SerializeToUtf8Bytes(new StorySync(root, story)._opened));
    }

    internal static void CheckCurrent(string root, string story)
    {
        ContentUnit.CheckPath(story);
        if (story.Contains('/')) throw new InvalidDataException("이야기를 다시 선택하세요.");
        string stamp = PathOf(root, $"stories/{story}/.ked-sync.json");
        string ledger = PathOf(root, $"stories/{story}/staging/.composed.json");
        if (File.Exists(stamp))
        {
            if (JsonSerializer.Deserialize<string>(File.ReadAllBytes(stamp)) != new StorySync(root, story)._opened)
                throw new InvalidDataException("원고 또는 게임이 마지막 합성 뒤 바뀌었습니다. 다시 확인하고 저장·합성하세요.");
        }
        else if (File.Exists(ledger)) CheckLedger(root, story, ledger);
    }

    private static void CheckLedger(string root, string story, string ledger)
    {
        using var data = JsonDocument.Parse(File.ReadAllBytes(ledger));
        if (data.RootElement.ValueKind != JsonValueKind.Object || !data.RootElement.TryGetProperty("files", out var files)
            || files.ValueKind != JsonValueKind.Object) throw new InvalidDataException("합성 기록을 확인하세요.");
        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var entry in files.EnumerateObject())
        {
            ContentUnit.CheckPath(entry.Name);
            if (entry.Name.Contains('/') || entry.Value.ValueKind != JsonValueKind.String || !names.Add(entry.Name)
                || !string.Equals(entry.Value.GetString(), CastingBatch.Fingerprint(
                    ContentUnit.Resolve(root, $"game/story/{story}/{entry.Name}")), StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("게임 Yarn과 합성 기록이 다릅니다. 비교 후 다시 합성하세요.");
        }
        if (!names.SetEquals(DistributionStory.Walk(root, $"game/story/{story}")
            .Where(p => p.EndsWith(".yarn")).Select(p => Path.GetFileName(p))))
            throw new InvalidDataException("게임 Yarn 목록이 합성 기록과 다릅니다.");
    }

}
