using Ked.Workbench;
namespace Kwb.Tests;

public class ContractTests
{
    [Fact]
    public async Task RoundTrip()
    {
        using var stream = new MemoryStream();
        var cmd = new Command(2,Start.NewId(),Start.NewId(),Start.NewId(),"Activate",new("한글 경로"));
        await Wire.Write(stream, cmd, default);
        stream.Position = 0;
        Assert.Equal(cmd, await Wire.Read<Command>(stream, default));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(131073)]
    public async Task InvalidFrame(int length)
    {
        using var stream = new MemoryStream(BitConverter.GetBytes(length));
        await Assert.ThrowsAsync<InvalidDataException>(() => Wire.Read<Command>(stream, default));
    }

    [Fact]
    public void SplitAuthority()
    {
        Assert.NotEqual(Wire.Pipe("one"), Wire.Pipe("one", true));
        Assert.Throws<InvalidDataException>(() => Start.CheckPath("relative"));
    }
}
