using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Media;

[assembly: AssemblyTitle("Y44w Control")]
[assembly: AssemblyVersion("1.0.0.0")]

namespace Y44w
{
    public class Option
    {
        public string Title; public int Value;
        public Option(string t, int v) { Title = t; Value = v; }
    }

    public class Feature
    {
        public byte Code; public string Name; public Option[] Options;
        public bool Slow;
        public bool IsSlider { get { return Options == null; } }
    }

    public static class Features
    {
        static Feature Slider(byte c, string n) { return new Feature { Code = c, Name = n }; }
        static Feature Choice(byte c, string n, bool slow, params Option[] o)
        { return new Feature { Code = c, Name = n, Slow = slow, Options = o }; }
        static Option O(string t, int v) { return new Option(t, v); }

        public const byte Color = 0x14, Input = 0x60, Hdr = 0xEF, Dynamic = 0xEA;
        public const int CustomColor = 0x0B;

        // Codes aus monitors\define\lenovo.json der Artery-Software 2.0.1629.2
        // sowie aus dem Capabilities-String des Monitors.
        public static readonly Feature[] All = new[] {
            Slider(0x10, "Helligkeit"),
            Slider(0x12, "Kontrast"),
            Slider(0x62, "Lautstärke"),
            Choice(Color, "Farbmodus", true, O("sRGB",1), O("Rötlich",5), O("Neutral",6), O("Bläulich",8),
                   O("BT.709",0x0C), O("DCI-P3",0x0D), O("Benutzer",CustomColor)),
            Slider(0x16, "Rot"),
            Slider(0x18, "Grün"),
            Slider(0x1A, "Blau"),
            Choice(0xE0, "Overdrive", false, O("Aus",0), O("Normal",1), O("Extrem",2)),
            Choice(Hdr, "HDR", true, O("Aus",0), O("Ein",1)),
            Choice(0xEA, "Dynamischer Kontrast", false, O("Aus",0), O("Ein",1)),
            // Bewusst weggelassen, weil der Y44w-10 im Test nicht messbar reagierte: 0xFA (Bildfrequenz-Anzeige),
            // 0xFB (Spielmodus), 0xFC (USB-Laden) und 0xDC (Blaulichtfilter). Artery bot sie trotzdem an.
            Choice(Input, "Eingang", true, O("DisplayPort",0x0F), O("HDMI 1",0x11), O("HDMI 2",0x12), O("USB-C 1",0x13), O("USB-C 2",0x14)),
        };
        // Reihenfolge ist wichtig: HDR und Farbmodus verändern andere Werte. Der dynamische Kontrast sperrt
        // Helligkeit und Kontrast und kommt deshalb zuletzt.
        public static readonly byte[] ProfileOrder = { Hdr, Color, 0xE0, 0x10, 0x12, 0x16, 0x18, 0x1A, 0x62, Dynamic };

        public static Feature Get(byte code) { return All.FirstOrDefault(f => f.Code == code); }
        public static bool IsAllowed(byte code, int value)
        {
            Feature f = Get(code);
            if (f == null) return false;
            return f.IsSlider ? value >= 0 && value <= 100 : f.Options.Any(o => o.Value == value);
        }
        public static bool IsRgb(byte c) { return c == 0x16 || c == 0x18 || c == 0x1A; }
    }

    public static class Ddc
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct PhysicalMonitor { public IntPtr Handle; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Description; }
        [StructLayout(LayoutKind.Sequential)]
        struct Rect { public int L, T, R, B; }
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct MonitorInfoEx { public int Size; public Rect Monitor, Work; public uint Flags; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Device; }
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct DisplayDevice
        {
            public int Size;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Name;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Text;
            public uint Flags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Id;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Key;
        }
        delegate bool EnumProc(IntPtr mon, IntPtr dc, IntPtr rect, IntPtr data);
        [DllImport("user32.dll")] static extern bool EnumDisplayMonitors(IntPtr dc, IntPtr clip, EnumProc cb, IntPtr data);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern bool GetMonitorInfo(IntPtr mon, ref MonitorInfoEx info);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern bool EnumDisplayDevices(string dev, uint index, ref DisplayDevice dd, uint flags);
        [DllImport("dxva2.dll")] static extern bool GetNumberOfPhysicalMonitorsFromHMONITOR(IntPtr mon, out uint count);
        [DllImport("dxva2.dll")] static extern bool GetPhysicalMonitorsFromHMONITOR(IntPtr mon, uint count, [Out] PhysicalMonitor[] list);
        [DllImport("dxva2.dll")] static extern bool DestroyPhysicalMonitor(IntPtr h);
        [DllImport("dxva2.dll")] static extern bool GetVCPFeatureAndVCPFeatureReply(IntPtr h, byte code, IntPtr type, out uint cur, out uint max);
        [DllImport("dxva2.dll")] static extern bool SetVCPFeature(IntPtr h, byte code, uint value);

        const int GapMs = 60;
        static readonly object Sync = new object();
        static IntPtr handle = IntPtr.Zero;
        static bool open;
        public static volatile object ScreenBox = IntPtr.Zero;
        public static IntPtr Screen { get { return (IntPtr)ScreenBox; } }

        static bool IsOurMonitor(IntPtr mon, string description)
        {
            if (description != null && description.IndexOf("Y44w", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            var mi = new MonitorInfoEx(); mi.Size = Marshal.SizeOf(typeof(MonitorInfoEx));
            if (!GetMonitorInfo(mon, ref mi)) return false;
            // Nur eindeutig, wenn an diesem Ausgang genau ein Monitor hängt (kein Klon-Modus).
            int active = 0; bool match = false;
            for (uint i = 0; ; i++)
            {
                var dd = new DisplayDevice(); dd.Size = Marshal.SizeOf(typeof(DisplayDevice));
                if (!EnumDisplayDevices(mi.Device, i, ref dd, 0)) break;
                if ((dd.Flags & 1) == 0) continue;
                active++;
                if (dd.Id != null && dd.Id.IndexOf("LEN65EA", StringComparison.OrdinalIgnoreCase) >= 0) match = true;
            }
            return match && active == 1;
        }

        public static void Close()
        {
            lock (Sync) { if (open) DestroyPhysicalMonitor(handle); open = false; handle = IntPtr.Zero; }
        }

        public static bool Open()
        {
            lock (Sync)
            {
                if (open) return true;
                var mons = new List<IntPtr>();
                EnumProc cb = (m, a, b, c) => { mons.Add(m); return true; };
                EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, cb, IntPtr.Zero);
                GC.KeepAlive(cb);
                foreach (var m in mons)
                {
                    uint n;
                    if (!GetNumberOfPhysicalMonitorsFromHMONITOR(m, out n) || n == 0) continue;
                    var list = new PhysicalMonitor[n];
                    if (!GetPhysicalMonitorsFromHMONITOR(m, n, list)) continue;
                    foreach (var p in list)
                    {
                        if (!open && IsOurMonitor(m, p.Description)) { handle = p.Handle; open = true; ScreenBox = m; }
                        else DestroyPhysicalMonitor(p.Handle);
                    }
                    if (open) return true;
                }
                return false;
            }
        }

        public static bool Read(byte code, out int value)
        {
            lock (Sync)
            {
                value = 0;
                for (int i = 0; i < 4; i++)
                {
                    if (i == 2) Close();               // Handle evtl. veraltet (Standby, Auflösungswechsel)
                    if (!Open()) return false;
                    Thread.Sleep(GapMs);
                    uint cur, max;
                    if (GetVCPFeatureAndVCPFeatureReply(handle, code, IntPtr.Zero, out cur, out max))
                    { value = (int)(cur & 0xFF); return true; }
                }
                return false;
            }
        }

        public static bool Write(byte code, int value)
        {
            if (!Features.IsAllowed(code, value)) return false;
            lock (Sync)
            {
                for (int i = 0; i < 3; i++)
                {
                    if (i == 2) Close();
                    if (!Open()) return false;
                    Thread.Sleep(GapMs);
                    if (SetVCPFeature(handle, code, (uint)value)) return true;
                }
                return false;
            }
        }
    }

    public class Worker
    {
        readonly object sync = new object();
        readonly Dictionary<byte, int> pending = new Dictionary<byte, int>();
        readonly Queue<Action> jobs = new Queue<Action>();
        public Action<byte, int> ValueRead = delegate { };
        public Action<string, bool> Status = delegate { };

        public Worker() { var t = new Thread(Loop); t.IsBackground = true; t.Start(); }

        public void Set(byte code, int value) { lock (sync) { pending[code] = value; Monitor.Pulse(sync); } }
        public void Run(Action a) { lock (sync) { jobs.Enqueue(a); Monitor.Pulse(sync); } }
        public bool IsPending(byte code) { lock (sync) return pending.ContainsKey(code); }

        void Loop()
        {
            while (true)
            {
                Action job = null; byte code = 0; int value = 0;
                lock (sync)
                {
                    while (pending.Count == 0 && jobs.Count == 0) Monitor.Wait(sync);
                    if (pending.Count > 0) { var p = pending.First(); code = p.Key; value = p.Value; pending.Remove(code); }
                    else job = jobs.Dequeue();
                }
                try { if (job != null) job(); else Apply(code, value); }
                catch (Exception ex) { Status(Lang.T("Fehler: {0}", ex.Message), true); }
            }
        }

        void Apply(byte code, int value)
        {
            Feature f = Features.Get(code); string name = Lang.T(f.Name);
            if (!Ddc.Write(code, value)) { Status(Lang.T("{0}: Der Monitor hat den Befehl nicht angenommen.", name), true); ReadOne(f); return; }
            if (code == Features.Input) { Status(Lang.T("Eingang umgeschaltet."), false); return; }
            if (f.Slow) { Thread.Sleep(1500); ReadAll(false); }
            if (!IsPending(code))
            {
                int now;
                if (!Ddc.Read(code, out now)) Status(Lang.T("{0}: gesendet, aber nicht bestätigt.", name), true);
                else
                {
                    ValueRead(code, now);
                    if (now == value) Status(Lang.T("{0}: übernommen.", name), false);
                    else Status(Lang.T("{0}: Der Monitor bleibt bei einem anderen Wert (im aktuellen Modus evtl. gesperrt).", name), true);
                }
            }
        }

        void ReadOne(Feature f) { int v; if (Ddc.Read(f.Code, out v)) ValueRead(f.Code, v); }

        public void ReadAll(bool report)
        {
            if (!Ddc.Open()) { Status(Lang.T("Y44w nicht gefunden. Ist DDC/CI im Monitormenü eingeschaltet?"), true); return; }
            int failed = 0;
            foreach (var f in Features.All)
            {
                int v;
                if (Ddc.Read(f.Code, out v)) ValueRead(f.Code, v); else failed++;
            }
            if (report) Status(failed == 0 ? Lang.T("Verbunden mit Y44w-10.") : Lang.T("{0} Werte konnten nicht gelesen werden.", failed), failed > 0);
        }

        public void ApplyProfile(string name, Dictionary<byte, int> p)
        {
            var bad = new List<string>();
            int dynamicBefore;
            bool unlocked = Ddc.Read(Features.Dynamic, out dynamicBefore) && dynamicBefore == 1 && Ddc.Write(Features.Dynamic, 0);
            if (unlocked) Thread.Sleep(500);
            foreach (byte c in Features.ProfileOrder)
            {
                int want, now;
                if (!p.TryGetValue(c, out want)) continue;
                int mode;
                if (Features.IsRgb(c) && (!p.TryGetValue(Features.Color, out mode) || mode != Features.CustomColor)) continue;
                Feature f = Features.Get(c);
                if (Ddc.Read(c, out now) && now == want) continue;
                bool ok = Ddc.Write(c, want);
                Thread.Sleep(f.Slow ? 1500 : 100);
                if (!ok || !Ddc.Read(c, out now) || now != want) bad.Add(Lang.T(f.Name));
            }
            if (unlocked && !p.ContainsKey(Features.Dynamic)) { Ddc.Write(Features.Dynamic, 1); Thread.Sleep(200); }
            ReadAll(false);
            Status(bad.Count == 0 ? Lang.T("Profil „{0}“ geladen.", name) : Lang.T("Profil „{0}“: nicht übernommen: {1}", name, string.Join(", ", bad)), bad.Count > 0);
        }
    }

    public static class Profiles
    {
        public static string PathName { get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Y44wControl.profile.txt"); } }

        public static SortedDictionary<string, Dictionary<byte, int>> Load(string path)
        {
            var r = new SortedDictionary<string, Dictionary<byte, int>>(StringComparer.CurrentCultureIgnoreCase);
            if (!File.Exists(path)) return r;
            foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
            {
                int i = line.IndexOf('|'); if (i <= 0) continue;
                var d = new Dictionary<byte, int>();
                foreach (string part in line.Substring(i + 1).Split(';'))
                {
                    string[] kv = part.Split('='); byte c; int v;
                    if (kv.Length == 2 && byte.TryParse(kv[0], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out c)
                        && int.TryParse(kv[1], NumberStyles.None, CultureInfo.InvariantCulture, out v)
                        && Features.ProfileOrder.Contains(c) && Features.IsAllowed(c, v)) d[c] = v;
                }
                r[line.Substring(0, i)] = d;
            }
            return r;
        }

        public static void Save(string path, SortedDictionary<string, Dictionary<byte, int>> all)
        {
            string tmp = path + ".tmp";
            File.WriteAllLines(tmp, all.Select(p => p.Key + "|" + string.Join(";", p.Value.Select(v => v.Key.ToString("X2") + "=" + v.Value))), Encoding.UTF8);
            if (File.Exists(path)) File.Replace(tmp, path, null); else File.Move(tmp, path);
        }
    }

    public static class Program
    {
        [STAThread]
        public static void Main()
        {
            bool first;
            using (var m = new Mutex(true, "Y44wControl.SingleInstance", out first))
            {
                if (!first) { MessageBox.Show(Lang.T("Y44w Control läuft bereits."), "Y44w Control"); return; }
                new Application().Run(new MainWindow());
            }
        }
    }
}
