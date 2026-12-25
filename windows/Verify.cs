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
    [STAThread] static void Main(){
        var app=new Application();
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
            var first=(Border)ui.Find<StackPanel>("Cards").Children[0];
            var go=(Button)first.FindName("Start");
            var boxes=(StackPanel)first.FindName("Fields");
            Func<int,TextBox> field=i=>(TextBox)((StackPanel)((Border)boxes.Children[i]).Child).Children[0];
            field(0).Text="00";field(1).Text="60";
            Check(!go.IsEnabled,"invalid duration disables Start");
            field(1).Text="01";field(2).Text="07";
            go.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Check(engine.Devices[0].Seconds==67 && engine.Devices[0].Enabled && !engine.Devices[1].Enabled && field(0).IsReadOnly,"keyboard controls start an independent 67-second timer");
            go.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Check(!engine.Devices[0].Enabled && !field(0).IsReadOnly && !engine.Holding,"stop allows edits and releases sleep request");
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
