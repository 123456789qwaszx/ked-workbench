using Avalonia.Controls;
using Kwb.Core;

namespace Kwb.App;

internal sealed partial class CompanionWindow
{
    private bool _locating;
    private async void Locate()
    {
        if (_locating) return;
        var reading = _session.CurrentReading(true);
        if (reading?.Line == null)
        {
            Note(reading?.Message ?? "현재 대사를 확인할 수 없습니다. 스토리로 직접 여세요.");
            return;
        }
        _locating = true;
        try
        {
            Note("대사 확인 중 · " + reading.Line);
            var reply = await EnsureTool(ToolsFile.WriterRole) && IsVisible ?
                await _session.ContactEditor(ToolsFile.WriterRole, "locate", reading) : "offline";
            Note(reply switch
            {
                "completed" => "스토리에서 열림 · " + reading.Line,
                "stale" => "게임 위치가 바뀌었습니다. 현재 대사를 다시 확인하세요.",
                "busy" => "스토리에서 입력을 마치고 저장한 뒤 다시 시도하세요.",
                "rejected" => "스토리의 입력과 대사 ID를 확인하세요.",
                _ => "위치 이동 미확인 · 스토리에서 직접 확인하세요."
            });
        }
        finally { _locating = false; }
    }

    private async void OpenEditor(string role)
    {
        if (_session.Workbench() is not { } bench || bench.Folder != _folder)
        {
            Refresh();
            Note("게임 구성에서 작품을 확인하세요.");
            return;
        }
        bool existing = _session.OwnedEditor(role) != null;
        if (!existing)
        {
            if (!await PrepareEditor(bench, role)) return;
            var result = _session.OpenTool(role, expected: bench);
            if (!result.Ok) { Note(result.Reason ?? "게임 구성에서 설치 상태를 확인하세요."); return; }
        }
        Note("도구 확인 중");
        var reply = await _session.ContactEditor(role, existing ? "focus" : "hello");
        if (!IsVisible || _folder != bench.Folder) return;
        Note(reply switch
        {
            "completed" => "연결됨 · " + _session.Manifest.Name,
            "preparing" => "연출 창에서 프로젝트를 확인하고 ‘연출 시작’을 누르세요.",
            "closed" => "도구 종료 · 설치와 버전을 확인하세요.",
            "rejected" => "편집 중인 작품을 확인하세요.",
            _ => "연결 미확인 · 독립 창은 Alt+Tab으로 전환하세요."
        });
    }

    private void Manage() => _ = _session.Request("Show");
    private void ManageTools() => _ = _session.Request("Tools");
    private async Task<bool> PrepareEditor(WorkbenchView view,string role,Window? owner = null)
    {
        if (_checkingEditor || view.Folder != _folder) return false;
        _checkingEditor = true;
        try
        {
            var ok = await _session.Prepare(role);
            if (!ok) Note("설치가 취소되었거나 도구를 확인할 수 없습니다.");
            return ok && IsVisible && (owner == null || owner.IsVisible);
        }
        finally { _checkingEditor = false; }
    }

    private void Play()
    {
        var result = _session.EnterGame(_state == GameState.Closed ? null : _folder);
        Refresh();
        if (result.State != GameState.Starting) Note(result.Note);
    }

    private void Refresh()
    {
        var spec = _session.Spec;
        var state = _session.InspectGame(spec.Root);
        var location = _session.PositionLabel(state);
        var context = _session.Manifest.Name;
        _position.Text = $"{context} · {location.Label}";
        ToolTip.SetTip(_position, spec.Root);
        _position.Foreground = location.Available ? Look.OkText : Look.Soft;
        _position.IsVisible = state != GameState.Closed;
        _locate.IsEnabled = location.Available && !_locating;
        ToolTip.SetShowOnDisabled(_locate, true);
        _game.Content = state == GameState.Closed ? "게임 열기" : "게임으로";
        UpdateKeyHints();
        if (state == _state && _note.Text?.Length > 0) return;
        _state = state;
        Note(state switch
        {
            GameState.Starting or GameState.Running => $"작품 · {_session.Manifest.Name}",
            GameState.Unknown => "외부 게임 확인 필요 · Alt+Tab으로 전환",
            _ => spec.Problem ?? _session.Manifest.Template.Version
        });
    }
}
