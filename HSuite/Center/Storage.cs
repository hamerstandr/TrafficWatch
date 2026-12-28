using System;
using System.IO;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;
namespace H.Center;

public sealed class Storage: Window
{
    internal record Entry(string Path,long Bytes);
    internal static (long files,long bytes,int skipped,Entry[] largest) Scan(string root,CancellationToken cancel)
    {
        long files=0,bytes=0; int skipped=0;
        var top=new PriorityQueue<Entry,long>();
        var pending=new Stack<string>(); pending.Push(root);
        while(pending.TryPop(out var dir)){
            cancel.ThrowIfCancellationRequested();
            try{
                foreach(var item in new DirectoryInfo(dir).EnumerateFileSystemInfos()){
                    cancel.ThrowIfCancellationRequested();
                    try{
                        if((item.Attributes&FileAttributes.ReparsePoint)!=0){skipped++;continue;}
                        if(item is DirectoryInfo sub){pending.Push(sub.FullName);continue;}
                        if(item is FileInfo file){
                            var n=file.Length; files++; bytes+=n;
                            top.Enqueue(new Entry(item.FullName,n),n);
                            if(top.Count>100)top.Dequeue();
                        }
                    }catch(Exception e) when(e is IOException or UnauthorizedAccessException){skipped++;}
                }
            }catch(Exception e) when(e is IOException or UnauthorizedAccessException){skipped++;}
        }
        return(files,bytes,skipped,top.UnorderedItems.Select(x=>x.Element).OrderByDescending(x=>x.Bytes).ToArray());
    }
    public Storage()
    {
        Title="H.Storage   /   فضای دیسک";Width=850;Height=570;
        var box=new DockPanel{Margin=new Thickness(22)};Content=box;
        var row=new StackPanel{Orientation=Orientation.Horizontal};
        DockPanel.SetDock(row,Dock.Top); box.Children.Add(row);
        var select=new Button{Content="انتخاب پوشه یا درایو",Padding=new Thickness(12,7,12,7)};
        var stop=new Button{Content="توقف",Padding=select.Padding,Margin=new Thickness(6,0,0,0)};
        row.Children.Add(select); row.Children.Add(stop);
        var summary=new TextBlock{Text="۱۰۰ فایل بزرگ • فقط خواندنی",Margin=new Thickness(0,14,0,14),TextWrapping=TextWrapping.Wrap};
        DockPanel.SetDock(summary,Dock.Top);box.Children.Add(summary);
        var table=new DataGrid{IsReadOnly=true,AutoGenerateColumns=true,CanUserAddRows=false,Foreground=System.Windows.Media.Brushes.Black};
        box.Children.Add(table);
        CancellationTokenSource? active=null;
        stop.Click+=(_,_)=>active?.Cancel();Closed+=(_,_)=>active?.Cancel();
        select.Click+=async(_,_)=>{
            var dlg=new Microsoft.Win32.OpenFolderDialog();
            if(dlg.ShowDialog()!=true)return;
            var folder=dlg.FolderName;
            select.IsEnabled=false;summary.Text="در حال بررسی…";table.ItemsSource=null;
            using var cts=new CancellationTokenSource();active=cts;
            try{
                var result=await Task.Run(()=>Scan(folder,cts.Token));
                table.ItemsSource=result.largest;
                summary.Text=$"{result.files:N0} files • {result.bytes/1048576d:N2} MiB • {result.skipped} skipped";
            }catch(OperationCanceledException){summary.Text="متوقف شد";}
            catch(Exception e){summary.Text=e.Message;}
            finally{active=null;select.IsEnabled=true;}
        };
    }
}