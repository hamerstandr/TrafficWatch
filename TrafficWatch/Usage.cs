using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
using TrafficWatch.Services.Detail;
namespace TrafficWatch;
internal static class Usage {
    static readonly Dictionary<string,(long up,long down)> totals = new();
    public static void Add(IEnumerable<UDOneItem> items) {
        foreach(var item in items) {
            string key;
            try { using var p=Process.GetProcessById(item.ProcessID); key=p.ProcessName; }
            catch { key="Exited / unknown"; }
            lock(totals) {
                totals.TryGetValue(key,out var old);
                totals[key]=(old.up+item.Upload, old.down+item.Download);
            }
        }
    }
    public static object Snapshot(){
        lock(totals) return totals.OrderByDescending(x=>x.Value.up+x.Value.down)
            .Select(x=>new { Application=x.Key, UploadBytes=x.Value.up, DownloadBytes=x.Value.down }).ToArray();
    }
}