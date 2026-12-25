using System;
using System.Collections.Generic;
using System.Management;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using Windows.Devices.Bluetooth;
using Windows.Devices.Bluetooth.GenericAttributeProfile;
using Windows.Storage.Streams;
using System.Windows.Forms;

internal static class Radio {
    static Task<T> WaitFor<T>(object operation) {
        foreach(var m in typeof(System.WindowsRuntimeSystemExtensions).GetMethods())
          if(m.Name=="AsTask" && m.IsGenericMethod && m.GetGenericArguments().Length==1 && m.GetParameters().Length==1)
            return (Task<T>)m.MakeGenericMethod(typeof(T)).Invoke(null,new object[]{operation});
        throw new InvalidOperationException();
    }
    internal static Dictionary<string,string> Lookup(){
        var ids = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
        using (var search = new ManagementObjectSearcher("SELECT Name,DeviceID FROM Win32_PnPEntity WHERE PNPClass='Bluetooth'"))
        using (var rows=search.Get()) foreach(ManagementObject row in rows) {
            var m=Regex.Match((string)row["DeviceID"],@"^BTHLE\\Dev_([0-9a-f]{12})",RegexOptions.IgnoreCase);
            if(m.Success)ids[m.Groups[1].Value.ToUpperInvariant()]=(string)row["Name"] ?? "Bluetooth device";
        }
        return ids;
    }
    // A maintained connection lets Windows reconnect when the radio is available.
    // It cannot make a sleeping peripheral transmit input.
    internal sealed class Link : IDisposable {
        BluetoothLEDevice device;
        GattSession session;
        bool closed,wasConnected;
        internal readonly string Address;
        internal bool Ready,Connected,Failed;
        internal int Drops;
        internal long LastDrop;
        internal Link(string address){Address=address;}
        internal async Task Open(string name){
            BluetoothLEDevice d=null;
            GattSession s=null;
            try{
                d=await WaitFor<BluetoothLEDevice>(BluetoothLEDevice.FromBluetoothAddressAsync(Convert.ToUInt64(Address,16)));
                if(closed)return;
                if(d==null || !d.DeviceInformation.Pairing.IsPaired || !string.Equals(name,d.Name,StringComparison.OrdinalIgnoreCase)){Failed=true;return;}
                s=await WaitFor<GattSession>(GattSession.FromDeviceIdAsync(d.BluetoothDeviceId));
                if(closed)return;
                if(s==null || !s.CanMaintainConnection){Failed=true;return;}
                s.MaintainConnection=true;
                if(!s.MaintainConnection){Failed=true;return;}
                session=s; device=d; s=null; d=null;
                Ready=true;
                Inspect();
            }catch{Failed=true;}
            finally{
                if(s!=null)try{s.Dispose();}catch{}
                if(d!=null)try{d.Dispose();}catch{}
            }
        }
        internal void Inspect(){
            if(!Ready || closed)return;
            try{
                bool current=device.ConnectionStatus==BluetoothConnectionStatus.Connected;
                if(wasConnected && !current){Drops++;LastDrop=Engine.Now;}
                Connected=wasConnected=current;
            }catch{Failed=true;Connected=false;}
        }
        public void Dispose(){
            if(closed)return;
            closed=true; Ready=false; Connected=false;
            if(session!=null){
                try{session.MaintainConnection=false;}catch{}
                try{session.Dispose();}catch{}
            }
            if(device!=null)try{device.Dispose();}catch{}
        }
    }
    internal static async Task<string> Ping(string name, string address) {
        using (var d=await WaitFor<BluetoothLEDevice>(BluetoothLEDevice.FromBluetoothAddressAsync(Convert.ToUInt64(address,16)))) {
            if(d==null || !d.DeviceInformation.Pairing.IsPaired || !string.Equals(name,d.Name,StringComparison.OrdinalIgnoreCase))return "Unavailable";
            bool connected = d.ConnectionStatus==BluetoothConnectionStatus.Connected;
            var services=await WaitFor<GattDeviceServicesResult>(d.GetGattServicesForUuidAsync(GattServiceUuids.Battery));
            if(services.Status!=GattCommunicationStatus.Success)return services.Status.ToString();
            try{
                foreach(var s in services.Services) {
                    var chars=await WaitFor<GattCharacteristicsResult>(s.GetCharacteristicsForUuidAsync(GattCharacteristicUuids.BatteryLevel));
                    if(chars.Status!=GattCommunicationStatus.Success)return chars.Status.ToString();
                    foreach(var c in chars.Characteristics) {
                        var r=await WaitFor<GattReadResult>(c.ReadValueAsync(BluetoothCacheMode.Uncached));
                        if(r.Status!=GattCommunicationStatus.Success)return r.Status.ToString();
                        using(var reader=DataReader.FromBuffer(r.Value)){
                            var value=reader.ReadByte();
                            return (connected?"OK ":"Reconnected ")+value+"%";
                        }
                    }
                }
                return "Battery unavailable";
            }finally{foreach(var s in services.Services)s.Dispose();}
        }
    }
}
internal class DeviceWindow : NativeWindow, IDisposable {
    [StructLayout(LayoutKind.Sequential)] struct Entry {public IntPtr device; public uint type;}
    [StructLayout(LayoutKind.Sequential)] struct Registration {public ushort page,usage; public uint flags; public IntPtr target;}
    [StructLayout(LayoutKind.Sequential)] struct Header {public uint type,size; public IntPtr device,param;}
    [StructLayout(LayoutKind.Sequential)] struct Key {
        public Guid group; public uint index;
        public Key(string guid,uint id){group=new Guid(guid); index=id;}
    }
    [DllImport("user32.dll")] static extern uint GetRawInputDeviceList([Out] Entry[] list,ref uint count,uint size);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern uint GetRawInputDeviceInfo(IntPtr device,uint cmd,StringBuilder path,ref uint size);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern uint GetRawInputDeviceInfo(IntPtr device,uint cmd,[In,Out] uint[] info,ref uint size);
    [DllImport("user32.dll")] static extern bool RegisterRawInputDevices(Registration[] list,uint count,uint size);
    [DllImport("user32.dll")] static extern uint GetRawInputData(IntPtr raw,uint cmd,out Header header,ref uint size,uint headerSize);
    [DllImport("cfgmgr32.dll",CharSet=CharSet.Unicode)] static extern uint CM_Locate_DevNode(out uint node,string id,uint flags);
    [DllImport("cfgmgr32.dll")] static extern uint CM_Get_Parent(out uint parent,uint node,uint flags);
    [DllImport("cfgmgr32.dll",CharSet=CharSet.Unicode)] static extern uint CM_Get_Device_ID(uint node,StringBuilder id,uint length,uint flags);
    [DllImport("cfgmgr32.dll",CharSet=CharSet.Unicode)] static extern uint CM_Get_DevNode_Property(uint node,ref Key key,out uint type,byte[] buffer,ref uint length,uint flags);

    static readonly Key friendly=new Key("A45C254E-DF1C-4EFD-8020-67D146A850E0",14);
    static readonly Key product=new Key("540B947E-8B40-45BC-A8A2-6A0B894CBDA2",4);
    static readonly Key category=new Key("78C34FC8-104A-4ACA-9EA4-524D52996E57",90);
    readonly Dictionary<IntPtr,string> known=new Dictionary<IntPtr,string>();
    readonly Dictionary<string,string> ids;
    internal Action<int,string> Activity;
    internal readonly HashSet<string>[] Sources={new HashSet<string>(),new HashSet<string>()};
    internal readonly Dictionary<string,string> Labels=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
    internal static bool IsSourceId(string id){return id!=null && Regex.IsMatch(id,@"\A(?:[0-9A-F]{12}|HID-[0-9A-F]{32})\z",RegexOptions.IgnoreCase);}
    internal bool IsBle(string id){return id!=null && id.Length==12 && IsSourceId(id);}

    internal DeviceWindow(Dictionary<string,string> map) {
        ids=map;
        CreateHandle(new CreateParams(){Parent=new IntPtr(-3)});
        var regs=new[]{new Registration{page=1,usage=6,flags=0x2100,target=Handle},new Registration{page=1,usage=2,flags=0x2100,target=Handle}};
        if(!RegisterRawInputDevices(regs,2,(uint)Marshal.SizeOf(typeof(Registration))))throw new Exception("Input tracking unavailable");
        // Precision touchpads may supply only a device-less synthesized mouse event.
        var pad=new Registration{page=13,usage=5,flags=0x2100,target=Handle};
        RegisterRawInputDevices(new[]{pad},1,(uint)Marshal.SizeOf(typeof(Registration)));
        Refresh();
    }

    static string Property(uint node,Key key){
        uint length=2048,type;
        var bytes=new byte[length];
        if(CM_Get_DevNode_Property(node,ref key,out type,bytes,ref length,0)!=0 || (type!=18 && type!=0x2012))return "";
        return Encoding.Unicode.GetString(bytes,0,(int)length).TrimEnd('\0').Replace('\0',' ').Trim();
    }
    static string Opaque(string instance,int type){
        // Keep device paths, including any USB serial, out of settings and labels.
        using(var hash=System.Security.Cryptography.SHA256.Create()){
            var bytes=hash.ComputeHash(Encoding.UTF8.GetBytes(type+"|"+instance.ToUpperInvariant()));
            return "HID-"+BitConverter.ToString(bytes,0,16).Replace("-","");
        }
    }
    static bool Touchpad(IntPtr device){
        // RIDI_DEVICEINFO: usage page Digitizers, usage Touch Pad. No reports.
        var info=new uint[8]; uint length=info[0]=32;
        return GetRawInputDeviceInfo(device,0x2000000B,info,ref length)!=uint.MaxValue && info[5]==0x0005000D;
    }
    internal static bool Supports(int type,string categories,string name){
        // A single receiver can intentionally supply both kinds of input.
        if(Regex.IsMatch(name,"receiver|dongle|combo|unifying",RegexOptions.IgnoreCase))return true;
        bool keyboard=categories.Contains("Input.Keyboard"),mouse=categories.Contains("Input.Mouse") || categories.Contains("Input.Touchpad");
        if(!keyboard && !mouse){
            keyboard=Regex.IsMatch(name,"keyboard|keypad",RegexOptions.IgnoreCase);
            mouse=Regex.IsMatch(name,"mouse|touchpad|trackpad|trackball",RegexOptions.IgnoreCase);
        }
        return keyboard==mouse || keyboard==(type==1);
    }

    void Add(Entry entry){
        if(entry.type>2 || (entry.type==2 && !Touchpad(entry.device)))return;
        int type=entry.type==1?1:0;
        uint length=1024;
        var path=new StringBuilder((int)length);
        if(GetRawInputDeviceInfo(entry.device,0x20000007,path,ref length)==uint.MaxValue)return;
        // A physical interface has enumerator, model and instance components.
        // Ignore system aliases such as Microsoft Keyboard RID.
        var parts=path.ToString().Split('#');
        if(parts.Length<4 || parts[0].Length<=4)return;
        string instance=parts[0].Substring(4)+"\\"+parts[1]+"\\"+parts[2];
        string physical=instance,transport="HID",name="",categories="",address="";
        bool pad=entry.type==2;
        uint node;
        if(CM_Locate_DevNode(out node,instance,0)==0){
            for(int i=0;i<8;i++){
                var buffer=new StringBuilder(512);
                if(CM_Get_Device_ID(node,buffer,512,0)!=0)break;
                string current=buffer.ToString().ToUpperInvariant();
                string bus=current.Split('\\')[0];
                if(bus=="ACPI" || bus=="I2C" || bus=="SPI"){
                    physical=current; transport="Built-in";
                    if(type==0 && Regex.IsMatch(Property(node,friendly),"touchpad|trackpad",RegexOptions.IgnoreCase))pad=true;
                    break;
                }
                if(bus=="USB" || bus=="BTHENUM" || bus=="BTHLE"){
                    physical=current;
                    transport=bus=="USB"?"USB":"Bluetooth";
                    string title=bus=="USB"?Property(node,product):Property(node,friendly);
                    if(title!="" && !Regex.IsMatch(title,@"(?i)^(Bluetooth LE Device|USB (Input|Composite) Device|Bluetooth HID Device)$|[0-9a-f]{12}"))name=title;
                    string kind=Property(node,category);
                    if(kind!="")categories=kind;
                    if(bus=="BTHLE"){
                        address=Regex.Match(current,@"^BTHLE\\DEV_([A-F0-9]{12})").Groups[1].Value;
                        break;
                    }
                    if(bus=="USB" && !current.Contains("&MI_") || bus=="BTHENUM" && current.StartsWith(@"BTHENUM\DEV_"))break;
                }else if(bus=="HID"){
                    if(type==0 && Regex.IsMatch(Property(node,friendly),"touchpad|trackpad",RegexOptions.IgnoreCase))pad=true;
                }else if(bus!="BTHLEDEVICE")break;
                uint parent;
                if(CM_Get_Parent(out parent,node,0)!=0)break;
                node=parent;
            }
        }
        if(address=="")foreach(var pair in ids){
            if(instance.IndexOf("_"+pair.Key,StringComparison.OrdinalIgnoreCase)<0)continue;
            address=pair.Key;transport="Bluetooth";break;
        }
        string paired;
        if(address!="" && ids.TryGetValue(address,out paired))name=paired;
        if(!Supports(type,categories,name)){
            // A suppressed auxiliary interface must not reset the other timer either.
            known[entry.device]=null;
            return;
        }
        string id=address!=""?address:Opaque(physical,type);
        known[entry.device]=id;
        Sources[type].Add(id);
        if(name=="")name=type==1?"Keyboard":pad?"Touchpad":"Mouse";
        if(!Labels.ContainsKey(id) || pad)Labels[id]=name+"  ·  "+transport;
    }

    internal void Refresh(){
        uint count=0, size=(uint)Marshal.SizeOf(typeof(Entry));
        if(GetRawInputDeviceList(null,ref count,size)==uint.MaxValue || count>4096)return;
        var devices=new Entry[count+8]; count=(uint)devices.Length;
        var n=GetRawInputDeviceList(devices,ref count,size);
        if(n==uint.MaxValue)return;
        known.Clear(); Sources[0].Clear(); Sources[1].Clear(); Labels.Clear();
        for(int i=0;i<n;i++)Add(devices[i]);
        // Distinguish identical models without exposing device identifiers.
        foreach(var group in Sources){
            var sorted=new List<string>(group);
            sorted.Sort(StringComparer.Ordinal);
            var counts=new Dictionary<string,int>(StringComparer.OrdinalIgnoreCase);
            foreach(var id in sorted){
                string label=Labels[id];int previous;
                counts.TryGetValue(label,out previous);
                counts[label]=previous+1;
                if(previous>0)Labels[id]=label+" ("+(previous+1)+")";
            }
        }
    }

    protected override void WndProc(ref Message msg){
        if(msg.Msg==0xfe)Refresh();
        if(msg.Msg==0xff && Activity!=null){
            Header head; uint len=(uint)Marshal.SizeOf(typeof(Header));string name;
            // RID_HEADER only. Never fetch key codes or a mouse input payload.
            if(GetRawInputData(msg.LParam,0x10000005,out head,ref len,len)!=uint.MaxValue && head.device!=IntPtr.Zero && head.type<=2){
                if(known.TryGetValue(head.device,out name)){
                    if(name!=null)Activity(head.type==1?1:0,name);
                }
                else if(head.type<=1)Activity((int)head.type,null);
            }
        }
        base.WndProc(ref msg);
    }
    public void Dispose(){DestroyHandle();}
}
