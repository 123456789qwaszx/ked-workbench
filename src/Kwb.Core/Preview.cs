namespace Kwb.Core;
public sealed partial class WorkbenchSession
{
    public IStartedProcess? OwnedGame(string folder) => null;
    public string ShowGame(string folder) => "";
    public GameState InspectGame(string folder) => GameState.Closed;
    public void ObservePlayer(bool enabled) { }
}
