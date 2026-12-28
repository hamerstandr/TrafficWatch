using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using QRCoder;
using H.Core;
namespace H.Center;

public sealed class LinkWindow:Window
{
    readonly TextBox url=new(){Padding=new Thickness(10)};
    readonly TextBlock status=new(){TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,14,0,14)};
    readonly Image qr=new(){Height=270,Width=270};
    readonly Button start=new(){Content="شروع نشست خصوصی",Padding=new Thickness(12)};
    readonly CancellationTokenSource life=new();
    WebApplication? server;
    readonly string mode;
    public LinkWindow(string name){
        mode=name;
        Title="H."+char.ToUpper(name[0])+name.Substring(1);
        Width=505;Height=690;
        var panel=new StackPanel{Margin=new Thickness(24)};
        Content=new ScrollViewer{Content=panel};
        panel.Children.Add(new TextBlock{Text=Title,FontSize=30});
        panel.Children.Add(new TextBlock{Text="Private HTTPS address • 15 minutes\n"+(name switch{
            "drop"=>"Only selected files. Approve incoming files on this computer.",
            "remote"=>"Enable Local companion status in TrafficWatch. The paired phone can control playback and resumable downloads.",
            "clipboard"=>"Confirm each text exchange on this computer.",
            _=>"Only selected photos. Recipients can save copies."
        }),TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,12,0,14)});
        url.Text=Environment.GetEnvironmentVariable("HSUITE_URL")??("https://"+(Environment.GetEnvironmentVariable("HSUITE_LAN_IP")??"localhost")+":17484/");
        panel.Children.Add(url);panel.Children.Add(start);panel.Children.Add(status);panel.Children.Add(qr);
        start.Click+=async(_,_)=>{
            start.IsEnabled=false;
            try{if(server!=null)await Stop();else await Launch();}
            catch(Exception e){await Stop();status.Text=e.Message;}
            finally{start.IsEnabled=true;}
        };
        Closed+=async(_,_)=>{life.Cancel();await Stop();};
    }
    async Task Launch(){
        var address=new Uri(url.Text.Trim());
        if(address.Scheme!="https" || address.PathAndQuery!="/" || address.Fragment!="" || address.UserInfo!="")
            throw new InvalidOperationException("Enter a private HTTPS origin without a path.");
        var files=Array.Empty<string>();
        if(mode is "gallery" or "drop"){
            var pick=new Microsoft.Win32.OpenFileDialog{Multiselect=true,Filter=mode=="gallery"?"Photos|*.jpg;*.jpeg;*.png;*.webp":"Files|*.*"};
            if(pick.ShowDialog(this)==true)files=pick.FileNames;
            else if(mode=="gallery")return;
        }
        var lan=Environment.GetEnvironmentVariable("HSUITE_LAN_IP");
        var ip=string.IsNullOrEmpty(lan)?IPAddress.Loopback:IPAddress.Parse(lan);
        var bytes=ip.GetAddressBytes();
        X509Certificate2? cert=null;
        if(!ip.Equals(IPAddress.Loopback)){
            if(bytes.Length!=4 || !(bytes[0]==10 || bytes[0]==192&&bytes[1]==168 || bytes[0]==172&&bytes[1]>=16&&bytes[1]<=31))
                throw new InvalidOperationException("Private IPv4 required");
            using var store=new X509Store(StoreName.My,StoreLocation.CurrentUser);
            store.Open(OpenFlags.ReadOnly);
            cert=store.Certificates.Cast<X509Certificate2>().FirstOrDefault(c=>c.HasPrivateKey&&c.NotBefore<DateTime.Now&&c.NotAfter>DateTime.Now&&
                string.Equals(c.Thumbprint,Environment.GetEnvironmentVariable("HSUITE_TLS_CERT"),StringComparison.OrdinalIgnoreCase));
            if(cert==null || address.Port!=17484)throw new InvalidOperationException("Set HSUITE_TLS_CERT and use HTTPS port 17484.");
        }else if(address.IsLoopback) throw new InvalidOperationException("Set HSUITE_LAN_IP and HSUITE_TLS_CERT or enter a private HTTPS proxy forwarding to 127.0.0.1:17484.");
        var key=Token();
        var app=Create(mode,files,key,ip,cert,Approve);
        server=app;
        await app.StartAsync(life.Token);
        if(life.IsCancellationRequested){await Stop();return;}
        using var data=QRCodeGenerator.GenerateQrCode(address.AbsoluteUri+"#"+key,QRCodeGenerator.ECCLevel.M);
        using var image=new PngByteQRCode(data);
        using var stream=new MemoryStream(image.GetGraphic(8));
        var bitmap=new BitmapImage();
        bitmap.BeginInit();bitmap.CacheOption=BitmapCacheOption.OnLoad;bitmap.StreamSource=stream;bitmap.EndInit();
        qr.Source=bitmap;
        start.Content="قطع ارتباط";url.IsReadOnly=true;
        status.Text="QR را فقط با گوشی خودتان اسکن کنید. برای لغو دسترسی این پنجره را ببندید.";
        _=Expire(app);
    }
    static string Token()=>Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
    async Task Expire(WebApplication app){
        try{await Task.Delay(TimeSpan.FromMinutes(15),life.Token);if(server==app)await Stop();}
        catch(OperationCanceledException){}
    }
    async Task Stop(){
        var app=server;server=null;qr.Source=null;status.Text="";url.IsReadOnly=false;start.Content="شروع نشست خصوصی";
        if(app!=null){
            using var limit=new CancellationTokenSource(1200);
            try{await app.StopAsync(limit.Token);}catch(OperationCanceledException){}
            await app.DisposeAsync();
        }
    }
    Task<string?> Approve(string action,string value)=>Dispatcher.InvokeAsync<string?>(()=>{
        if(server==null || life.IsCancellationRequested)return null;
        if(action=="file"){
            var save=new Microsoft.Win32.SaveFileDialog{FileName="received.bin",Title="Save incoming file • "+value+" bytes",OverwritePrompt=true};
            return save.ShowDialog(this)==true && !File.Exists(save.FileName)?save.FileName:null;
        }
        bool read=action=="read";
        string text=read?Clipboard.GetText():value;
        if(text.Length>8192)return null;
        string prompt=read?"Send this clipboard text to the paired phone?":"Replace the computer clipboard with this text?";
        if(MessageBox.Show(this,prompt+"\n\n"+text.Substring(0,Math.Min(text.Length,300))+"\n("+text.Length+")",Title,
            MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)!=MessageBoxResult.Yes || server==null)return null;
        if(!read)Clipboard.SetText(text);
        return read?text:"OK";
    }).Task;
    internal static WebApplication Create(string mode,string[] files,string key,IPAddress ip,X509Certificate2? cert,Func<string,string,Task<string?>> confirm)
    {
        var builder=WebApplication.CreateSlimBuilder(Array.Empty<string>());
        builder.Logging.ClearProviders();
        builder.WebHost.ConfigureKestrel(o=>{
            o.Limits.MaxConcurrentConnections=12;o.Limits.MaxRequestBodySize=256L*1024*1024;
            if(cert==null)o.Listen(IPAddress.Loopback,17484);
            else o.Listen(ip,17484,p=>p.UseHttps(cert));
        });
        var app=builder.Build();var session=Token();int paired=0,busy=0;
        var page=File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"companion.html"));
        app.Use(async(ctx,next)=>{
            var req=ctx.Request;
            ctx.Response.Headers["Cache-Control"]="no-store";
            ctx.Response.Headers["X-Content-Type-Options"]="nosniff";
            ctx.Response.Headers["Content-Security-Policy"]="default-src 'self'; frame-ancestors 'none'; script-src 'unsafe-inline'; style-src 'unsafe-inline'; base-uri 'none'";
            ctx.Response.Headers["Referrer-Policy"]="no-referrer";
            if(req.Path!="/" && (req.Headers["Sec-Fetch-Site"]=="cross-site" ||
              (req.Method=="POST" && req.Headers["X-HSuite"]!="1") ||
              (req.Path!="/pair" && (paired!=1 || req.Cookies["h_"+mode]!=session)))){
                ctx.Response.StatusCode=403;return;
            }
            await next();
        });
        app.MapGet("/",()=>Results.Content(page,"text/html; charset=utf-8"));
        app.MapPost("/pair",IResult (HttpContext ctx)=>{
            if(ctx.Request.Headers["X-Code"]!=key || Interlocked.Exchange(ref paired,1)!=0)return Results.Unauthorized();
            ctx.Response.Cookies.Append("h_"+mode,session,new CookieOptions{HttpOnly=true,SameSite=SameSiteMode.Strict,Secure=true,MaxAge=TimeSpan.FromMinutes(15)});
            return Results.Json(new{mode,names=files.Select(p=>Path.GetFileName(p)).ToArray()});
        });
        if(mode is "gallery" or "drop"){
            app.MapGet("/file/{id:int}",IResult (int id)=>{
                if(id<0 || id>=files.Length)return Results.NotFound();
                var f=files[id];
                if(mode=="drop")return Results.File(f,"application/octet-stream",Path.GetFileName(f),enableRangeProcessing:true);
                string? type=Path.GetExtension(f).ToLowerInvariant() switch{".png"=>"image/png",".jpg" or ".jpeg"=>"image/jpeg",".webp"=>"image/webp",_=>null};
                return type==null?Results.NotFound():Results.File(f,type);
            });
        }
        if(mode=="drop")app.MapPost("/upload",async Task<IResult> (HttpContext ctx)=>{
            var n=ctx.Request.ContentLength;
            if(n is null or <=0 or >268435456 || Interlocked.Exchange(ref busy,1)!=0)return Results.BadRequest();
            try{
                var target=await confirm("file",n.ToString()!);
                if(target==null || ctx.RequestAborted.IsCancellationRequested)return Results.StatusCode(403);
                string tmp=target+"."+Guid.NewGuid().ToString("N")+".part";
                try{
                    await using(var stream=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write,FileShare.None,65536,true)){
                        await ctx.Request.Body.CopyToAsync(stream,ctx.RequestAborted);
                        if(stream.Length!=n)return Results.BadRequest();
                    }
                    File.Move(tmp,target,false);
                    return Results.Ok();
                }finally{if(File.Exists(tmp))File.Delete(tmp);}
            }finally{Interlocked.Exchange(ref busy,0);}
        });
        if(mode=="clipboard")app.MapPost("/clip/{action}",async Task<IResult> (string action,HttpContext ctx)=>{
            if(action is not ("read" or "write") || ctx.Request.ContentLength is null or >32768 || Interlocked.Exchange(ref busy,1)!=0)return Results.BadRequest();
            try{
                using var reader=new StreamReader(ctx.Request.Body);
                var value=await reader.ReadToEndAsync(ctx.RequestAborted);
                if(value.Length>8192 || action=="write" && value.Length==0)return Results.BadRequest();
                var response=await confirm(action,value);
                return response==null?Results.StatusCode(403):Results.Text(response);
            }finally{Interlocked.Exchange(ref busy,0);}
        });
        if(mode=="remote")app.MapPost("/control/{id:int}",async Task<IResult> (int id)=>{
            if(id<1||id>6)return Results.BadRequest();
            return await Bus.Send((ActionCode)id)?Results.Ok():Results.Conflict();
        });
        return app;
    }
}