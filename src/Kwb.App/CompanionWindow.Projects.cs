using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Kwb.Core;

namespace Kwb.App;

internal sealed partial class CompanionWindow
{
    internal readonly IBrush TemplateWarning = Look.Brush("#F2CE55");
    private readonly TextBlock _templateName = Look.Label("", 13, Look.Text, FontWeight.SemiBold);
    private readonly Avalonia.Controls.Shapes.Ellipse _light = Look.Dot(Look.Brush("#F2CE55"), 9);
    private readonly StackPanel _template = new()
    {
        Orientation = Orientation.Horizontal, Spacing = 7,
        Margin = new Thickness(7, 0), MinHeight = 31
    };
    private void AddTemplate()
    {
        var spec = _session.Spec;
        _templateName.Text = spec.Template;
        _light.Fill = spec.Problem != null ? Look.Blocked : spec.Player == null ? TemplateWarning : Look.Ok;
        string info = $"{spec.Template} · {spec.Problem ?? spec.Detail}\n작품 · {spec.Name}";
        ToolTip.SetTip(_template, info);
        AutomationProperties.SetName(_template, info);
        _templateName.MaxWidth = 188;
        _templateName.TextTrimming = TextTrimming.CharacterEllipsis;
        _template.Children.Add(_light);
        _template.Children.Add(_templateName);
        _commands.Children.Add(_template);
    }

}
