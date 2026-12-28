using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Text.Json;

namespace H.Center;
internal static class Updater
{
    internal static async Task Apply(HttpClient client,long run)
    {
        const string repo="hamerstandr/TrafficWatch";
        using var list=JsonDocument.Parse(await client.GetStringAsync($"https://api.github.com/repos/{repo}/actions/runs/{run}/artifacts"));
        var entry=list.RootElement.GetProperty("artifacts").EnumerateArray().Single(x=>
            x.GetProperty("name").GetString()=="H-Suite-Windows-x64" && !x.GetProperty("expired").GetBoolean());
        var digest=entry.GetProperty("digest").GetString();
        if(digest==null || !digest.StartsWith("sha256:") || digest.Length!=71)throw new InvalidDataException("No GitHub digest");
        long id=entry.GetProperty("id").GetInt64();
        Process.Start(new ProcessStartInfo($"https://github.com/{repo}/actions/runs/{run}/artifacts/{id}"){UseShellExecute=true});
        var picker=new Microsoft.Win32.OpenFileDialog{Title="Select the downloaded H Suite ZIP",Filter="ZIP|*.zip",InitialDirectory=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),"Downloads")};
        if(picker.ShowDialog()!=true)throw new OperationCanceledException();
        var zip=picker.FileName;
        var path=await Task.Run(()=>Verify(zip,digest.Substring(7)));
        Process.Start(new ProcessStartInfo(path,"/SILENT /NORESTART /NOCLOSEAPPLICATIONS /SP-"){UseShellExecute=true});
    }
    static string Verify(string file,string expected)
    {
        using var input=File.OpenRead(file);
        if(!Convert.ToHexString(SHA256.HashData(input)).Equals(expected,StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("ZIP does not match the latest successful GitHub build");
        input.Position=0;
        using var zip=new ZipArchive(input,ZipArchiveMode.Read);
        var folder=Directory.CreateTempSubdirectory("HSuite-");
        try {
            string Extract(string name,long limit)
            {
                var item=zip.GetEntry(name)??throw new InvalidDataException(name);
                if(item.Length>limit)throw new InvalidDataException(name);
                var target=Path.Combine(folder.FullName,name);
                item.ExtractToFile(target);
                return target;
            }
            var exe=Extract("H-Suite-Setup.exe",1024L*1024*1024);
            using var cert=X509CertificateLoader.LoadCertificateFromFile(Extract("H-Suite.cer",16384));
            using var rsa=cert.GetRSAPublicKey()??throw new InvalidDataException();
            var signature=File.ReadAllBytes(Extract("H-Suite-Setup.sig",2048));
            using var data=File.OpenRead(exe);
            if(!rsa.VerifyData(data,signature,HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1))
                throw new InvalidDataException("Invalid package signature");
            return exe;
        }catch{folder.Delete(true);throw;}
    }
}