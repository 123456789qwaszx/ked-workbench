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
                    call.Revision <= revision || editor.Story == null || Environment.TickCount64 >= call.Deadline ||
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

    private Task<string> SaveDialogue(EditorWindow editor, StorySync sync, WorkspaceCall call)
        => Task.FromResult("tools");
}
