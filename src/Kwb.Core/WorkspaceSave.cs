using Ked.Workspace;
using System.Diagnostics;
using System.Text.Json;

namespace Kwb.Core;

public sealed partial class WorkbenchSession
{
    private CancellationTokenSource? _writerStop;

    public void StopWorkspaceSave()
    {
        _writerStop?.Cancel();
        _stagerStop?.Cancel();
    }

    private void ListenForSave(string key, EditorWindow editor, StorySync sync)
    {
        _writerStop?.Cancel();
        var stop = _writerStop = new();
        var context = SynchronizationContext.Current;
        var port = new WorkspaceWire(key + "-save","save",editor.Path);
        long revision = 0;
        _ = port.Serve(["save","preview"], call =>
        {
            var result = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
            async void Run(object? _)
            {
                if (stop.IsCancellationRequested || Saving || call.Value is not { Length: > 0 } ||
                    call.Revision <= revision || Environment.TickCount64 >= call.Deadline ||
                    OwnedEditor(ToolsFile.WriterRole) != editor.Process)
                { result.SetResult("rejected"); return; }
                revision = call.Revision;
                Saving = true;
                try { result.SetResult(await SaveDialogue(editor,sync,call)); }
                catch (Exception)
                {
                    SaveStatus?.Invoke("저장 결과를 확인하세요. 원본을 확인하기 전에는 다시 저장하지 마세요.");
                    result.TrySetResult("unknown");
                }
                finally { Saving = false; }
            }
            if (context == null) Run(null); else context.Post(Run,null);
            return result.Task;
        },stop.Token);
    }

    private async Task<string> SaveDialogue(EditorWindow editor, StorySync sync, WorkspaceCall call)
    {
        if (Spec.Root != editor.Folder) return "rejected";
        try { CheckSelection(); }
        catch (Exception e) when (ContentError(e)) { SaveStatus?.Invoke(e.Message); return "conflict"; }
        var tools = FindTool(ToolsFile.StagerRole);
        var stager = OwnedEditor(ToolsFile.StagerRole);
        var stage = stager == null ? null : _editors[ToolsFile.StagerRole].Wire;
        if (stage == null && tools?.Program is { } program && _starter.InspectEditor(program.Path, out _) != EditorPresence.None) return "busy";
        bool saved = false;
        string line = call.Value!;
        try
        {
            if (stage != null && (await stage.Send(stage.Create("pause",call.Request)))?.Result != "completed")
                return "busy";
            SaveStatus?.Invoke("대사 내보내기 · 사본에서 합성 중");
            var result = await Task.Run(() =>
            {
                void Export(string copy)
                {
                    var dir = Directory.GetParent(copy)!.Name;
                    var wire = editor.Wire;
                    if (Environment.TickCount64 >= call.Deadline - 10000)
                        throw new InvalidDataException("내보내기 요청이 만료되었습니다.");
                    var request = wire.Create("export",dir,call.Revision,9500);
                    if (wire.Send(request).GetAwaiter().GetResult()?.Result != "completed")
                        throw new InvalidDataException("내보내기 실패");
                }
                StageCheck Compose(string copy)
                {
                    CheckSelection();
                    if (tools?.Composer is not { } composer) throw new FileNotFoundException("연출 합성 도구를 설치하세요.");
                    composer.Verify();
                    return ComposeWorkspace(composer.Path,copy);
                }
                return sync.Save(line,Export,Compose,() =>
                {
                    if (Environment.TickCount64 >= call.Deadline - 4000 || editor.Process.HasExited || stager?.HasExited == true)
                        throw new InvalidDataException("편집기 연결을 다시 확인하세요.");
                    CheckSelection();
                });
            });
            saved = result.Saved;
            _player.Channel?.Invalidate();
            SaveStatus?.Invoke(result.Message.Split('\n')[0]);
            if (!saved) return "conflict";
            if (call.Command == "save") return result.Message.Contains("재검토") ? "review" : "saved";
        }
        catch (Exception e) when (e is IOException or InvalidDataException or UnauthorizedAccessException or
            InvalidOperationException or JsonException or System.ComponentModel.Win32Exception)
        {
            if (e is FileNotFoundException && tools?.Composer == null)
            {
                SaveStatus?.Invoke("런처에서 Story Tools를 설치한 후 다시 저장하세요.");
                return "tools";
            }
            bool conflict = sync.Changed;
            SaveStatus?.Invoke(conflict ? "외부 변경 · 원본과 입력을 비교하세요. " + e.Message :
                "저장 보류 · " + e.Message);
            return conflict ? "conflict" : "failed";
        }
        finally
        {
            if (stage != null)
            {
                var answer = await stage.Send(stage.Create(saved ? "refresh" : "resume",call.Request));
                if (answer?.Result != "completed") SaveStatus?.Invoke("연출 도구의 연결과 저장 결과를 다시 확인하세요.");
            }
        }

        var clock = Stopwatch.StartNew();
        if (OwnedEditor(ToolsFile.WriterRole) != editor.Process || OwnedGame(editor.Folder) == null ||
            !PlayAfterSave(line).Ok)
        {
            SaveStatus?.Invoke("저장·합성 완료 · 미리보기 요청 실패 · 게임 연결을 확인하세요.");
            return "previewFailed";
        }
        SaveStatus?.Invoke("저장·합성 완료 · 게임 응답 대기");
        var expected = CurrentReading()?.Request;
        while (clock.ElapsedMilliseconds < 6500 && Environment.TickCount64 < call.Deadline - 500)
        {
            await Task.Delay(175);
            var report = CurrentReading();
            if (report?.Request != expected) break;
            if (report is { Preview: true } && report.Line == line && Verified(report))
            {
                SaveStatus?.Invoke($"게임 표시 확인 · {line} · {clock.ElapsedMilliseconds} ms");
                return "shown";
            }
        }
        SaveStatus?.Invoke("저장·합성 완료 · 게임 표시 미확인");
        return "sent";
    }

    internal static StageCheck ComposeWorkspace(string cli,string copy)
    {
        string staging = Path.Combine(copy,"story","staging");
        var info = new ProcessStartInfo(cli)
        {
            CreateNoWindow = true, UseShellExecute = false, WorkingDirectory = copy,
            RedirectStandardOutput = true, RedirectStandardError = true,
            StandardOutputEncoding = System.Text.Encoding.UTF8,
            ArgumentList = { "compose", staging, "--json", "--utf8" }
        };
        info.Environment.Remove(Ked.Workbench.Start.Ticket);
        info.Environment.Remove(WorkspaceWire.Variable);
        info.Environment.Remove("KED_STUDIO_READING");
        using var child = Process.Start(info) ?? throw new IOException();
        var output = child.StandardOutput.ReadToEndAsync();
        var errors = child.StandardError.ReadToEndAsync();
        if (!child.WaitForExit(11500))
        {
            child.Kill(true);
            child.WaitForExit();
            throw new IOException();
        }
        _ = errors.GetAwaiter().GetResult();

        using var json = JsonDocument.Parse(output.GetAwaiter().GetResult());
        var root = json.RootElement;
        if (root.GetProperty("dialogue").GetString() != Path.Combine(copy,"story","exported","yarn") ||
            root.GetProperty("owner").GetString() != "Tools" || root.GetProperty("staging").GetString() != staging ||
            root.GetProperty("out").GetString() != Path.Combine(copy,"game","script")) throw new InvalidDataException("합성 결과의 소유자와 대상 경로를 확인하세요.");
        return InspectComposition(root,false,child.ExitCode);
    }

    internal static StageCheck InspectComposition(JsonElement root,bool dry,int exitCode)
    {
        if (root.GetProperty("dryRun").GetBoolean() != dry || root.GetProperty("errors").GetArrayLength() != 0)
            throw new InvalidDataException();
        var notes = root.GetProperty("notes").EnumerateArray().ToArray();
        if (notes.Any(n => n.GetProperty("beatsMoved").GetBoolean())) throw new InvalidDataException();
        var held = root.GetProperty("files").EnumerateArray()
            .Where(f => f.GetProperty("change").GetString() == "held")
            .Select(f => f.GetProperty("name").GetString()!).ToArray();
        if (held.Length > 0 && dry && exitCode == 1)
        {
            foreach (var file in held)
            {
                ContentUnit.CheckPath(file);
                if (file.Contains('/') || !file.EndsWith(".yarn",StringComparison.Ordinal)) throw new InvalidDataException();
            }
            return new(held,string.Join("\n",held),[]);
        }
        if (held.Length > 0 || exitCode != 0) throw new InvalidDataException();
        return new([],null,notes.Where(n => n.GetProperty("kind").GetString() == "review")
            .Select(n => n.GetProperty("line").GetString()!).ToArray());
    }
}
