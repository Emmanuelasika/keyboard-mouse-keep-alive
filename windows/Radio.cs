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
    [DllImport("user32.dll")] static extern uint GetRawInputDeviceList([Out] Entry[] list,ref uint count,uint size);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern uint GetRawInputDeviceInfo(IntPtr device,uint cmd,StringBuilder path,ref uint size);
    [DllImport("user32.dll")] static extern bool RegisterRawInputDevices(Registration[] list,uint count,uint size);
    [DllImport("user32.dll")] static extern uint GetRawInputData(IntPtr raw,uint cmd,out Header header,ref uint size,uint headerSize);
    readonly Dictionary<IntPtr,string> known=new Dictionary<IntPtr,string>();
    readonly Dictionary<string,string> ids;
    internal Action<int,string> Activity;
    internal readonly HashSet<string>[] Sources={new HashSet<string>(),new HashSet<string>()};
    internal DeviceWindow(Dictionary<string,string> map) {
        ids=map;
        CreateHandle(new CreateParams(){Parent=new IntPtr(-3)});
        var regs=new[]{new Registration{page=1,usage=6,flags=0x2100,target=Handle},new Registration{page=1,usage=2,flags=0x2100,target=Handle}};
        if(!RegisterRawInputDevices(regs,2,(uint)Marshal.SizeOf(typeof(Registration))))throw new Exception("Input tracking unavailable");
        Refresh();
    }
    internal void Refresh(){
        uint count=0, size=(uint)Marshal.SizeOf(typeof(Entry));
        GetRawInputDeviceList(null,ref count,size);
        if(count>4096)return;
        var devices=new Entry[count+8]; count=(uint)devices.Length;
        var n=GetRawInputDeviceList(devices,ref count,size);
        if(n==uint.MaxValue)return;
        known.Clear(); Sources[0].Clear(); Sources[1].Clear();
        for(int i=0;i<n;i++) {
            var item=devices[i];
            if(item.type>1)continue;
            uint len=1024;var path=new StringBuilder((int)len);
            if(GetRawInputDeviceInfo(item.device,0x20000007,path,ref len)==uint.MaxValue)continue;
            foreach(var pair in ids) {
                if(path.ToString().IndexOf("_"+pair.Key,StringComparison.OrdinalIgnoreCase)<0)continue;
                known[item.device]=pair.Key;
                Sources[item.type].Add(pair.Key);
            }
        }

    }

    protected override void WndProc(ref Message msg){
        if(msg.Msg==0xfe)Refresh();
        if(msg.Msg==0xff && Activity!=null){
            Header head; uint len=(uint)Marshal.SizeOf(typeof(Header));string name;
            // RID_HEADER only. Never fetch key codes or a mouse input payload.
            if(GetRawInputData(msg.LParam,0x10000005,out head,ref len,len)!=uint.MaxValue && head.device!=IntPtr.Zero && head.type<=1){
                known.TryGetValue(head.device,out name);
                Activity((int)head.type,name);
            }
        }
        base.WndProc(ref msg);
    }
    public void Dispose(){DestroyHandle();}
}
