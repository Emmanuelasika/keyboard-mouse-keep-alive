using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Controls;

internal static class Verify {
    static void Check(bool success,string title){
        if(!success)throw new InvalidOperationException(title);
        Console.WriteLine("Passed: "+title);
    }
    static void Capture(Dashboard ui,string file) {
        var root=ui.Root;
        root.Measure(new Size(522,double.PositiveInfinity));
        root.Arrange(new Rect(root.DesiredSize));
        root.UpdateLayout();
        var bitmap=new RenderTargetBitmap(1044,(int)Math.Ceiling(root.ActualHeight*2),192,192,PixelFormats.Pbgra32);
        bitmap.Render(root);
        var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using(var stream=File.Create(file))encoder.Save(stream);
    }
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    static extern bool PrintWindow(IntPtr hwnd,IntPtr dc,int flags);
    static int Caption(IntPtr hwnd){
        // Read a blank patch of the real native caption, clear of the icon and controls.
        using(var image=new System.Drawing.Bitmap(310,24)){
            using(var g=System.Drawing.Graphics.FromImage(image)){
                var dc=g.GetHdc();
                try{if(!PrintWindow(hwnd,dc,2))throw new Exception("Could not render native frame");}
                finally{g.ReleaseHdc(dc);}
            }
            return image.GetPixel(300,12).ToArgb()&0xFFFFFF;
        }
    }
    [STAThread] static void Main(){
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        using(var engine=new Engine()){
            Channel k=engine.Devices[0],m=engine.Devices[1];
            Check(Channel.Duration("05","00","00")==18000 && Channel.Duration("99","59","59")==359999 && Channel.Duration("0","00","01")==1,"exact time range");
            Check(Channel.Duration("00","00","00")==0 && Channel.Duration("00","60","00")==0 && Channel.Duration("9","0","60")==0,"reject zero and out of range");
            k.Start(0);m.Start(0);
            Check(k.Left(17999999)==1 && k.Left(18000000)==0,"five-hour cutoff");
            m.Input(0,null,18000001);Check(k.Left(18000002)==0&&m.Left(18000002)==18000,"mouse input resets only the mouse");
            k.Address="DeviceA";k.Input(1,"DeviceB",18000003);
            Check(k.Left(18000004)==0,"source filter");
            k.Input(1,"devicea",18000005);
            Check(k.Left(18000006)==18000,"input after timeout");
            k.Enabled=false;k.Input(1,"DeviceA",18000007);Check(k.Left(18000008)==0,"manual stop");
        }
        using(var engine=new Engine()){
            var ui=new Dashboard(engine,true);
            Capture(ui,"light.png");
            Check(!engine.KeepBluetooth,"connection trial is opt-in");
            var channel=engine.Devices[0];
            channel.Link=new Radio.Link("000000000001");
            channel.CloseLink();channel.CloseLink();
            Check(channel.Link==null,"idempotent link release");
            if(!SystemParameters.HighContrast){
                var frame=new Window{ShowInTaskbar=false,ShowActivated=false,Title="WakePair",Width=600,Height=120,
                    Left=-20000,Top=-20000,ResizeMode=ResizeMode.CanMinimize};
                ui.AttachFrame(frame);
                frame.Show();
                var handle=new System.Windows.Interop.WindowInteropHelper(frame).Handle;
                int light=Caption(handle);
                ui.Theme(true);
                int dark=Caption(handle);
                ui.Theme(false);
                frame.Close();
                Check(light==0xE4E6E9 && dark==0x1F2022,"native caption follows both themes");
            }
            var first=(Border)ui.Find<StackPanel>("Cards").Children[0];
            var go=(Button)first.FindName("Start");
            var apply=(Button)first.FindName("Apply");
            var boxes=(StackPanel)first.FindName("Fields");
            Func<int,TextBox> field=i=>(TextBox)boxes.Children[i];
            field(0).Text="00";field(1).Text="60";
            Check(!go.IsEnabled,"invalid duration disables Start");
            field(1).Text="01";field(2).Text="07";
            go.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Check(engine.Devices[0].Seconds==67 && engine.Devices[0].Enabled && !engine.Devices[1].Enabled && !field(0).IsReadOnly,"keyboard controls start an independent 67-second timer");
            field(0).Text="3";engine.Devices[0].Last-=20000;apply.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Check(engine.Devices[0].Seconds==10867 && engine.Devices[0].Left(Engine.Now)>10865 && engine.Devices[0].Enabled && !engine.Devices[1].Enabled && field(0).Text=="03","Apply live");
            go.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Check(!engine.Devices[0].Enabled && !field(0).IsReadOnly && !engine.Holding,"stop allows edits and releases sleep request");
            using(var src=new System.Windows.Interop.HwndSource(new System.Windows.Interop.HwndSourceParameters("isolated-input"){Width=1,Height=1,WindowStyle=0})){
              Action<System.Windows.Input.Key> key=k=>field(0).RaiseEvent(new System.Windows.Input.KeyEventArgs(System.Windows.Input.Keyboard.PrimaryDevice,src,Environment.TickCount,k){RoutedEvent=System.Windows.Input.Keyboard.PreviewKeyDownEvent});
              key(System.Windows.Input.Key.Up);
              Check(field(0).Text=="04" && field(0).SelectionLength==2,"Up increments and selects");
              key(System.Windows.Input.Key.Down);
              Check(field(0).Text=="03","Down decrements");
              field(0).Text="99";key(System.Windows.Input.Key.Up);
              Check(field(0).Text=="99","Clamp hours");
              key(System.Windows.Input.Key.Escape);
              Check(field(0).Text=="03","Escape restores");
              field(0).Text="4";key(System.Windows.Input.Key.Enter);
              Check(field(0).Text=="04" && !engine.Devices[0].Enabled && engine.Devices[0].Seconds==14467,"Enter saves when stopped");
            }
            engine.Devices[0].Seconds=18000;
            ui=new Dashboard(engine,true);
            engine.Devices[0].Start(Engine.Now-1923000);
            engine.Devices[1].Seconds=18000;
            engine.Holding=true;
            ui.Theme(true);ui.Update();
            Capture(ui,"dark.png");
            engine.Holding=false;
            Check(ui.Root.ActualHeight>450 && ui.Root.ActualHeight<720,"window fits standard displays");
        }
        app.Shutdown();
    }
}
