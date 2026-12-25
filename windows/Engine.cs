using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Threading;
using Microsoft.Win32;

internal sealed class Channel {
    internal readonly string Name;
    internal readonly int Type;
    internal int Seconds=18000;
    internal string Address="", Reply="";
    internal long Last, Next;
    internal bool Enabled, Busy;
    internal Radio.Link Link;
    long retryAt;
    internal void CloseLink(){
        if(Link!=null){Link.Dispose();Link=null;}
        retryAt=0;
    }
    internal async void Maintain(string name,long now){
        if(Link!=null && Link.Address!=Address)CloseLink();
        if(Link!=null){
            Link.Inspect();
            if(!Link.Failed || now<retryAt)return;
            CloseLink();
        }
        retryAt=now+60000;
        Link=new Radio.Link(Address);
        await Link.Open(name);
    }
    internal Channel(int type) { Type=type; Name=type==1?"Keyboard":"Mouse"; }

    static bool Digits(string text) {
        if(string.IsNullOrEmpty(text) || text.Length>2)return false;
        foreach(char c in text)if(c<'0' || c>'9')return false;
        return true;
    }
    internal static int Duration(string hours,string minutes,string seconds) {
        int h,m,s;
        if(!Digits(hours) || !Digits(minutes) || !Digits(seconds))return 0;
        if(!int.TryParse(hours,out h) || !int.TryParse(minutes,out m) || !int.TryParse(seconds,out s) ||
            h<0 || h>99 || m<0 || m>=60 || s<0 || s>=60)return 0;
        return h*3600+m*60+s;
    }
    internal void Start(long now) { Enabled=true; Last=now; Next=0; Reply=""; }
    internal void Input(int type,string address,long now) {
        if(!Enabled || type!=Type || (Address.Length!=0 && !string.Equals(Address,address,StringComparison.OrdinalIgnoreCase)))return;
        if(Left(now)==0)Next=0;
        Last=now;
    }
    internal int Left(long now) {
        return Enabled?Math.Max(0,Seconds-(int)((now-Last)/1000)):0;
    }
    internal async void Poll(string name,long now) {
        if(Busy || now<Next || Left(now)==0)return;
        Next=now+30000; Busy=true;
        var address=Address;
        string result;
        try { result=await Task.Run(()=>Radio.Ping(name,address)); }
        catch { result="Unavailable"; }
        if(Address==address)Reply=result.EndsWith("%")?("Battery "+result.Split(' ')[1]):"No battery reply";
        Busy=false;
    }
}
internal sealed class Engine : IDisposable {
    [DllImport("kernel32.dll")] static extern long GetTickCount64();
    [DllImport("kernel32.dll")] static extern uint SetThreadExecutionState(uint flags);
    [StructLayout(LayoutKind.Sequential)] struct Point {public int X,Y;}
    [DllImport("user32.dll")] static extern bool GetCursorPos(out Point pos);
    [DllImport("user32.dll")] static extern bool SetCursorPos(int x,int y);
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);
    internal static long Now {get{return GetTickCount64();}}
    internal readonly Channel[] Devices={new Channel(1),new Channel(0)};
    internal readonly Dictionary<string,string> Names=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
    internal DeviceWindow Inputs;
    internal bool KeepBluetooth,Nudge,Holding,Failed,MissingInput;
    internal Action Update;
    readonly DispatcherTimer timer=new DispatcherTimer();
    bool finding,closed;
    long nextNudge,nextDiscovery,lastPointer;
    internal void Run(){
        try{
            Inputs=new DeviceWindow(Names);
            Inputs.Activity=(type,id)=>{if(type==0)lastPointer=Now;foreach(var d in Devices)d.Input(type,id,Now);};
        }catch{MissingInput=true;}
        timer.Interval=TimeSpan.FromMilliseconds(250);
        timer.Tick+=(s,e)=>Tick();
        timer.Start();
        Tick();
    }
    internal async void Discover(){
        if(finding)return;
        finding=true;nextDiscovery=Now+60000;
        try{
            var found=await Task.Run(()=>Radio.Lookup());
            if(closed)return;
            Names.Clear();foreach(var pair in found)Names[pair.Key]=pair.Value;
            if(Inputs!=null)Inputs.Refresh();
        }catch{}finally{finding=false;}
    }
    internal void SetNudge(bool enabled){ Nudge=enabled;nextNudge=Now+30000; }
    // Move by one pixel and back. Never move a drag in progress.
    static void MovePointer(){
        Point p,q;
        if(GetAsyncKeyState(1)<0 || GetAsyncKeyState(2)<0 || GetAsyncKeyState(4)<0 || !GetCursorPos(out p))return;
        if(SetCursorPos(p.X+1,p.Y) && GetCursorPos(out q) && q.X==p.X+1 && q.Y==p.Y)SetCursorPos(p.X,p.Y);
    }
    internal void Tick(){
        if(closed)return;
        long now=Now;
        if(now>=nextDiscovery)Discover();
        bool active=false;
        foreach(var d in Devices){
            bool running=d.Left(now)>0;
            string selected;
            if(KeepBluetooth && running && Inputs!=null && Inputs.IsBle(d.Address)
                && Names.TryGetValue(d.Address,out selected)
                && (Inputs.Sources[d.Type].Contains(d.Address) || (d.Link!=null && d.Link.Address==d.Address)))
                d.Maintain(selected,now);
            else d.CloseLink();
            if(!running)continue;
            active=true;
            if(d.Address.Length!=0){
                string name;
                if(Inputs!=null && Inputs.Sources[d.Type].Contains(d.Address)){
                    if(Inputs.IsBle(d.Address) && Names.TryGetValue(d.Address,out name))d.Poll(name,now);
                    else d.Reply="Input connected";
                }
                else d.Reply="Device unavailable";
            }
        }
        if(active!=Holding){
            bool ok=SetThreadExecutionState(active?0x80000001u:0x80000000u)!=0;
            Failed=!ok;
            if(ok)Holding=active;
        }else Failed=false;
        var mouse=Devices[1];
        if(Nudge && now>=nextNudge){
            nextNudge=now+30000;
            if(mouse.Left(now)>0 && now-mouse.Last>=5000 && now-lastPointer>=5000)MovePointer();
        }
        if(Update!=null)Update();
    }
    public void Dispose(){
        closed=true;timer.Stop();
        foreach(var d in Devices)d.CloseLink();
        if(Inputs!=null)Inputs.Dispose();
        if(Holding)SetThreadExecutionState(0x80000000u);
    }
}
