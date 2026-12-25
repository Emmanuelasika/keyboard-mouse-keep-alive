using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Reflection;
using Forms=System.Windows.Forms;
using System.Threading;
using System.Windows.Threading;

internal static class Program {
    [STAThread] static int Main(string[] args){
        bool first;
        using(var signal=new EventWaitHandle(false,EventResetMode.AutoReset,@"Local\WakePair-2E234713",out first)){
            if(!first){signal.Set();return 0;}
            var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
            try{
                using(var engine=new Engine())
                using(var menu=new Forms.ContextMenuStrip())
                using(var icon=System.Drawing.Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location))
                using(var tray=new Forms.NotifyIcon{Icon=icon,Text="WakePair",ContextMenuStrip=menu}){
                    var view=new Dashboard(engine,false);
                    var window=new Window{Title="WakePair",Content=new System.Windows.Controls.ScrollViewer{
                        Content=view.Root,VerticalScrollBarVisibility=System.Windows.Controls.ScrollBarVisibility.Auto,
                        HorizontalScrollBarVisibility=System.Windows.Controls.ScrollBarVisibility.Disabled},
                        MaxHeight=SystemParameters.WorkArea.Height,SizeToContent=SizeToContent.WidthAndHeight,
                        ResizeMode=ResizeMode.CanMinimize,WindowStartupLocation=WindowStartupLocation.CenterScreen};
                    bool quitting=false;
                    Action show=()=>{window.Show();window.WindowState=WindowState.Normal;window.Activate();};
                    Action hide=()=>window.Hide();
                    view.Find<System.Windows.Controls.Button>("Hide").Click+=(s,e)=>hide();
                    window.Closing+=(s,e)=>{if(!quitting){e.Cancel=true;hide();}};
                    window.StateChanged+=(s,e)=>{if(window.WindowState==WindowState.Minimized)hide();};
                    app.SessionEnding+=(s,e)=>quitting=true;
                    menu.Items.Add("Open WakePair",null,(s,e)=>show());
                    menu.Items.Add("Stop both timers",null,(s,e)=>{foreach(var d in engine.Devices)d.Enabled=false;engine.Tick();});
                    menu.Items.Add(new Forms.ToolStripSeparator());
                    menu.Items.Add("Quit WakePair",null,(s,e)=>{quitting=true;tray.Visible=false;app.Shutdown();});
                    tray.MouseClick+=(s,e)=>{if(e.Button==Forms.MouseButtons.Left)show();};
                    tray.Visible=true;
                    var listener=ThreadPool.RegisterWaitForSingleObject(signal,(state,timeout)=>app.Dispatcher.BeginInvoke(show),null,Timeout.Infinite,false);
                    if(Array.IndexOf(args,"--tray")<0)show();
                    app.Dispatcher.BeginInvoke(new Action(engine.Run));
                    try{return app.Run();}finally{listener.Unregister(null);}
                }
            }catch(Exception e){MessageBox.Show("Could not start WakePair. "+e.GetBaseException().Message,"WakePair");return 1;}
        }
    }
}
