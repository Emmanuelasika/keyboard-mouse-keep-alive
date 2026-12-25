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
[assembly:AssemblyVersion("1.2.1.0")]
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
    internal bool Save(string name,string value) {
        if(preview)return true;
        try{Registry.SetValue(Key,name,value);return true;}catch{Find<TextBlock>("Power").Text="Settings unavailable";return false;}
    }
    static LinearGradientBrush Satin(double angle,params string[] colors) {
        var grad=new LinearGradientBrush(Colors.White,Colors.Black,angle);
        grad.GradientStops.Clear();
        for(int i=0;i<colors.Length;i++)grad.GradientStops.Add(new GradientStop(Paint(colors[i]).Color,i/(colors.Length-1.0)));
        grad.Freeze();
        return grad;
    }
    [System.Runtime.InteropServices.DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr hwnd,int attribute,ref int value,int size);
    IntPtr frame;
    internal void AttachFrame(Window window){
        window.SourceInitialized+=(s,e)=>{
            frame=new System.Windows.Interop.WindowInteropHelper(window).Handle;
            SyncFrame();
        };
        window.Closed+=(s,e)=>frame=IntPtr.Zero;
    }
    void SyncFrame(){
        if(frame==IntPtr.Zero || SystemParameters.HighContrast)return;
        // Keep native caption buttons and dragging. Windows 11 accepts per-window COLORREF values.
        int mode=dark?1:0;
        int border=dark?0x55514E:0xBFBAB6;
        int caption=dark?0x22201F:0xE9E6E4;
        int text=dark?0xFBFAFA:0x1C1919;
        DwmSetWindowAttribute(frame,20,ref mode,4);
        DwmSetWindowAttribute(frame,34,ref border,4);
        DwmSetWindowAttribute(frame,35,ref caption,4);
        DwmSetWindowAttribute(frame,36,ref text,4);
    }
    internal void Theme(bool night){

        dark=night;
        SyncFrame();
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
        r["Paper"]=Paint(dark?"#222328":"#FCFCFD");
        r["MenuGlass"]=dark?Satin(78,"#FC414248","#FC222328","#FC303136"):Satin(78,"#FCFFFFFF","#FCF1F2F5","#FCFAFAFC");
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
        var keep=Find<CheckBox>("KeepBluetooth");
        keep.IsChecked=Engine.KeepBluetooth=!sample && Read(Key,"KeepBluetooth","0")=="1";
        keep.Click+=(s,e)=>{
            Engine.KeepBluetooth=keep.IsChecked==true;
            Save("KeepBluetooth",Engine.KeepBluetooth?"1":"0");
            Engine.Tick();
        };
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
            "Click a time field to type, or use the up and down arrows. Apply or Enter saves the duration and restarts a running timer. Escape cancels edits. Start also saves your changes. Enabled timers restart when WakePair opens. While a timer has time left, WakePair asks Windows to keep the computer awake. The screen may still turn off.\n\n"+
            "Each type of input restarts its own timer, even after expiry. Use the device list to limit resets to a specific input. WakePair requests battery levels from selected Bluetooth LE devices every 30 seconds.\n\n"+
            "Optional pointer movement is local to Windows. It can affect idle status. Neither method guarantees that an accessory will stay awake. Test the first key or mouse movement after a long break.\n\n"+
            "Closing the window keeps the app in the system tray. Right-click the tray icon to quit.","How WakePair works");
        if(!sample)foreach(var d in engine.Devices)
            if(Read(Key,d.Name+"Enabled","0")=="1")d.Start(Engine.Now);
        Engine.Update=Update;Update();
    }
    internal void StopAll(){
        foreach(var d in Engine.Devices){
            d.Enabled=false;
            Save(d.Name+"Enabled","0");
        }
        Engine.Tick();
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
        readonly Button start,source,apply;
        long savedUntil;
        bool saved;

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
            if(!preview){
                string id=Read(Key,d.Name+"Source","").ToUpperInvariant();
                if(DeviceWindow.IsSourceId(id))d.Address=id;
            }
            apply=F<Button>("Apply");
            AutomationProperties.SetName(apply,"Apply "+d.Name+" duration");
            apply.ToolTip="Save the duration and restart this timer if running (Enter)";
            fields[0]=F<TextBox>("Hours");fields[1]=F<TextBox>("Minutes");fields[2]=F<TextBox>("Seconds");
            Restore();
            for(int i=0;i<fields.Length;i++){
                var input=fields[i];
                int max=i==0?99:59;
                AutomationProperties.SetName(input,d.Name+" "+new[]{"hours","minutes","seconds"}[i]);
                input.ToolTip="Type 0–"+max+" or use ↑ and ↓. Enter to apply, Esc to cancel.";
                input.GotKeyboardFocus+=(s,e)=>input.SelectAll();
                input.PreviewMouseLeftButtonDown+=(s,e)=>{input.Focus();input.SelectAll();e.Handled=true;};
                input.PreviewTextInput+=(s,e)=>e.Handled=!Digits(e.Text);
                DataObject.AddPastingHandler(input,(s,e)=>{
                    var text=e.DataObject.GetData(DataFormats.UnicodeText) as string;
                    if(!Digits(text) || input.Text.Length-input.SelectionLength+text.Length>2)e.CancelCommand();
                });
                input.TextChanged+=(s,e)=>{savedUntil=0;Draw();};
                input.PreviewKeyDown+=(s,e)=>{
                    switch(e.Key){
                        case System.Windows.Input.Key.Enter: Apply();break;
                        case System.Windows.Input.Key.Escape: Restore();break;
                        case System.Windows.Input.Key.Up:
                        case System.Windows.Input.Key.Down:
                            int n;int.TryParse(input.Text,out n);
                            input.Text=Math.Min(max,Math.Max(0,n+(e.Key==System.Windows.Input.Key.Up?1:-1))).ToString("00");
                            break;
                        default:return;
                    }
                    input.SelectAll();e.Handled=true;
                };
            }
            source.Click+=(s,e)=>Pick();
            source.ContextMenuOpening+=(s,e)=>{e.Handled=true;Pick();};
            start.Click+=(s,e)=>Switch();
            apply.Click+=(s,e)=>Apply();
        }
        static bool Digits(string text){return !string.IsNullOrEmpty(text) && text.Length<=2 && text.All(x=>x>='0'&&x<='9');}
        string Generic { get{return d.Type==1?"Any keyboard":"Any mouse or trackpad";} }
        string Label(string id){
            if(id=="")return Generic;
            var feed=app.Engine.Inputs;
            string label;
            if(feed!=null && feed.Sources[d.Type].Contains(id) && feed.Labels.TryGetValue(id,out label))return label;
            return "Saved "+d.Name.ToLowerInvariant()+" · unavailable";
        }
        ContextMenu BuildMenu(){
            var menu=new ContextMenu{Style=(Style)app.Root.FindResource("Picker"),HorizontalOffset=-12};
            foreach(var key in new[]{"MenuGlass","Edge","Ink","Dim","Inset","Action","ActionText"})
                menu.Resources[key]=app.Root.FindResource(key);
            var style=(Style)app.Root.FindResource("Choice");
            Action<string> add=id=>{
                var item=new MenuItem{Style=style,Header=Label(id),Tag=id,IsChecked=d.Address==id};
                item.Click+=(s,e)=>{
                    if(d.Address==id)return;
                    d.Address=id;app.Save(d.Name+"Source",id);d.Reply="";savedUntil=0;
                    if(d.Enabled)d.Start(Engine.Now);
                    Draw();
                };
                menu.Items.Add(item);
            };
            add("");
            var feed=app.Engine.Inputs;
            if(feed!=null)foreach(var id in feed.Sources[d.Type].OrderBy(Label).ThenBy(x=>x))add(id);
            if(d.Address!="" && (feed==null || !feed.Sources[d.Type].Contains(d.Address)))
                menu.Items.Add(new MenuItem{Style=style,Header=Label(d.Address),Tag=d.Address,IsEnabled=false,IsChecked=true});
            var refresh=new MenuItem{Style=style,Header="Refresh devices"};
            refresh.Click+=(s,e)=>app.Engine.Discover();menu.Items.Add(refresh);
            menu.PlacementTarget=source;menu.Placement=System.Windows.Controls.Primitives.PlacementMode.Bottom;
            return menu;
        }
        void Pick(){
            var menu=BuildMenu();
            source.ContextMenu=menu;
            menu.IsOpen=true;
        }
        int Limit(){
            return fields.All(x=>Digits(x.Text))?Channel.Duration(fields[0].Text,fields[1].Text,fields[2].Text):0;
        }
        void Restore(){
            fields[0].Text=(d.Seconds/3600).ToString("00");
            fields[1].Text=(d.Seconds%3600/60).ToString("00");
            fields[2].Text=(d.Seconds%60).ToString("00");
        }
        void Apply(){
            int seconds=Limit();
            if(seconds==0)return;
            d.Seconds=seconds;
            saved=app.Save(d.Name+"Seconds",seconds.ToString());
            Restore();
            savedUntil=Engine.Now+2500;
            if(d.Enabled)d.Start(Engine.Now);
            app.Engine.Tick();
        }
        internal void Switch(){
            if(d.Enabled){
                d.Enabled=false;
                savedUntil=0;
                app.Engine.Tick();
            }else{
                if(Limit()==0)return;
                d.Enabled=true;
                Apply();
            }
            app.Save(d.Name+"Enabled",d.Enabled?"1":"0");
        }
        internal void Draw(){
            name.Text=Label(d.Address);
            F<System.Windows.Shapes.Path>("BluetoothIcon").Visibility=name.Text.Contains("  ·  Bluetooth")?Visibility.Visible:Visibility.Collapsed;
            source.ToolTip=name.Text+" · Choose input";
            AutomationProperties.SetName(source,d.Name+" input, "+name.Text);
            long now=Engine.Now;
            int left=d.Left(now),limit=Limit();
            bool valid=limit>0,dirty=limit!=d.Seconds;
            state.Text=!d.Enabled?"Idle limit":left==0?"Waiting for input":Clock(left)+" left";
            var feed=app.Engine.Inputs;
            sub.Text=!valid?"Enter 00:00:01 to 99:59:59":dirty?(d.Enabled?"Apply to restart this timer":"Apply or start to save"):
                now<savedUntil?(saved?(d.Enabled?"Saved · timer restarted":"Duration saved"):"Could not save duration"):
                d.Address!="" && (feed==null || !feed.Sources[d.Type].Contains(d.Address))?"Device unavailable":
                !d.Enabled?"Click a value to edit":left==0?"Input restarts this timer":d.Address==""?"All connections":
                !feed.IsBle(d.Address)?"Selected input only":d.Reply==""?"Checking battery…":d.Reply;
            var link=d.Link;
            if(link!=null && d.Address==link.Address && d.Enabled && left>0 && valid && !dirty && now>=savedUntil){
                if(link.Failed)sub.Text="Link request unavailable";
                else if(!link.Ready)sub.Text="Checking Bluetooth…";
                else if(!link.Connected)sub.Text="Bluetooth disconnected";
                else sub.Text="Linked"+(link.Drops>0?" · "+link.Drops+" drop"+(link.Drops==1?"":"s"):"")+(d.Reply.EndsWith("%")?" · "+d.Reply.Substring(8):"");
            }
            sub.ToolTip=link!=null && link.Address==d.Address && link.Ready?
                "Windows Bluetooth link only. The device may still sleep.\nObserved disconnects this session: "+link.Drops+
                (link.Drops>0?" · last "+((now-link.LastDrop)/1000)+"s ago":""):null;
            apply.IsEnabled=valid && (dirty || !saved && savedUntil>0);
            start.Content=d.Enabled?"Stop":"Start";start.IsEnabled=d.Enabled||valid;
            AutomationProperties.SetName(start,start.Content+" "+d.Name);
            start.Background=(Brush)app.Root.FindResource(d.Enabled?"Soft":"Action");
            start.Foreground=(Brush)app.Root.FindResource(d.Enabled?"Ink":"ActionText");
        }
        static string Clock(int value){return string.Format("{0:00}:{1:00}:{2:00}",value/3600,value%3600/60,value%60);}
    }
}
