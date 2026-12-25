using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Automation;
using System.Windows.Markup;
using System.Reflection;
using System.Windows.Input;
using Microsoft.Win32;
using Forms=System.Windows.Forms;
using System.Threading;
using System.Windows.Threading;

[assembly:AssemblyTitle("WakePair")]
[assembly:AssemblyDescription("Keyboard and Mouse Keep Alive")]
[assembly:AssemblyProduct("WakePair")]
[assembly:AssemblyVersion("1.1.0.0")]
internal sealed class Dashboard {
    internal readonly Engine Engine;
    internal readonly Border Root;
    readonly Card[] cards;
    bool dark,preview;
    const string Key=@"HKEY_CURRENT_USER\Software\WakePair";
    const string StartupKey=@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run";
    static string Launch {get{return "\""+Assembly.GetExecutingAssembly().Location+"\" --tray";}}
    internal static SolidColorBrush Paint(string hex){var b=new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));b.Freeze();return b;}
    internal static string Read(string key,string name,string fallback){
        try{return Convert.ToString(Registry.GetValue(key,name,fallback)??fallback);}catch{return fallback;}
    }
    internal T Find<T>(string name) where T:class{return Root.FindName(name) as T;}
    internal void Save(string name,string value) {
        if(preview)return;
        try{Registry.SetValue(Key,name,value);}catch{Find<TextBlock>("Power").Text="Settings unavailable";}
    }
    static LinearGradientBrush Satin(double angle,params string[] colors) {
        var grad=new LinearGradientBrush(Colors.White,Colors.Black,angle);
        grad.GradientStops.Clear();
        for(int i=0;i<colors.Length;i++)grad.GradientStops.Add(new GradientStop(Paint(colors[i]).Color,i/(colors.Length-1.0)));
        grad.Freeze();
        return grad;
    }
    internal void Theme(bool night){
        dark=night;
        var r=Root.Resources;
        r["Base"]=dark?
            Satin(38,"#1E1F22","#111115","#45474D","#26272D","#0C0D10","#36383F","#17191E"):
            Satin(38,"#D8DADF","#F4F4F6","#B6BAC1","#E9EBEF","#F8F9FA","#C2C5CC","#ECEEF2");
        r["Card"]=dark?
            Satin(65,"#AE48494F","#AF25262B","#B817181C","#8C36373D"):
            Satin(65,"#EAFFFFFF","#9DF8F9FB","#95FDFDFE","#C5F8F9FC");
        r["Edge"]=dark?
            Satin(58,"#BBF3F4FF","#24CBCDCE","#5CA4A6AA","#19878B94","#8FD6D8DD"):
            Satin(58,"#FFFFFFFF","#B5FFFFFF","#6DA4A6AF","#E4FFFFFF","#FFFFFFFF");
        r["Soft"]=dark?Satin(88,"#9E676971","#8055545D","#D03B3D42"):Satin(88,"#D8FFFFFF","#96FAFAFC","#B4DBDDE2");
        r["Inset"]=dark?Satin(85,"#DA121316","#801A1B1F","#78292B30"):Satin(85,"#AEC9CCD2","#A9E0E2E7","#CFEEEFF3");
        r["Bevel"]=dark?Satin(90,"#AF090A0C","#263E3F48","#4CF6F6FE"):Satin(90,"#88858991","#43C6C8CE","#FCFFFFFF");
        r["Action"]=dark?Satin(90,"#FFFFFF","#E4E5EA","#CCCED5"):Satin(90,"#494A4F","#27282D","#141519");
        r["ActionText"]=dark?Brushes.Black:Brushes.White;
        r["Ink"]=Paint(dark?"#FAFAFB":"#19191C");
        r["Dim"]=Paint(dark?"#C5C6CC":"#505259");
        r["Line"]=Paint(dark?"#26FFFFFF":"#1E20222B");
        r["Faint"]=dark?Satin(90,"#414247","#676971"):Satin(90,"#A6A9B1","#C7C9D0");
        r["Link"]=r["Ink"];
    }
    internal Dashboard(Engine engine,bool sample){
        Engine=engine;preview=sample;
        using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("View.xaml"))Root=(Border)XamlReader.Load(stream);
        using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("Icon.png")){
            var image=new BitmapImage();image.BeginInit();image.StreamSource=stream;image.CacheOption=BitmapCacheOption.OnLoad;image.EndInit();image.Freeze();
            Find<Image>("Logo").Source=image;
        }
        Theme(!sample && Read(Key,"Dark",Read(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize","AppsUseLightTheme","1")=="0"?"1":"0")=="1");
        cards=engine.Devices.Select(d=>new Card(this,d,sample)).ToArray();
        Find<Button>("Theme").Click+=(s,e)=>{Theme(!dark);Update();Save("Dark",dark?"1":"0");};
        Find<CheckBox>("Nudge").Click+=(s,e)=>Engine.SetNudge(Find<CheckBox>("Nudge").IsChecked==true);
        var startup=Find<CheckBox>("Startup");startup.IsChecked=!sample && Read(StartupKey,"WakePair","")==Launch;
        startup.Click+=(s,e)=>{
            try{
                if(startup.IsChecked==true)Registry.SetValue(StartupKey,"WakePair",Launch);
                else if(Read(StartupKey,"WakePair","")==Launch)
                    using(var key=Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run",true))key.DeleteValue("WakePair",false);
            }catch{startup.IsChecked=!startup.IsChecked;MessageBox.Show("Could not change your sign-in preference.","WakePair");}
        };
        Find<Button>("Help").Click+=(s,e)=>MessageBox.Show(
            "Set hours, minutes and seconds, then start either timer. Stop to edit. While a timer has time left, WakePair asks Windows to keep the computer awake. The screen may still turn off.\n\n"+
            "Each type of input restarts its own timer, even after expiry. Choose a specific Bluetooth LE device under its heading to limit resets to that device and request its battery level every 30 seconds.\n\n"+
            "Optional pointer movement is local to Windows. It can affect idle status. Neither method guarantees that an accessory will stay awake. Test the first key or mouse movement after a long break.\n\n"+
            "Closing the window keeps the app in the system tray. Right-click the tray icon to quit.","How WakePair works");
        Engine.Update=Update;Update();
    }
    internal void Update(){
        foreach(var c in cards)c.Draw();
        var label=Find<TextBlock>("Power");
        label.Text=Engine.MissingInput?"No input monitor":Engine.Failed?"Sleep request failed":Engine.Holding?"PC awake":"Ready";
        Find<System.Windows.Shapes.Ellipse>("Dot").Fill=Engine.MissingInput||Engine.Failed?Paint("#E9912F"):Engine.Holding?(Brush)Root.FindResource("Ink"):Paint("#898C95");
    }
    internal sealed class Card {
        readonly Channel d;
        readonly Dashboard app;
        readonly Border box;
        readonly TextBlock name,state,sub;
        readonly TextBox[] fields=new TextBox[3];
        readonly Button start,source;

        T F<T>(string id) where T:class{return box.FindName(id) as T;}
        internal Card(Dashboard dashboard,Channel device,bool preview){
            app=dashboard;d=device;
            var template=(DataTemplate)app.Root.FindResource("Device");
            box=(Border)template.LoadContent();
            app.Find<StackPanel>("Cards").Children.Add(box);


            F<System.Windows.Shapes.Path>("Glyph").Data=Geometry.Parse(d.Type==1?
                "M2,1 H26 Q28,1 28,3 V17 Q28,19 26,19 H2 Q0,19 0,17 V3 Q0,1 2,1 Z M2,3 H26 V17 H2 Z M4,5h3v2h-3z M9,5h3v2h-3z M14,5h3v2h-3z M19,5h5v2h-5z M4,9h5v2h-5z M11,9h3v2h-3z M16,9h3v2h-3z M21,9h3v2h-3z M8,13h12v2h-12z":
                "M0,9 A9,9 0 0 1 18,9 V17 A9,9 0 0 1 0,17 Z M2,9 A7,7 0 0 1 16,9 V17 A7,7 0 0 1 2,17 Z M8,5 H10 V11 H8 Z");
            F<TextBlock>("Title").Text=d.Name;
            name=F<TextBlock>("DeviceName");state=F<TextBlock>("State");sub=F<TextBlock>("Sub");
            start=F<Button>("Start");source=F<Button>("Source");
            int secs;
            if(!preview && int.TryParse(Read(Key,d.Name+"Seconds","18000"),out secs) && secs>=1 && secs<=359999)d.Seconds=secs;
            if(!preview)d.Address=Read(Key,d.Name+"Source","").ToUpperInvariant();
            if(d.Address.Length!=12)d.Address="";
            int[] parts={d.Seconds/3600,d.Seconds%3600/60,d.Seconds%60};
            for(int i=0;i<3;i++){
                var input=new TextBox{Text=parts[i].ToString("00"),Width=32,MaxLength=2,FontSize=17,FontWeight=FontWeights.SemiBold,
                    VerticalContentAlignment=VerticalAlignment.Center,TextAlignment=TextAlignment.Center,Padding=new Thickness(0),Background=Brushes.Transparent,BorderThickness=new Thickness(0)};
                input.SetResourceReference(TextBox.ForegroundProperty,"Ink");
                input.SetResourceReference(TextBox.CaretBrushProperty,"Ink");
                AutomationProperties.SetName(input,d.Name+" "+new[]{"hours","minutes","seconds"}[i]);
                var frame=new Border{Margin=new Thickness(7,0,0,0),Padding=new Thickness(6,5,10,5),CornerRadius=new CornerRadius(10),Height=39};
                frame.SetResourceReference(Border.BackgroundProperty,"Inset");
                frame.BorderThickness=new Thickness(1);
                frame.SetResourceReference(Border.BorderBrushProperty,"Bevel");
                frame.Cursor=Cursors.IBeam;
                var inner=new StackPanel{Orientation=Orientation.Horizontal};
                var unit=new TextBlock{Text=new[]{"h","m","s"}[i],VerticalAlignment=VerticalAlignment.Center,FontSize=13};
                unit.SetResourceReference(TextBlock.ForegroundProperty,"Dim");
                inner.Children.Add(input);inner.Children.Add(unit);frame.Child=inner;
                F<StackPanel>("Fields").Children.Add(frame);fields[i]=input;
                input.GotKeyboardFocus+=(s,e)=>input.SelectAll();
                input.PreviewMouseLeftButtonDown+=(s,e)=>{if(!input.IsKeyboardFocusWithin){input.Focus();e.Handled=true;}};
                input.PreviewTextInput+=(s,e)=>e.Handled=e.Text.Any(x=>x<'0'||x>'9');
                input.LostFocus+=(s,e)=>{int num;if(int.TryParse(input.Text,out num))input.Text=num.ToString("00");};
                input.TextChanged+=(s,e)=>Draw();
                input.KeyDown+=(s,e)=>{if(e.Key==System.Windows.Input.Key.Enter && start.IsEnabled)Switch();};
                frame.MouseLeftButtonDown+=(s,e)=>{if(!d.Enabled)input.Focus();};
            }
            source.Click+=(s,e)=>Pick();
            start.Click+=(s,e)=>Switch();
            source.ToolTip="Select an input source. Choosing a Bluetooth LE device enables battery checks.";
        }
        string Generic { get{return d.Type==1?"Any keyboard":"Any mouse or trackpad";} }
        void Pick(){
            var menu=new ContextMenu();
            Action<string,string> add=(title,id)=>{
                var item=new MenuItem{Header=new TextBlock{Text=title},IsChecked=d.Address==id};
                item.Click+=(s,e)=>{d.Address=id;app.Save(d.Name+"Source",id);d.Reply="";if(d.Enabled)d.Start(Engine.Now);Draw();};
                menu.Items.Add(item);
            };
            add(Generic,"");
            menu.Items.Add(new Separator());
            var feed=app.Engine.Inputs;
            if(feed!=null)foreach(var id in feed.Sources[d.Type].OrderBy(x=>x)){
                string label;if(app.Engine.Names.TryGetValue(id,out label))add(label+"   ·   BLE",id);
            }
            var refresh=new MenuItem{Header="Refresh Bluetooth devices"};
            refresh.Click+=(s,e)=>app.Engine.Discover();menu.Items.Add(refresh);
            menu.PlacementTarget=source;menu.Placement=System.Windows.Controls.Primitives.PlacementMode.Bottom;menu.IsOpen=true;
        }
        int Limit(){return Channel.Duration(fields[0].Text,fields[1].Text,fields[2].Text);}
        internal void Switch(){
            if(d.Enabled)d.Enabled=false;
            else{
                int seconds=Limit();if(seconds==0)return;
                d.Seconds=seconds;
                app.Save(d.Name+"Seconds",seconds.ToString());
                d.Start(Engine.Now);
            }
            app.Engine.Tick();
        }
        internal void Draw(){
            string label;
            name.Text=d.Address==""?Generic:app.Engine.Names.TryGetValue(d.Address,out label)?label+"  ·  BLE":"Saved BLE device";
            int left=d.Left(Engine.Now);
            bool valid=Limit()>0;
            state.Text=!d.Enabled?(valid?"Idle limit":"Invalid duration"):left==0?"Waiting for input":Clock(left)+" left";
            sub.Text=!valid?"Use 00–99 h and 00–59 m/s":!d.Enabled?"Hours, minutes, seconds":left==0?"Input restarts this timer":d.Address==""?"All connections":d.Reply==""?"Checking battery…":d.Reply;
            start.Content=d.Enabled?"Stop":"Start";start.IsEnabled=d.Enabled||valid;
            AutomationProperties.SetName(start,start.Content+" "+d.Name);
            start.Background=(Brush)app.Root.FindResource(d.Enabled?"Soft":"Action");
            start.Foreground=(Brush)app.Root.FindResource(d.Enabled?"Ink":"ActionText");
            foreach(var input in fields)input.IsReadOnly=d.Enabled;
            F<StackPanel>("Fields").ToolTip=d.Enabled?"Stop the timer to edit its duration.":null;
        }
        static string Clock(int value){return string.Format("{0:00}:{1:00}:{2:00}",value/3600,value%3600/60,value%60);}
    }
}
