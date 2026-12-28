using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using System.Diagnostics;
using System.Net.Http;
using System.Text.Json;

namespace H.Center;
public static class Program
{
    static readonly string root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,".."));
    [STAThread] public static void Main(string[] args)
    {
        if(args.Length==1 && args[0]=="--test-suite"){Smoke.Run().GetAwaiter().GetResult();return;}
        var app=new Application();
        H.UI.Glass.Install(true);
        var mode=args.Length==0?"home":args[0];
        if(mode=="storage"){app.Run(new Storage());return;}
        if(mode is "drop" or "clipboard" or "gallery" or "remote"){app.Run(new LinkWindow(mode));return;}
        var panel=new StackPanel{Margin=new Thickness(25)};
        var win=new Window{Title="H Suite",Content=new ScrollViewer{Content=panel},Width=510,Height=705,WindowStartupLocation=WindowStartupLocation.CenterScreen};
        H.UI.Glass.Attach(win,true);
        TextBlock Text(string text,int size=16)
        {
            var t=new TextBlock{Text=text,FontSize=size,Foreground=Brushes.White,Margin=new Thickness(4,8,4,10),TextWrapping=TextWrapping.Wrap};
            panel.Children.Add(t);return t;
        }
        Button Add(string name, Action action)
        {
            var button=new Button{Content=name,Padding=new Thickness(14,9,14,9),Margin=new Thickness(2,4,2,4),
                Background=new SolidColorBrush(Color.FromArgb(220,215,244,249)),FontSize=15};
            var rim=new FrameworkElementFactory(typeof(Border));
            rim.SetValue(Border.CornerRadiusProperty,new CornerRadius(14));
            rim.SetValue(Border.PaddingProperty,new Thickness(14,10,14,10));
            rim.SetValue(Border.BorderBrushProperty,Brushes.White);
            rim.SetValue(Border.BorderThicknessProperty,new Thickness(0.7));
            rim.SetValue(Border.BackgroundProperty,new TemplateBindingExtension(Button.BackgroundProperty));
            rim.AppendChild(new FrameworkElementFactory(typeof(ContentPresenter)));
            button.Template=new ControlTemplate(typeof(Button)){VisualTree=rim};
            button.MouseEnter+=(_,_)=>button.Background=Brushes.White;
            button.MouseLeave+=(_,_)=>button.Background=new SolidColorBrush(Color.FromArgb(220,215,244,249));
            button.Click+=(_,_)=>{try{action();}catch(Exception e){MessageBox.Show(e.Message);}};
            panel.Children.Add(button);return button;
        }
        void Launch(string relative,string args="")
        {
            var path=Path.Combine(root,relative);
            Process.Start(new ProcessStartInfo(path,args){WorkingDirectory=Path.GetDirectoryName(path)!,UseShellExecute=true});
        }
        if(mode=="focus"){
            win.Title="H.Focus";
            Text("H.Focus   /   تمرکز",24);
            var clock=Text("25:00",64);
            var remaining=TimeSpan.FromMinutes(25);
            var watch=new Stopwatch();
            var timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(250)};
            timer.Tick+=(_,_)=>{
                var left=remaining-watch.Elapsed;
                if(left<=TimeSpan.Zero){
                    if(watch.IsRunning) System.Media.SystemSounds.Asterisk.Play();
                    watch.Reset();remaining=left=TimeSpan.Zero;
                }
                clock.Text=left.ToString(@"mm\:ss");
            };
            timer.Start();
            Add("شروع یا مکث",()=>{if(watch.IsRunning)watch.Stop();else watch.Start();});
            Add("۲۵ دقیقه تمرکز",()=>{watch.Reset();remaining=TimeSpan.FromMinutes(25);});
            Add("۵ دقیقه استراحت",()=>{watch.Reset();remaining=TimeSpan.FromMinutes(5);});
        } else if(mode=="notes"){
            win.Title="H.Notes";
            Text("H.Notes   /   یادداشت محلی",22);
            var folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"HSuite");
            Directory.CreateDirectory(folder);
            var path=Path.Combine(folder,"notes.txt");
            var editor=new TextBox{Height=320,TextWrapping=TextWrapping.Wrap,AcceptsReturn=true,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,
                FlowDirection=FlowDirection.RightToLeft,Padding=new Thickness(10),FontSize=16};
            panel.Children.Add(editor);
            string original=File.Exists(path)?File.ReadAllText(path):"";
            editor.Text=original;
            var state=Text("فقط روی این رایانه");
            void Save(){
                if(original==editor.Text)return;
                if((File.Exists(path)?File.ReadAllText(path):"")!=original)throw new IOException("File changed elsewhere. Copy your edits before reloading.");
                var tmp=path+Guid.NewGuid().ToString("N");
                File.WriteAllText(tmp,editor.Text);
                File.Move(tmp,path,true);
                original=editor.Text;state.Text="ذخیره شد";
            }
            editor.TextChanged+=(_,_)=>state.Text="ویرایش شده";
            Add("ذخیره",Save);
            win.Closing+=(_,e)=>{try{Save();}catch(Exception x){e.Cancel=true;MessageBox.Show(x.Message);}};
        } else {
            Text("H Suite   /   مرکز برنامه‌ها",24);
            Add("TrafficWatch   •   شبکه و کنترل",()=>Launch(@"Traffic\TrafficWatch.exe"));
            Add("Music Player H   •   موسیقی",()=>Launch(@"Player\MusicPlayerH.exe"));
            Add("DownloadManagerH   •   دانلود",()=>Launch(@"Downloads\DownloadManagerH.exe"));
            Add("ToDoHWork2   •   کارها",()=>Launch(@"Tasks\ToDoHWork2.exe"));
            Add("H.Focus   •   تمرکز",()=>Launch(@"Center\H.Center.exe","focus"));
            Add("H.Notes   •   یادداشت",()=>Launch(@"Center\H.Center.exe","notes"));
            Add("H.Storage   •   تحلیل فضای دیسک",()=>Launch(@"Center\H.Center.exe","storage"));
            Text("MOBILE    •    جفت‌سازی خصوصی",13);
            Add("H.Drop   •   تبادل فایل",()=>Launch(@"Center\H.Center.exe","drop"));
            Add("H.Clipboard   •   اشتراک متن",()=>Launch(@"Center\H.Center.exe","clipboard"));
            Add("H.Gallery   •   گالری تصاویر",()=>Launch(@"Center\H.Center.exe","gallery"));
            Add("H.Remote   •   کنترل پخش و دانلود",()=>Launch(@"Center\H.Center.exe","remote"));
            Add("تغییر رنگ شیشه",()=>H.Core.Bus.SetViolet(!H.Core.Bus.Violet));
            var status=Text("به‌روزرسانی با تأیید شما",13);
            async void Update(){
                try{
                    using var client=new HttpClient{Timeout=TimeSpan.FromSeconds(15)};
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("HSuite/1.0");
                    using var response=JsonDocument.Parse(await client.GetStringAsync("https://api.github.com/repos/hamerstandr/TrafficWatch/actions/workflows/h-suite.yml/runs?branch=master&event=push&status=success&per_page=1"));
                    long run=response.RootElement.GetProperty("workflow_runs")[0].GetProperty("id").GetInt64();
                    if(run<=long.Parse(File.ReadAllText(Path.Combine(root,"build.txt")))){status.Text="نسخه به‌روز است";return;}
                    if(MessageBox.Show("دریافت بسته از گیت‌هاب و نصب خودکار پس از بررسی امضا؟ ابتدا برنامه‌های مجموعه را ببندید.","H Suite",MessageBoxButton.YesNo)==MessageBoxResult.Yes){
                        status.Text="در انتظار دریافت بسته در مرورگر…";
                        await Updater.Apply(client,run);
                        app.Shutdown();
                    }
                }catch(Exception e){status.Text=e.Message;}
            }
            Add("بررسی به‌روزرسانی مجموعه",Update);
        }
        app.Run(win);
    }
}