using Avalonia.Controls;
using Avalonia.Interactivity;
using Kwb.Core;

namespace Kwb.App;

internal sealed partial class CompanionWindow
{
    internal void RequestEditor(string role) => OpenEditor(role);
    internal int[] Keys => _keys;
    internal bool Busy => _checkingEditor || _arranging || _editingKeys || OwnedWindows.Any(w => w.IsVisible);
    internal bool Forward(int code)
    {
        if (Busy || !IsEnabled || code == 0 || Array.IndexOf(_keys,code) is not (>= 0 and var i)) return false;
        var button = _targets[i].Button;
        if (!button.IsVisible || !button.IsEffectivelyEnabled) return false;
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        return true;
    }

    internal void ReturnToGame()
    {
        if (OwnedWindows.FirstOrDefault(w => w.IsVisible) is { } dialog) { dialog.Activate(); return; }
        WindowState = WindowState.Normal;
        Activate();
        if (_folder != null && _session.InspectGame(_folder) == GameState.Running)
            Note(_session.ShowGame(_folder));
    }
}
