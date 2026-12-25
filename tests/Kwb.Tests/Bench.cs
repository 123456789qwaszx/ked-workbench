using Kwb.Core;
using Ked.Workbench;

namespace Kwb.App.Tests;

internal sealed class Bench : IDisposable
{
    public string Work { get; } = Directory.CreateTempSubdirectory().FullName;
    public WorkbenchSession Open() => new(Kwb.Core.Tests.FakeProject.Spec(Work));
    public void Dispose() => Directory.Delete(Work,true);
}
