using H.Core;
foreach(var code in Enumerable.Range(0,256)){
 if(Bus.Valid(true,(byte)code)!=(code>=1 && code<=4)) throw new Exception("Music protocol");
 if(Bus.Valid(false,(byte)code)!=(code==5 || code==6)) throw new Exception("Queue protocol");
}
foreach(var dark in new[]{true,false})
 foreach(var violet in new[]{true,false})
  if(!H.UI.Glass.Surface(dark,violet).IsFrozen) throw new Exception("Brush not frozen");
Console.WriteLine("512 command checks and four theme checks passed");
if(Environment.GetEnvironmentVariable("GITHUB_ACTIONS")=="true" && Environment.GetEnvironmentVariable("RUNNER_ENVIRONMENT")=="github-hosted") {
    using var registry=Microsoft.Win32.Registry.CurrentUser.CreateSubKey(@"Software\TrafficWatch");
    var previous=registry.GetValue("CompanionStatus");
    try {
        registry.SetValue("CompanionStatus",0);
        if(await Bus.Send(ActionCode.Toggle)) throw new Exception("Opt-out failed");
        registry.SetValue("CompanionStatus",1);
        using var stop=new CancellationTokenSource(15000);
        var media=Bus.Listen(true,c=>c==ActionCode.Toggle,stop.Token);
        var queue=Bus.Listen(false,c=>c==ActionCode.ResumeQueue,stop.Token);
        if(!await Bus.Send(ActionCode.Toggle) || !await Bus.Send(ActionCode.ResumeQueue)) throw new Exception("Pipe round trip failed");
        stop.Cancel();
        await Task.WhenAll(media,queue);
        Console.WriteLine("Current-user command pipes and opt-out passed");
    }finally{
        if(previous==null)registry.DeleteValue("CompanionStatus",false);
        else registry.SetValue("CompanionStatus",previous);
    }
}