using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using TrafficWatch.View.Dashboard;
using TrafficWatch.Models.Dashboard;
static class Program
{
 [STAThread] static void Main(string[] args)
 {
  if(args.Length!=1) throw new ArgumentException("Expected new output directory");
  Directory.CreateDirectory(args[0]);
  var app=new Application();
  foreach(var name in new[]{"SystemThemeColors","SuiteVisual"})
    app.Resources.MergedDictionaries.Add(new ResourceDictionary{Source=new Uri("pack://application:,,,/TrafficWatch;component/Control/"+name+".xaml")});
  app.Resources["WindowForeground"]=Brushes.White;
  app.Resources["WindowBackground"]=new SolidColorBrush(Color.FromRgb(20,34,55));
  var info=new AddonInfo{Name="QA",Description="Synthetic only"};
  var monitor=new TrafficWatch.View.Monitor.MonitorProcess(-1);
  monitor.NewData(new System.Collections.Generic.List<TrafficWatch.Services.Detail.UDOneItem>{new(-1,512,1024)},1);
  if(monitor.Icon is null) throw new Exception("Missing taskbar icon");
  var monitorContent=(FrameworkElement)monitor.Content;
  monitor.Content=null;
  foreach(var size in new[]{new Size(420,360),new Size(640,480)})
   foreach(var target in new[]{("dashboard",(FrameworkElement)new DashboardView()),("system",new SystemMonitorTab(info,true)),("download",new DownloadManagerTab(info,true)),("music",new MusicPlayerTab(info)),("generic",new GenericAddonTab(info)),("monitor",monitorContent)})
   {
    var border=new Border{Background=(Brush)app.Resources["WindowBackground"],Child=target.Item2};
    border.Measure(size); border.Arrange(new Rect(size)); border.UpdateLayout();
    if(target.Item2.ActualWidth<300 || target.Item2.ActualHeight<250) throw new Exception("Insufficient surface: "+target.Item1);
    var bmp=new RenderTargetBitmap((int)size.Width,(int)size.Height,96,96,PixelFormats.Pbgra32);
    bmp.Render(border);var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(bmp));
    using var file=File.Create(Path.Combine(args[0],target.Item1+"-"+size.Width+".png"));encoder.Save(file);
    if(target.Item1=="monitor")
    {
     var chart=(TrafficWatch.Control.ChartTraffic)monitor.FindName("Chart1");
     var canvas=(Canvas)chart.FindName("PART_ChartCanvas");
     if(canvas.Children.Count!=2) throw new Exception("Expected two traffic lines");
     var receive=(System.Windows.Shapes.Path)canvas.Children[0];
     var send=(System.Windows.Shapes.Path)canvas.Children[1];
     if(send.StrokeDashArray.Count==0 || receive.StrokeDashArray.Count!=0) throw new Exception("Traffic line patterns differ incorrectly");
     if(!SystemParameters.HighContrast &&
       (((SolidColorBrush)receive.Stroke).Color!=Color.FromRgb(108,235,221) ||
        ((SolidColorBrush)send.Stroke).Color!=Color.FromRgb(255,158,158))) throw new Exception("Traffic palette mapping incorrect");
    }
    Console.WriteLine("PASS "+target.Item1+" "+size);
    border.Child=null;
   }
 }
}
