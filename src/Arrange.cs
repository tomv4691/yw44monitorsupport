using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;

namespace Y44w
{
    public class ZoneLayout
    {
        public string Id, Name; public Rect[] Zones;
        ZoneLayout(string id, string name, params double[] v)
        {
            Id = id; Name = name;
            Zones = Enumerable.Range(0, v.Length / 4).Select(i => new Rect(v[i * 4], v[i * 4 + 1], v[i * 4 + 2], v[i * 4 + 3])).ToArray();
        }
        const double T = 1.0 / 3;
        public static readonly ZoneLayout[] All = {
            new ZoneLayout("H2", "Zwei Hälften", 0,0,.5,1, .5,0,.5,1),
            new ZoneLayout("H12", "Schmal links, breit rechts", 0,0,T,1, T,0,2*T,1),
            new ZoneLayout("H21", "Breit links, schmal rechts", 0,0,2*T,1, 2*T,0,T,1),
            new ZoneLayout("Mitte", "Breite Mitte", 0,0,.25,1, .25,0,.5,1, .75,0,.25,1),
            new ZoneLayout("H3", "Drei Spalten", 0,0,T,1, T,0,T,1, 2*T,0,T,1),
            new ZoneLayout("H4", "Vier Spalten", 0,0,.25,1, .25,0,.25,1, .5,0,.25,1, .75,0,.25,1),
            new ZoneLayout("RightT", "Links groß, rechts geteilt", 0,0,.5,1, .5,0,.5,.5, .5,.5,.5,.5),
            new ZoneLayout("Quad", "Vier Viertel", 0,0,.5,.5, .5,0,.5,.5, 0,.5,.5,.5, .5,.5,.5,.5),
            new ZoneLayout("T", "Oben breit, unten geteilt", 0,0,1,.5, 0,.5,.5,.5, .5,.5,.5,.5),
            new ZoneLayout("V2", "Oben und unten", 0,0,1,.5, 0,.5,1,.5),
        };
        public static ZoneLayout Get(string id) { return All.FirstOrDefault(l => l.Id == id) ?? All[0]; }

        public Int32Rect[] Pixels(Int32Rect area)
        {
            return Zones.Select(z =>
            {
                int l = (int)Math.Round(z.Left * area.Width), r = (int)Math.Round(z.Right * area.Width), t = (int)Math.Round(z.Top * area.Height), b = (int)Math.Round(z.Bottom * area.Height);
                return new Int32Rect(area.X + l, area.Y + t, r - l, b - t);
            }).ToArray();
        }
    }

    public static class Settings
    {
        public static string PathName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Y44wControl.settings.txt");
        public static string Get(string key, string fallback)
        {
            try
            {
                if (!File.Exists(PathName)) return fallback;
                string line = File.ReadAllLines(PathName).FirstOrDefault(l => l.StartsWith(key + "="));
                return line == null ? fallback : line.Substring(key.Length + 1);
            }
            catch (IOException) { return fallback; }
        }
        public static void Set(string key, string value)
        {
            var lines = File.Exists(PathName) ? File.ReadAllLines(PathName).Where(l => !l.StartsWith(key + "=")).ToList() : new List<string>();
            lines.Add(key + "=" + value);
            File.WriteAllLines(PathName, lines);
        }
    }

    public static class Win
    {
        [StructLayout(LayoutKind.Sequential)] public struct RECT { public int L, T, R, B; }
        [StructLayout(LayoutKind.Sequential)] public struct POINT { public int X, Y; }
        [StructLayout(LayoutKind.Sequential)] public struct PLACEMENT { public int Length, Flags, Show; public POINT Min, Max; public RECT Normal; }
        [StructLayout(LayoutKind.Sequential)] struct MONITORINFO { public int Size; public RECT Monitor, Work; public uint Flags; }
        delegate bool EnumProc(IntPtr h, IntPtr p);
        public delegate void EventProc(IntPtr hook, uint ev, IntPtr h, int obj, int child, uint thread, uint time);

        [DllImport("user32.dll")] static extern bool EnumWindows(EnumProc cb, IntPtr p);
        [DllImport("user32.dll")] static extern bool IsWindow(IntPtr h);
        [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
        [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
        [DllImport("user32.dll")] static extern bool IsZoomed(IntPtr h);
        [DllImport("user32.dll")] static extern bool IsHungAppWindow(IntPtr h);
        [DllImport("user32.dll")] static extern int GetWindowTextLength(IntPtr h);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder s, int n);
        [DllImport("user32.dll")] static extern IntPtr GetWindow(IntPtr h, uint cmd);
        [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
        [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h, int i, int v);
        [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
        [DllImport("user32.dll")] static extern IntPtr MonitorFromWindow(IntPtr h, uint flags);
        [DllImport("user32.dll")] static extern IntPtr MonitorFromPoint(POINT p, uint flags);
        [DllImport("user32.dll")] static extern bool GetMonitorInfo(IntPtr m, ref MONITORINFO i);
        [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
        [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int hgt, uint flags);
        [DllImport("user32.dll")] static extern bool GetWindowPlacement(IntPtr h, ref PLACEMENT p);
        [DllImport("user32.dll")] static extern bool SetWindowPlacement(IntPtr h, ref PLACEMENT p);
        [DllImport("user32.dll")] public static extern bool GetCursorPos(out POINT p);
        [DllImport("user32.dll")] public static extern short GetAsyncKeyState(int key);
        [DllImport("user32.dll")] public static extern IntPtr SetWinEventHook(uint min, uint max, IntPtr mod, EventProc cb, uint pid, uint thread, uint flags);
        [DllImport("user32.dll")] public static extern bool UnhookWinEvent(IntPtr hook);
        [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h, int attr, out RECT r, int size);
        [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h, int attr, out int v, int size);

        const int Style = -16, ExStyle = -20, ThickFrame = 0x40000, ToolWindow = 0x80;

        public static IntPtr TargetMonitor()
        {
            var i = new MONITORINFO(); i.Size = Marshal.SizeOf(i);
            IntPtr m = Ddc.Screen;
            return m != IntPtr.Zero && GetMonitorInfo(m, ref i) ? m : MonitorFromPoint(new POINT(), 1);
        }

        public static Int32Rect WorkArea()
        {
            var i = new MONITORINFO(); i.Size = Marshal.SizeOf(i);
            GetMonitorInfo(TargetMonitor(), ref i);
            return new Int32Rect(i.Work.L, i.Work.T, i.Work.R - i.Work.L, i.Work.B - i.Work.T);
        }

        public static List<IntPtr> Candidates()
        {
            var list = new List<IntPtr>(); IntPtr target = TargetMonitor(); uint own = (uint)Process.GetCurrentProcess().Id;
            EnumProc cb = (h, p) =>
            {
                uint pid; int cloaked; GetWindowThreadProcessId(h, out pid);
                if (pid == own || !IsWindowVisible(h) || IsIconic(h) || GetWindowTextLength(h) == 0) return true;
                if ((GetWindowLong(h, Style) & ThickFrame) == 0 || (GetWindowLong(h, ExStyle) & ToolWindow) != 0) return true;
                if (GetWindow(h, 4) != IntPtr.Zero || MonitorFromWindow(h, 0) != target) return true;
                if (DwmGetWindowAttribute(h, 14, out cloaked, 4) == 0 && cloaked != 0) return true;   // andere virtuelle Desktops
                var cls = new StringBuilder(64); GetClassName(h, cls, 64);
                if (cls.ToString() == "Progman" || cls.ToString() == "WorkerW") return true;
                list.Add(h); return true;
            };
            EnumWindows(cb, IntPtr.Zero); GC.KeepAlive(cb);
            return list;
        }

        public static bool Frame(IntPtr h, out RECT r) { return DwmGetWindowAttribute(h, 9, out r, 16) == 0 || GetWindowRect(h, out r); }

        public static PLACEMENT Placement(IntPtr h) { var p = new PLACEMENT(); p.Length = Marshal.SizeOf(p); GetWindowPlacement(h, ref p); return p; }
        public static bool Restore(IntPtr h, PLACEMENT p) { return IsWindow(h) && !IsHungAppWindow(h) && SetWindowPlacement(h, ref p); }

        public static bool Move(IntPtr h, Int32Rect to)
        {
            if (!IsWindow(h) || IsHungAppWindow(h)) return false;
            if (IsZoomed(h) || IsIconic(h))
            {
                PLACEMENT p = Placement(h); p.Show = 4; p.Flags = 0;       // wiederherstellen, ohne zu aktivieren
                if (!SetWindowPlacement(h, ref p)) return false;
            }
            for (int i = 0; i < 2; i++)
            {
                RECT o, f;
                if (!GetWindowRect(h, out o) || !Frame(h, out f)) return false;
                if (f.L == to.X && f.T == to.Y && f.R - f.L == to.Width && f.B - f.T == to.Height) return true;
                int l = f.L - o.L, t = f.T - o.T, r = o.R - f.R, b = o.B - f.B;
                if (!SetWindowPos(h, IntPtr.Zero, to.X - l, to.Y - t, to.Width + l + r, to.Height + t + b, 0x14)) return false;
            }
            return true;
        }

        public static void MakeOverlay(IntPtr h) { SetWindowLong(h, ExStyle, GetWindowLong(h, ExStyle) | 0x20 | ToolWindow | 0x8000000); }
    }

    public class Arranger
    {
        readonly Dictionary<IntPtr, Win.PLACEMENT> before = new Dictionary<IntPtr, Win.PLACEMENT>();
        public bool CanUndo { get { return before.Count > 0; } }

        public string Arrange(ZoneLayout layout, IList<IntPtr> windows, Int32Rect area)
        {
            if (windows.Count == 0) return Lang.T("Keine passenden Fenster offen.");
            before.Clear();
            var zones = layout.Pixels(area).OrderByDescending(z => (long)z.Width * z.Height / 100).ToArray();
            int moved = 0, failed = 0;
            foreach (IntPtr h in windows)
            {
                if (moved == zones.Length) break;
                var p = Win.Placement(h);
                if (Win.Move(h, zones[moved])) { before[h] = p; moved++; } else failed++;
            }
            string s = moved == 1 ? Lang.T("1 Fenster angeordnet.") : Lang.T("{0} Fenster angeordnet.", moved);
            if (failed > 0) s += " " + Lang.T("{0} ließen sich nicht verschieben (evtl. als Administrator gestartet).", failed);
            return s;
        }

        public string Undo()
        {
            int n = before.Count(p => Win.Restore(p.Key, p.Value));
            before.Clear();
            return n == 1 ? Lang.T("1 Fenster zurückgesetzt.") : Lang.T("{0} Fenster zurückgesetzt.", n);
        }
    }

    public class DragSnap : IDisposable
    {
        const uint Start = 0x000A, End = 0x000B;
        readonly Win.EventProc proc;            // Referenz halten, sonst räumt der GC den Rückruf ab
        readonly IntPtr hook;
        readonly DispatcherTimer timer = new DispatcherTimer(DispatcherPriority.Input) { Interval = TimeSpan.FromMilliseconds(30) };
        readonly Func<ZoneLayout> layout; readonly Action<string, bool> report;
        Overlay overlay; IntPtr window; int ticks, zone = -1; Win.RECT size; bool resizing;
        public bool Enabled = true;
        public Func<bool> Shift = () => (Win.GetAsyncKeyState(0x10) & 0x8000) != 0;
        public Func<Win.POINT> Cursor = () => { Win.POINT p; Win.GetCursorPos(out p); return p; };
        public bool OverlayVisible { get { return overlay != null && overlay.IsVisible; } }

        public DragSnap(Func<ZoneLayout> current, Action<string, bool> status)
        {
            layout = current; report = status; proc = OnEvent;
            hook = Win.SetWinEventHook(Start, End, IntPtr.Zero, proc, 0, 0, 2);   // nur Ereignisse anderer Programme
            timer.Tick += delegate { Tick(); };
        }

        void OnEvent(IntPtr hk, uint ev, IntPtr h, int obj, int child, uint thread, uint time)
        {
            if (obj != 0) return;
            if (ev == Start && Enabled) { window = h; ticks = 0; zone = -1; resizing = false; timer.Start(); }
            else if (ev == End && window == h && timer.IsEnabled)
            {
                Tick(); timer.Stop();
                int target = zone; Hide(); window = IntPtr.Zero;
                if (target < 0) return;
                var l = layout();
                bool ok = Win.Move(h, l.Pixels(Win.WorkArea())[target]);
                report(Lang.T(ok ? "Fenster eingerastet." : "Dieses Fenster lässt sich nicht verschieben (evtl. als Administrator gestartet)."), !ok);
            }
        }

        void Tick()
        {
            Win.RECT r; if (!Win.GetWindowRect(window, out r)) { timer.Stop(); Hide(); return; }
            // Maximierte Fenster schrumpfen zu Beginn des Ziehens; erst danach heißt eine neue Größe "Größe ändern".
            if (++ticks <= 4) size = r;
            else if (r.R - r.L != size.R - size.L || r.B - r.T != size.B - size.T) resizing = true;
            if (resizing || !Shift()) { Hide(); return; }
            Int32Rect area = Win.WorkArea(); Win.POINT p = Cursor();
            var zones = layout().Pixels(area);
            zone = Array.FindIndex(zones, z => p.X >= z.X && p.X < z.X + z.Width && p.Y >= z.Y && p.Y < z.Y + z.Height);
            if (overlay == null) overlay = new Overlay();
            overlay.Show(layout(), area, zone);
        }

        void Hide() { zone = -1; if (overlay != null && overlay.IsVisible) overlay.Hide(); }
        public void Dispose() { timer.Stop(); Win.UnhookWinEvent(hook); if (overlay != null) overlay.Close(); }

        class Overlay : Window
        {
            readonly Canvas canvas = new Canvas(); ZoneLayout shown; int marked = -2;
            public Overlay()
            {
                WindowStyle = WindowStyle.None; AllowsTransparency = true; Background = Brushes.Transparent; Topmost = true;
                ShowInTaskbar = false; ShowActivated = false; IsHitTestVisible = false; ResizeMode = ResizeMode.NoResize; Content = canvas;
                WindowStartupLocation = WindowStartupLocation.Manual;
                SourceInitialized += delegate { Win.MakeOverlay(new WindowInteropHelper(this).Handle); };
                SizeChanged += delegate { Draw(); };
            }
            public void Show(ZoneLayout l, Int32Rect a, int mark)
            {
                bool fresh = l != shown || mark != marked; shown = l; marked = mark;
                if (!IsVisible)
                {
                    Show();
                    Win.SetWindowPos(new WindowInteropHelper(this).Handle, new IntPtr(-1), a.X, a.Y, a.Width, a.Height, 0x10);
                }
                if (fresh) Draw();
            }
            void Draw()
            {
                canvas.Children.Clear();
                if (shown == null) return;
                for (int i = 0; i < shown.Zones.Length; i++)
                {
                    Rect z = shown.Zones[i]; bool on = i == marked;
                    var b = new Border { Width = Math.Max(0, z.Width * ActualWidth - 12), Height = Math.Max(0, z.Height * ActualHeight - 12), CornerRadius = new CornerRadius(10),
                        Background = new SolidColorBrush(on ? Color.FromArgb(0x99, 0xF1, 0xF0, 0xEC) : Color.FromArgb(0x80, 0x12, 0x12, 0x11)),
                        BorderBrush = new SolidColorBrush(Color.FromArgb(0xCC, 0xF1, 0xF0, 0xEC)), BorderThickness = new Thickness(on ? 3 : 1) };
                    Canvas.SetLeft(b, z.X * ActualWidth + 6); Canvas.SetTop(b, z.Y * ActualHeight + 6);
                    canvas.Children.Add(b);
                }
            }
        }
    }
}
