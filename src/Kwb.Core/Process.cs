using System.Diagnostics;

namespace Kwb.Core;

/// <summary>런처가 연 프로세스 — 아직 도는지 묻는다(「재생」이 방금 켠 플레이어가 켜지는 중인지 안다).</summary>
public interface IStartedProcess
{
    bool HasExited { get; }
    int Id => 0;
    bool ShowWindow() => false;
    nint Handle => 0;
    bool RequestClose() => false;
}
