using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;
using System.Linq;
namespace H.Center;
internal static class Smoke
{
 internal static async Task Run(){
    var folder=Directory.CreateTempSubdirectory();
    try{
        string file=Path.Combine(folder.FullName,"one.txt");
        await File.WriteAllTextAsync(file,"test");
        var result=Storage.Scan(folder.FullName,CancellationToken.None);
        if(result.files!=1 || result.bytes!=4)throw new Exception("Storage scan");
        foreach(var mode in new[]{"drop","clipboard","gallery","remote"}){
            var dest=Path.Combine(folder.FullName,"saved.bin");
            Task<string?> Approve(string a,string v)=>Task.FromResult<string?>(a=="file"?dest:a=="read"?"test":null);
            await using var app=LinkWindow.Create(mode,new[]{file},"sample",IPAddress.Loopback,null,Approve);
            await app.StartAsync();
            try{
                using var http=new HttpClient(new HttpClientHandler{UseCookies=false}){BaseAddress=new Uri("http://127.0.0.1:17484")};
                http.DefaultRequestHeaders.Add("X-HSuite","1");
                async Task Check(Task<HttpResponseMessage> task,int code){
                    using var response=await task;
                    if((int)response.StatusCode!=code)throw new Exception(mode+" "+response.RequestMessage+" "+response.StatusCode);
                }
                await Check(http.GetAsync("/file/0"),403);
                http.DefaultRequestHeaders.Add("X-Code","sample");
                using var paired=await http.PostAsync("/pair",null);paired.EnsureSuccessStatusCode();
                http.DefaultRequestHeaders.Add("Cookie",paired.Headers.GetValues("Set-Cookie").First().Split(';')[0]);
                await Check(http.PostAsync("/pair",null),401);
                if(mode=="drop"){
                    await Check(http.GetAsync("/file/0"),200);
                    await Check(http.PostAsync("/upload",new StringContent("data")),200);
                    if(File.ReadAllText(dest)!="data")throw new Exception("Upload failed");
                }else if(mode=="gallery"){
                    await Check(http.GetAsync("/file/0"),404);
                    await Check(http.GetAsync("/file/1"),404);
                }else if(mode=="clipboard"){
                    await Check(http.PostAsync("/clip/read",new StringContent("")),200);
                    await Check(http.PostAsync("/clip/write",new StringContent("no")),403);
                }else await Check(http.PostAsync("/control/9",null),400);
                if(mode!="drop")await Check(http.PostAsync("/upload",new StringContent("data")),404);
            }finally{await app.StopAsync();}
        }
    }finally{folder.Delete(true);}
 }
}