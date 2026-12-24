using Avalonia.Controls;
using Kwb.Core;

namespace Kwb.App;

internal sealed partial class CompanionWindow
{
    private bool _locating => false;
    private void Locate() => Note("현재 대사를 확인할 수 없습니다.");
    private void Manage() => _ = _session.Request("Show");
    private void ManageTools() => _ = _session.Request("Tools");
    private void OpenEditor(string role) => Note("도구 연결을 확인하세요.");
    private Task<bool> PrepareEditor(WorkbenchView view,string role, Window? owner = null) => Task.FromResult(!_checkingEditor);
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
        var context = spec.Story == null ? spec.Name : $"{spec.Name} / {spec.Story}";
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
            GameState.Starting or GameState.Running => $"작품 · {spec.Name}",
            GameState.Unknown => "외부 게임 확인 필요 · Alt+Tab으로 전환",
            _ => spec.Problem ?? spec.Detail
        });
    }
}
