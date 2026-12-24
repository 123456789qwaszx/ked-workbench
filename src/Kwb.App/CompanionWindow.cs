using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Input;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Threading;
using Kwb.Core;

namespace Kwb.App;

internal sealed partial class CompanionWindow : Window
{
    private readonly WorkbenchSession _session;
    private readonly TextBlock _note = Look.Label("", 12, Look.Dim);
    private readonly Button _game, _locate;
    private readonly Dictionary<string, Button> _editors = [];
    private bool _checkingEditor = false;
    private readonly TextBlock _position = Look.Label("", 12, Look.Soft);
    private readonly TextBlock _save = Look.Label("", 12, Look.Soft);
    private readonly StackPanel _commands = new() { Orientation = Orientation.Horizontal, Spacing = 5 };
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(650) };
    private GameState _state;
    private string? _folder;
    private readonly Border _grip = CreateGrip();

    private static Border CreateGrip()
    {
        var dots = new UniformGrid
        {
            Columns = 2, Rows = 3, HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center, IsHitTestVisible = false
        };
        for (int i = 0; i < 6; i++)
            dots.Children.Add(new Border { Width = 3, Height = 3, Margin = new Thickness(2),
                CornerRadius = new CornerRadius(2), Background = Look.Soft });
        var grip = new Border
        {
            Name = "MoveGrip", MinWidth = 36, MinHeight = 32, Child = dots,
            Background = Look.Panel, Cursor = new Cursor(StandardCursorType.SizeAll)
        };
        grip.PointerEntered += (_, _) => grip.Background = Look.TileHover;
        grip.PointerExited += (_, _) => grip.Background = Look.Panel;
        ToolTip.SetTip(grip, "끌어서 도구 모음 이동");
        Avalonia.Automation.AutomationProperties.SetName(grip, "도구 모음 이동");
        return grip;
    }

    internal CompanionWindow(WorkbenchSession session, bool play = true)
    {
        _session = session;
        _keys = ReadKeys(KeysFile);
        _folder = session.Spec.Root;
        session.SaveStatus += ShowSave;
        session.ConfirmBackup = ConfirmBackup;
        Closing += (_, e) =>
        {
            if (_checkingEditor) { e.Cancel = true; return; }
            if (_session.Saving || _session.OwnedEditor(ToolsFile.WriterRole) != null)
            {
                // 연결형 Director가 살아 있는 동안 저장 수신기도 유지한다.
                e.Cancel = true;
                Note(_session.Saving ? "저장 중입니다. 저장이 끝난 뒤 다시 종료하세요."
                    : "저장 연결 유지 중 · 스토리에서 저장한 뒤 스토리 창을 닫으세요.");
            }

        };
        Closed += (_, _) => { session.ConfirmBackup = null; session.SaveStatus -= ShowSave; session.Suspended = true; };
        Title = "KED Studio";
        Background = Look.Nav;
        CanResize = false;
        WindowDecorations = Avalonia.Controls.WindowDecorations.None;
        ShowActivated = false;
        SizeToContent = SizeToContent.WidthAndHeight;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        DockPanel.SetDock(_grip, Dock.Left);
        _grip.PointerPressed += (_, e) =>
        {
            if (!e.GetCurrentPoint(_grip).Properties.IsLeftButtonPressed) return;
            e.Handled = true;
            BeginMoveDrag(e);
        };
        _grip.PointerReleased += (_, _) => PositionBar(false);
        var configure = Add("런처", Manage);
        AddTemplate();
        _game = Add("게임 열기", Play, true);
        _locate = Add("이 대사 고치기", Locate);
        Add("현재 장면", ShowScene);
        BindShortcut(_game, "새 프로젝트 / 게임 열기");
        BindShortcut(_locate, "이 대사 고치기");
        BindShortcut(_editors[ToolsFile.WriterRole] = Add("스토리", () => OpenEditor(ToolsFile.WriterRole)), "스토리");
        BindShortcut(_editors[ToolsFile.AssetsRole] = Add("리소스", () => OpenEditor(ToolsFile.AssetsRole)), "리소스");
        BindShortcut(_editors[ToolsFile.StagerRole] = Add("연출", () => OpenEditor(ToolsFile.StagerRole)), "연출");
        BindShortcut(configure, "런처");
        foreach (var entry in _editors) entry.Value.IsVisible = session.Spec.Tools.Any(t => t.Role == entry.Key);
        var settings = Add("설정", ShowSettings);
        const string gear = "M9 2h6l.5 3 2 1 3-1 2 5-2.5 2v1l2.5 2-2 5-3-1-2 1-.5 2H9l-.5-2-2-1-3 1-2-5L4 13v-1l-2.5-2 2-5 3 1 2-1z M8.5 12a3.5 3.5 0 1 0 7 0a3.5 3.5 0 1 0 -7 0";
        settings.Content = new StackPanel
        {
            Orientation = Orientation.Horizontal, Spacing = 6,
            Children = { Look.Icon(gear, Look.Soft, 16), Look.Label("설정", 14, Look.Soft) }
        };
        Avalonia.Automation.AutomationProperties.SetName(settings, "설정");
        BindShortcut(settings, "설정 · 작업 공간 배치");
        Screens.Changed += ScreensChanged;
        Closed += (_, _) => Screens.Changed -= ScreensChanged;
        ListenForKeys(this);

        UpdateKeyHints();
        var close = Add("×", Close);
        close.FontSize = 20;
        close.Width = 34;
        close.Padding = new Thickness(0);
        close.HorizontalContentAlignment = HorizontalAlignment.Center;
        close.VerticalContentAlignment = VerticalAlignment.Center;
        ToolTip.SetTip(close, "도구 모음 닫기");
        Avalonia.Automation.AutomationProperties.SetName(close, "도구 모음 닫기");
        _save.IsVisible = false;
        _save.MaxWidth = 640;
        _save.TextWrapping = TextWrapping.Wrap;
        _note.MaxWidth = 640;
        _note.TextTrimming = TextTrimming.CharacterEllipsis;
        var body = new StackPanel { Margin = new Thickness(4, 7, 9, 7), Spacing = 5, Children = { _commands, _position, _save, _note } };
        Content = new DockPanel { Children = { _grip, body } };
        Opened += (_, _) =>
        {
            _session.Suspended = false;
            _session.ObservePlayer(true);
            if (play) { Play(); _restoreFolder = _folder; } else Refresh();
            PositionBar(true);
            _timer.Start();
        };
        _timer.Tick += async (_, _) =>
        {
            Refresh();
            WatchWindows();
            if (!_locating && _state == GameState.Running && await _session.FollowPlayerLine() is { } message && IsVisible)
                Note(message);
        };
        Closed += (_, _) =>
        {
            _timer.Stop();
            if (!_session.WorkspaceInUse(_session.Spec.Root)) _session.ObservePlayer(false);


        };
    }

    protected override Type StyleKeyOverride => typeof(Window);

    private Button Add(string label, Action run, bool primary = false)
    {
        var button = Look.Paint(new Button { Content = label, Padding = new Thickness(10, 5), MinHeight = 31 },
            primary ? ButtonKind.Primary : ButtonKind.Text);
        button.Click += (_, _) => run();
        _commands.Children.Add(button);
        return button;
    }

    private void ShowSave(string text)
    {
        _save.Text = text;
        _save.IsVisible = text.Length > 0;
    }

    private void Note(string text)
    {
        _note.Text = text;
        FormatNote();
        ToolTip.SetTip(_note, text);
    }

    private void FormatNote()
    {
        bool vertical = _commands.Orientation == Orientation.Vertical;
        bool steps = _note.Text?.Contains('\n') == true;
        _note.MaxLines = steps ? 0 : vertical ? 3 : 1;
        _note.TextWrapping = steps || vertical ? TextWrapping.Wrap : TextWrapping.NoWrap;
        if (steps) Dispatcher.UIThread.Post(() => PositionBar(false));
    }

    private Task<bool> ConfirmBackup(string files)
    {
        var cancel = new Button { Content = "보류", IsDefault = true, IsCancel = true };
        var yes = new Button { Content = "원본 백업 후 다시 합성" };
        var dialog = new Window { Title = "게임 원본 변경 감지", Width = 460, SizeToContent = SizeToContent.Height,
            WindowStartupLocation = WindowStartupLocation.CenterScreen, CanResize = false,
            Content = new StackPanel { Margin = new Thickness(20), Spacing = 12, Children =
            {
                new ScrollViewer { MaxHeight = 230, Content = new TextBlock { Text = files, TextWrapping = TextWrapping.Wrap } },
                new TextBlock { Text = "다시 합성하면 수동 변경은 작품의 .ked-backup 폴더에만 남습니다.",
                    TextWrapping = TextWrapping.Wrap },
                new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10, Children = { cancel, yes } }
            } } };
        cancel.Click += (_, _) => dialog.Close(false);
        yes.Click += (_, _) => dialog.Close(true);
        return dialog.ShowDialog<bool>(this);
    }

}
