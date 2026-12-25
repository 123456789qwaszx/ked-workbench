using System.Diagnostics;
using System.Text.Json;
using Ked.Workbench;

// Compile the Launcher's own sender/listener and exercise the packaged Workbench process.
var exe = Path.GetFullPath(args.Single());
var settings = Directory.CreateTempSubdirectory("KWB L08 ");
var root = settings.CreateSubdirectory("작품").FullName;
var manifest = Path.Combine(root,"ked-project.json");
var project = Start.NewId();
File.WriteAllBytes(manifest,JsonSerializer.SerializeToUtf8Bytes(new Manifest("ked-project/2",project,"시험",
    new("ked-template-classic","0.7.2",new string('a',64),1,1)),Wire.Json));
var start = new Start(2,Start.NewId(),Start.Now+90,root,project,Binary.Capture(manifest).Hash,settings.FullName,
    true,false,null,[],"Player 없음",[new("writer","writer","Director","0.0.0",null,"설치 필요",null)]);
start.Validate();
using var stop = new CancellationTokenSource();
var shown = new TaskCompletionSource();
var listener = Control.Listen(Wire.Pipe(start.Settings,true),cmd =>
{
    if (cmd.Session != start.Id || cmd.ProjectId != project || cmd.Action != "Show") throw new InvalidDataException();
    shown.TrySetResult();
    return Task.FromResult(new Status(start.Id,project,start.ProjectHash,root,true,"Closed",false,false,false));
},stop.Token);
Process Launch(Start session)
{
    string path = Path.Combine(start.Settings,session.Id+".json");
    File.WriteAllBytes(path,JsonSerializer.SerializeToUtf8Bytes(session,Wire.Json));
    var info = new ProcessStartInfo(exe) { UseShellExecute = false, WorkingDirectory = Path.GetDirectoryName(exe)!,
        ArgumentList = { "--session", path } };
    info.Environment[Start.Ticket] = Binary.Capture(path).Hash;
    return Process.Start(info)!;
}
Task<Status?> Send(string action,bool discover=false) => Control.Send(Wire.Pipe(start.Settings),
    new(2,discover ? null : start.Id,discover ? null : project,Start.NewId(),action,new()),5000);
using var child = Launch(start);
try
{
    var state = await Send("GetState",true);
    if (state?.Pid != child.Id || state.Session != start.Id || state.Root != root || state.ProjectHash != start.ProjectHash ||
        state.ProjectId != project || state.Game != "Closed" || !state.Visible) throw new InvalidDataException("GetState");
    using var duplicate = Launch(start with { Id = Start.NewId() });
    if (!duplicate.WaitForExit(8000) || duplicate.ExitCode != 0 || (await Send("Activate"))?.Pid != child.Id)
        throw new InvalidDataException("Activate");
    using var replay = Launch(start);
    if (!replay.WaitForExit(8000) || replay.ExitCode != 1) throw new InvalidDataException("Replay");
    if ((await Send("Close"))?.Result != "ok") throw new InvalidDataException("Close");
    await shown.Task.WaitAsync(TimeSpan.FromSeconds(5));
    if (!child.WaitForExit(5000) || child.ExitCode != 0 || Directory.EnumerateDirectories(root).Any())
        throw new InvalidDataException("Exit");
    Console.WriteLine("PASS Launcher v2 GetState Activate replay Close Show empty");
}
finally
{
    if (!child.HasExited) await Send("Close");
    stop.Cancel();
    await listener;
    if (child.WaitForExit(5000)) settings.Delete(true);
}
