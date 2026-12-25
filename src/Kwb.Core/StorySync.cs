using System.Text.Json;

namespace Kwb.Core;

public sealed record StageCheck(string[] Conflicts, string? Comparison, string[] Reviews);
public sealed record SyncResult(bool Saved, string Message);

// 편집기를 열었을 때의 원본과 저장 직전의 원본을 대조하고 검증된 사본만 반영한다.
public sealed class StorySync
{
    private readonly string _root;
    private const string Manuscript = "story";
    private const string Game = "game/script";
    private const string Delivery = "story/exported/.delivered.json";
    private string Receipt => $"{Manuscript}/.ked-sync.json";
    private string Ledger => $"{Manuscript}/staging/.composed.json";
    private SortedDictionary<string,string> _opened;

    public StorySync(string root)
    {
        _root = root;
        _opened = Snapshot(root);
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
            .Concat([KedProject.FileName, "game/motions.json", "game/emojis.json", "game/cycle/schedule.json", Ledger, Receipt,
                $"{Manuscript}/exported/.delivered.json"]);
        foreach (string path in paths)
        {
            if (!path.EndsWith(".json", StringComparison.OrdinalIgnoreCase) &&
                !path.EndsWith(".yarn", StringComparison.OrdinalIgnoreCase)) continue;
            if (CastingBatch.Fingerprint(PathOf(root, path)) is { } hash) result.Add(path, hash);
        }
        return result;
    }

    // Launcher와 같은 지문 범위. 일정은 사본과 반영 직전에 따로 대조한다.
    private string Digest(SortedDictionary<string,string> files) =>
        CastingFile.Hash(JsonSerializer.SerializeToUtf8Bytes(files.Where(f => f.Key != Receipt && f.Key != "game/cycle/schedule.json")));

    public bool Changed => !_opened.SequenceEqual(Snapshot(_root));

    private sealed record Delivered(string Format,string Folder,string Name,string Sha256);
    private sealed record Outputs(Delivered[] Files);
    private sealed record Composition(Dictionary<string,string> Files);

    private static T Read<T>(string path) where T : class =>
        JsonSerializer.Deserialize<T>(File.ReadAllBytes(path), Ked.Workbench.Wire.Json) ?? throw new InvalidDataException(path);

    private static bool Staged(string path) => path.StartsWith("story/staging/",StringComparison.Ordinal) &&
        path.EndsWith(".yarn",StringComparison.OrdinalIgnoreCase) && !path.EndsWith(".retired.yarn",StringComparison.OrdinalIgnoreCase);

    private static bool Output(string path) => path.StartsWith(Game + "/",StringComparison.Ordinal) &&
        (path == Game + "/index.json" || path.EndsWith(KedProject.ProgressionSuffix) || path.EndsWith(".yarn"));

    private void CheckOutputs(string root, SortedDictionary<string,string> files, bool required)
    {
        if (!required && !files.ContainsKey(Delivery) && !files.ContainsKey(Ledger))
        {
            // 패키지 재료에는 출력 기록이 없다. 재생본과 대사 층을 대조하되 쓰기 권한은 부여하지 않는다.
            foreach (var (path,hash) in files.Where(p => p.Key.StartsWith("story/exported/",StringComparison.Ordinal)))
            {
                var name = Path.GetFileName(path);
                if (name.EndsWith(KedProject.ProgressionSuffix) || name.EndsWith(".yarn") &&
                    !files.ContainsKey("story/staging/" + name))
                    if (files.GetValueOrDefault(Game + "/" + name) != hash)
                        throw new InvalidDataException($"원고 출력과 재생본이 다릅니다 · {name}");
            }
            return;
        }
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        void Claim(string name,string hash)
        {
            ContentUnit.CheckPath(name);
            if (name.Contains('/') || !names.Add(name) || !files.TryGetValue(Game + "/" + name,out var actual) || actual != hash)
                throw new InvalidDataException($"출력 지문 또는 소유권 충돌 · {name}");
        }
        bool composed = files.ContainsKey(Ledger);
        if (required && composed != files.Keys.Any(Staged)) throw new InvalidDataException("연출 삭제와 합성 기록을 확인하세요.");
        foreach (var entry in Read<Outputs>(PathOf(root,Delivery)).Files)
        {
            if (entry == null || entry.Folder != "../../game/script" || !(entry.Format switch
            {
                "ScriptIndex" => entry.Name == "index.json",
                "Progression" => entry.Name.EndsWith(KedProject.ProgressionSuffix,StringComparison.Ordinal),
                "DialogueYarn" => !composed && entry.Name.EndsWith(".yarn",StringComparison.Ordinal),
                _ => false
            })) throw new InvalidDataException("원고 출력 기록을 확인하세요.");
            Claim(entry.Name,entry.Sha256);
            if (entry.Format == "Progression" && files.GetValueOrDefault("story/exported/" + entry.Name) != entry.Sha256)
                throw new InvalidDataException(entry.Name);
        }
        if (composed)
            foreach (var (name,hash) in Read<Composition>(PathOf(root,Ledger)).Files)
            {
                if (!name.EndsWith(".yarn",StringComparison.Ordinal)) throw new InvalidDataException(name);
                Claim(name,hash);
            }
        if (!names.SetEquals(files.Keys.Where(Output).Select(p => Path.GetFileName(p)!)))
            throw new InvalidDataException("출력 기록과 재생 파일 목록이 다릅니다.");
        foreach (var name in names.Where(n => n.EndsWith(".yarn")))
            if (!files.TryGetValue("story/exported/yarn/" + name,out var dialogue) ||
                required && !files.ContainsKey("story/staging/" + name) && dialogue != files[Game + "/" + name])
                throw new InvalidDataException($"대사 출력이 다릅니다 · {name}");
    }

    internal static void CheckCurrent(string root)
    {
        var sync = new StorySync(root);
        var files = sync._opened;
        if (files.ContainsKey(sync.Receipt) && Read<string>(PathOf(root,sync.Receipt)) != sync.Digest(files))
            throw new InvalidDataException("마지막 저장 이후 변경되었습니다. 다시 저장·합성하세요.");
        sync.CheckOutputs(root,files,files.ContainsKey(Delivery) || files.ContainsKey(sync.Ledger));
    }

    private static bool Writable(string path) => Output(path) || path is Delivery or "story/project.vnproject.json" or "story/staging/.composed.json" ||
        path.Split('/') is ["story","chapters",var chapter] && chapter.EndsWith(".vnstory.json") ||
        path.Split('/') is ["story","exported" or "release-baselines",var graph] && graph.EndsWith(KedProject.ProgressionSuffix) ||
        path.Split('/') is ["story","exported","yarn",var yarn] && yarn.EndsWith(".yarn");

    public SyncResult Save(string id, Action<string> export, Func<string,StageCheck> compose, Action? verify = null)
    {
        CastingBatch.RequireRecovered(_root);
        var before = Snapshot(_root);
        if (!_opened.Where(p => !Staged(p.Key)).SequenceEqual(before.Where(p => !Staged(p.Key))))
            throw new InvalidDataException("외부 변경이 있습니다. 원본을 다시 확인하세요.");
        CheckOutputs(_root,before,false);
        using var batch = new CastingBatch(_root);
        string copy = Path.Combine(batch.Root,"copy");
        foreach (var name in before.Keys)
        {
            string to = PathOf(copy,name);
            Directory.CreateDirectory(Path.GetDirectoryName(to)!);
            File.Copy(PathOf(_root,name),to);
        }
        if (!before.SequenceEqual(Snapshot(copy))) throw new IOException("사본을 만드는 동안 파일이 바뀌었습니다.");
        if (!before.ContainsKey(Delivery) && before.Keys.Any(Output))
            throw new InvalidDataException("기존 재생본의 출력 기록이 없습니다. 런처에서 복구하세요.");
        export(copy);
        StageCheck check = before.Keys.Any(Staged) ? compose(copy) : new([],null,[]);
        if (check.Conflicts.Length != 0) throw new InvalidDataException("합성 충돌 · " + check.Comparison);
        var after = Snapshot(copy);
        CheckOutputs(copy,after,true);
        var script = new DistributionStory(copy);
        script.Inspect(false,_root);
        if (!script.ContainsLine(id)) throw new InvalidDataException("선택한 줄이 없습니다.");
        foreach (var name in before.Keys.Union(after.Keys))
        {
            var old = before.GetValueOrDefault(name);
            if (old == after.GetValueOrDefault(name)) continue;
            if (!Writable(name) || Output(name) && old != null && !before.ContainsKey(Delivery))
                throw new InvalidDataException($"확인되지 않은 변경 · {name}");
            if (after.ContainsKey(name)) batch.Add(PathOf(copy,name),PathOf(_root,name),old);
            else batch.Remove(PathOf(_root,name),old!);
        }
        File.WriteAllBytes(PathOf(copy,Receipt),JsonSerializer.SerializeToUtf8Bytes(Digest(after)));
        batch.Add(PathOf(copy,Receipt),PathOf(_root,Receipt),before.GetValueOrDefault(Receipt));
        if (!before.SequenceEqual(Snapshot(_root))) throw new IOException("검사 중 작품이 바뀌었습니다.");
        verify?.Invoke();
        batch.Commit();
        after[Receipt] = CastingBatch.Fingerprint(PathOf(_root,Receipt))!;
        _opened = after;
        return new(true,$"{id} · 저장·합성 완료" +
            (check.Reviews.Length == 0 ? "" : $" · 연출 기준 문구 재검토 {check.Reviews.Length}줄"));
    }
}
