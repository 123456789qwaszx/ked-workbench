using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Kwb.Core.Tests;

public sealed partial class ProjectSessionTests
{
    private const string Tale = "day";
    private static DisplayReport Display(string folder, string ticket)
    {
        var parts = ticket.Split(':');
        return new(2,parts[1],Tale,parts[2],1,"line:rain_1","play",true,0,null,1234);
    }

    [Fact]
    public void 다른_작품과_지난_세션과_이전_요청은_현재_응답을_바꾸지_않는다()
    {
        using TempFolder bench = new();
        var request = new ReadingRequest(Guid.NewGuid().ToString("N"), Tale, null, "revision","studioHome",true);
        using var channel = new ReadingChannel(bench.Root, request);
        channel.Attach(new FakeStarter().Start("","",[]).Process!);
        var current = Display(bench.Root, channel.Ticket) with { Revision = 4 };
        channel.Receive(current);
        Assert.Equal(current, channel.Read().Report);
        foreach (var stale in new[]
        {
            current with { ProjectId = "other", Revision = 9 },
            current with { Session = "old", Revision = 9 },
            current with { Request = "late", Revision = 9 },
            current with { Mode = "previewLine", Revision = 9 },
            current with { Pid = 999, Revision = 9 },
            current with { Revision = 3, Line = "line:old" },
            current with { Line = "line:other" },
            current with { Edit = 1, Result = "applied" },
        })
        {
            channel.Receive(stale);
            Assert.Equal(current, channel.Read().Report);
        }
        var next = request with { Id = Guid.NewGuid().ToString("N"), Line = current.Line, Intent = "previewLine" };
        channel.Begin(next);
        channel.Receive(current);
        channel.Receive(current with { Request = next.Id });
        channel.Receive(current with { Request = next.Id, Mode = "previewLine", Line = "line:wrong" });
        Assert.Null(channel.Read().Report);
        var preview = current with { Request = next.Id, Mode = "previewLine" };
        channel.Receive(preview);
        Assert.Equal(preview, channel.Read().Report);
    }

    [Fact]
    public void 문구_전송과_표시_확인은_별개이며_재진입한_줄에_적용하지_않는다()
    {
        using TempFolder bench = new();
        var request = new ReadingRequest(Guid.NewGuid().ToString("N"), Tale, null, null,"studioHome",true);
        using var channel = new ReadingChannel(bench.Root, request);
        channel.Attach(new FakeStarter().Start("","",[]).Process!);
        var current = Display(bench.Root, channel.Ticket);
        channel.Receive(current);
        Assert.True(channel.Queue(request.Id, 1, 0, "새 말"));
        Assert.False(channel.Queue(request.Id, 1, 0, "다른 말"));
        var applied = current with { Edit = 1, Result = "applied" };
        channel.Receive(applied);
        Assert.True(channel.Read().Pending);
        Assert.Contains("text", JsonSerializer.Serialize(channel.Receive(current)));
        Assert.DoesNotContain("text", JsonSerializer.Serialize(channel.Receive(current)));
        channel.Receive(applied);
        Assert.False(channel.Read().Pending);
        channel.Receive(current);
        Assert.Equal(applied, channel.Read().Report);
        var repeated = current with { Revision = 2 };
        channel.Receive(repeated);
        Assert.False(channel.Queue(request.Id, 1, 1, "옛 말"));
        channel.Receive(applied);
        Assert.Equal(repeated, channel.Read().Report);
    }

}
