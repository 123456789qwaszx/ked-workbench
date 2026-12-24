using Kwb.Core;
using Ked.Workbench;

namespace Kwb.App.Tests;

internal sealed class Bench : IDisposable
{
    public string Work { get; } = Directory.CreateTempSubdirectory().FullName;
    public WorkbenchSession Open() => new(new(1,Start.NewId(),Start.Now+60,Work,"작품","day",Work,true,
        "정통 비주얼 노벨","게임 열기",null,null,[],null,null,
        new[]{"writer","assets","stager"}.Select(role => new Tool(role,role,role,null,null,null,null)).ToArray()));
    public void Dispose() => Directory.Delete(Work,true);
}
