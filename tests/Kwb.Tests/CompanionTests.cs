using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Kwb.Core.Tests;
using Kwb.Core;
using Ked.Workbench;

namespace Kwb.App.Tests;

public sealed partial class ProjectWindowTests
{
    [Fact]
    public void ToolbarCloseIconHasAccessibleNameAndClosesIdleBar()
    {
        using Bench bench = new();
        HeadlessUi.Run(() =>
        {
            var bar = new CompanionWindow(bench.Open());
            bar.Show();
            var close = bar.GetVisualDescendants().OfType<Button>().Single(b => Equals(b.Content, "×"));
            Assert.Equal("도구 모음 닫기", Avalonia.Automation.AutomationProperties.GetName(close));
            Assert.Equal("도구 모음 닫기", ToolTip.GetTip(close));
            bar.GetVisualDescendants().OfType<Button>().Single(b => Equals(b.Content, "×")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.False(bar.IsVisible);
        });
    }

    [Fact]
    public void CompanionRestoresInsideRemainingWorkArea()
    {
        var work = new Avalonia.PixelRect(-1440, 40, 1440, 860);
        Assert.Equal(new Avalonia.PixelPoint(-480, 40), CompanionWindow.Fit(work, new(480, 80), new(300, -50), false));
        Assert.Equal(new Avalonia.PixelPoint(-960, 56), CompanionWindow.Fit(work, new(480, 80), default, true));
    }

    [Fact]
    public void CompanionStaysExpandedWithoutStartingEditors()
    {
        using Bench bench = new();
        var starter = new FakeStarter();
        var root = FakeProject.Make(bench.Work, "draft", "모래 시장");
        FakeProject.AddStory(root, "day", game: true);
        var session = MakeSession(root,starter);
        HeadlessUi.Run(() =>
        {
            var bar = new CompanionWindow(session);
            bar.Show();
            try
            {
                Dispatcher.UIThread.RunJobs();
                bar.UpdateLayout();
                Assert.True(bar.Bounds.Height < 150);
                RenderShots.Save(bar, "toolbar");
                bar.Flip();
                Dispatcher.UIThread.RunJobs();
                bar.UpdateLayout();
                RenderShots.Save(bar, "vertical");
                bar.Flip();
                bar.ReturnToGame();
                Assert.DoesNotContain(bar.GetVisualDescendants().OfType<Button>(), b => b.Content is "접기" or "펼치기");
                Assert.Empty(starter.Started);
            }
            finally { bar.Close(); }
        });
    }

    [Fact]
    public void ClosingToolbarKeepsDirectorSaveConnectionUntilWriterExits()
    {
        using Bench bench = new();
        var starter = new FakeStarter();
        var root = FakeProject.Make(bench.Work);
        FakeProject.AddStory(root, "day", staging: true, game: true);
        var session = MakeSession(root,starter);

        HeadlessUi.Run(() =>
        {
            var bar = new CompanionWindow(session);
            bar.Show();
            try
            {
                Assert.False(bar.GetVisualDescendants().OfType<Button>().Single(b => Equals(b.Content, "이 대사 고치기")).IsEnabled);
                Assert.True(session.OpenTool("writer",session.Workbench()).Ok);
                bar.GetVisualDescendants().OfType<Button>().Single(b => Equals(b.Content, "×")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert.True(bar.IsVisible);
                Assert.NotNull(session.OwnedEditor(Kwb.Core.ToolsFile.WriterRole));
                Assert.Contains(bar.GetVisualDescendants().OfType<TextBlock>(), t => t.IsVisible && t.Text?.Contains("연결 유지") == true);
                bar.ReturnToGame();
                Assert.Single(starter.Started);
            }
            finally { starter.ExitsAtOnce = true; bar.Close(); }
            Assert.False(bar.IsVisible);
        });
    }
    private static WorkbenchSession MakeSession(string root,FakeStarter starter)
    {
        var path = KedProject.Read(root).Project!.Stories.Single().Manuscripts.Single();
        var writer = new Tool("writer","writer","스토리","1",path,Binary.Capture(path),null);
        return new(new Start(1,Start.NewId(),Start.Now+60,root,"작품","day",root,true,"Classic","",null,null,
            [],null,null,[writer]),starter);
    }
}
