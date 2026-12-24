using Kwb.Core;

namespace Kwb.App;

internal sealed partial class CompanionWindow
{
    private bool _locating => false;
    private void Locate() => Note("현재 대사를 확인할 수 없습니다.");
    private void ShowScene() => Locate();
    private void Manage() => _ = _session.Request("Show");
    private void ManageTools() => _ = _session.Request("Tools");
    private void OpenEditor(string role) => Note("도구 연결을 확인하세요.");
    private Task<bool> PrepareEditor(WorkbenchView view,string role) => Task.FromResult(!_checkingEditor);
    private void Play() => Refresh();
    private void Refresh()
    {
        _state = _session.InspectGame(_folder!);
        _locate.IsEnabled = false;
        _position.IsVisible = false;
        Note(_session.Spec.Problem ?? _session.Spec.Name);
    }
}
