using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;

namespace Y44w
{
    public class MainWindow : Window
    {
        const string Ground = "#121211", Surface = "#21211F", Ink = "#F1F0EC", Ink2 = "#B4B2AB", Ink3 = "#96948D", Warn = "#F0A35E";
        const double PanelRatio = 3840.0 / 1200.0;

        const string Styles = @"<ResourceDictionary xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'>
<Style x:Key='Pill' TargetType='RadioButton'>
 <Setter Property='Foreground' Value='#D9D7D0'/><Setter Property='Margin' Value='0,0,6,6'/><Setter Property='FocusVisualStyle' Value='{x:Null}'/><Setter Property='Cursor' Value='Hand'/>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='RadioButton'>
  <Border x:Name='B' Background='#11FFFFFF' BorderBrush='Transparent' BorderThickness='2' CornerRadius='8' Padding='12,6'><ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/></Border>
  <ControlTemplate.Triggers>
   <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='B' Property='Background' Value='#30302D'/></Trigger>
   <Trigger Property='IsChecked' Value='True'><Setter TargetName='B' Property='Background' Value='Transparent'/><Setter Property='Foreground' Value='#121211'/></Trigger>
   <Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='B' Property='BorderBrush' Value='#96948D'/></Trigger>
   <Trigger Property='IsEnabled' Value='False'><Setter Property='Opacity' Value='0.4'/></Trigger>
  </ControlTemplate.Triggers></ControlTemplate></Setter.Value></Setter></Style>
<Style x:Key='Btn' TargetType='Button'>
 <Setter Property='Foreground' Value='#F1F0EC'/><Setter Property='Margin' Value='0,0,6,6'/><Setter Property='FocusVisualStyle' Value='{x:Null}'/><Setter Property='Cursor' Value='Hand'/>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Button'>
  <Border x:Name='B' Background='#21211F' BorderBrush='Transparent' BorderThickness='2' CornerRadius='8' Padding='12,6'><ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/></Border>
  <ControlTemplate.Triggers>
   <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='B' Property='Background' Value='#30302D'/></Trigger>
   <Trigger Property='IsPressed' Value='True'><Setter TargetName='B' Property='Background' Value='#3C3C38'/></Trigger>
   <Trigger Property='IsEnabled' Value='False'><Setter Property='Opacity' Value='0.4'/></Trigger>
   <Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='B' Property='BorderBrush' Value='#96948D'/></Trigger>
  </ControlTemplate.Triggers></ControlTemplate></Setter.Value></Setter></Style>
<Style x:Key='Tick' TargetType='CheckBox'><Setter Property='Foreground' Value='#B4B2AB'/><Setter Property='Margin' Value='10,0,0,6'/><Setter Property='Cursor' Value='Hand'/><Setter Property='FocusVisualStyle' Value='{x:Null}'/><Setter Property='VerticalAlignment' Value='Center'/>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='CheckBox'>
  <StackPanel Orientation='Horizontal' Background='Transparent'>
   <Border x:Name='B' Width='20' Height='20' CornerRadius='5' Background='#1A1A18' BorderBrush='#96948D' BorderThickness='1.5' VerticalAlignment='Center' Margin='0,0,9,0'><Path x:Name='C' Data='M4,8.5 L7.2,11.7 L13,5' Stroke='#121211' StrokeThickness='2.2' Visibility='Hidden'/></Border>
   <ContentPresenter VerticalAlignment='Center'/></StackPanel>
  <ControlTemplate.Triggers>
   <Trigger Property='IsChecked' Value='True'><Setter TargetName='B' Property='Background' Value='#F1F0EC'/><Setter TargetName='C' Property='Visibility' Value='Visible'/></Trigger>
   <Trigger Property='IsMouseOver' Value='True'><Setter Property='Foreground' Value='#F1F0EC'/></Trigger>
   <Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='B' Property='BorderBrush' Value='#FFFFFF'/></Trigger>
  </ControlTemplate.Triggers></ControlTemplate></Setter.Value></Setter></Style>
<Style x:Key='Field' TargetType='TextBox'>
 <Setter Property='Foreground' Value='#F1F0EC'/><Setter Property='CaretBrush' Value='#F1F0EC'/><Setter Property='Margin' Value='0,0,6,6'/>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='TextBox'>
  <Border x:Name='B' Background='#1A1A18' BorderBrush='#4A4944' BorderThickness='1' CornerRadius='8' Padding='9,6'><ScrollViewer x:Name='PART_ContentHost' VerticalAlignment='Center'/></Border>
  <ControlTemplate.Triggers><Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='B' Property='BorderBrush' Value='#F1F0EC'/></Trigger></ControlTemplate.Triggers>
 </ControlTemplate></Setter.Value></Setter></Style>
<Style x:Key='Fill' TargetType='RepeatButton'><Setter Property='Focusable' Value='False'/><Setter Property='IsTabStop' Value='False'/>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='RepeatButton'><Border Background='{TemplateBinding Background}' Height='{TemplateBinding Height}' CornerRadius='3'/></ControlTemplate></Setter.Value></Setter></Style>
<Style x:Key='Line' TargetType='Slider'><Setter Property='FocusVisualStyle' Value='{x:Null}'/><Setter Property='Height' Value='28'/><Setter Property='Cursor' Value='Hand'/>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Slider'>
  <Grid Background='Transparent'><Track x:Name='PART_Track'>
   <Track.DecreaseRepeatButton><RepeatButton x:Name='R1' Style='{StaticResource Fill}' Background='#F1F0EC' Height='4'/></Track.DecreaseRepeatButton>
   <Track.IncreaseRepeatButton><RepeatButton x:Name='R2' Style='{StaticResource Fill}' Background='#3C3C38' Height='4'/></Track.IncreaseRepeatButton>
   <Track.Thumb><Thumb Width='16' Height='16' Focusable='False'><Thumb.Template><ControlTemplate TargetType='Thumb'><Ellipse Fill='#F1F0EC'/></ControlTemplate></Thumb.Template></Thumb></Track.Thumb>
  </Track>
  <Border x:Name='F' CornerRadius='8' BorderThickness='2' BorderBrush='Transparent' Margin='-6,-2'/></Grid>
  <ControlTemplate.Triggers><Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='F' Property='BorderBrush' Value='#55534D'/></Trigger></ControlTemplate.Triggers>
 </ControlTemplate></Setter.Value></Setter></Style>
<Style x:Key='Panel' TargetType='Slider'><Setter Property='FocusVisualStyle' Value='{x:Null}'/><Setter Property='Cursor' Value='SizeWE'/>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Slider'><Border Background='Transparent'/></ControlTemplate></Setter.Value></Setter></Style>
<Style TargetType='ScrollBar'><Setter Property='Width' Value='12'/>
 <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='ScrollBar'><Grid Background='Transparent'><Track x:Name='PART_Track' IsDirectionReversed='True'>
  <Track.Thumb><Thumb><Thumb.Template><ControlTemplate TargetType='Thumb'><Border Background='#4A4944' CornerRadius='3' Margin='3,2'/></ControlTemplate></Thumb.Template></Thumb></Track.Thumb>
 </Track></Grid></ControlTemplate></Setter.Value></Setter></Style>
</ResourceDictionary>";

        [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

        readonly Worker worker = new Worker();
        readonly Dictionary<byte, Slider> sliders = new Dictionary<byte, Slider>();
        readonly Dictionary<byte, TextBlock> numbers = new Dictionary<byte, TextBlock>();
        readonly Dictionary<byte, List<RadioButton>> pills = new Dictionary<byte, List<RadioButton>>();
        readonly Dictionary<byte, int> current = new Dictionary<byte, int>();
        readonly ResourceDictionary styles = (ResourceDictionary)XamlReader.Parse(Styles);
        readonly TextBlock status = new TextBlock { TextWrapping = TextWrapping.Wrap, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 16, 0) };
        readonly WrapPanel profilePanel = new WrapPanel();
        readonly TextBlock noProfiles = Text("Noch keine Profile. Gib einen Namen ein, um die Werte von jetzt zu sichern.", 14, Ink3);
        readonly TextBox profileName;

        readonly Grid screen = new Grid { ClipToBounds = true };
        readonly Border light = new Border { HorizontalAlignment = HorizontalAlignment.Left };
        readonly Border bezel;
        readonly FrameworkElement onDark, onLight;
        readonly List<TextBlock> bigLabels = new List<TextBlock>();
        readonly TextBlock lockHint = Text("Helligkeit und Kontrast sperrt der Monitor, solange der dynamische Kontrast an ist.", 14, Ink3);
        FrameworkElement contrast;
        readonly List<RollingNumber> bigNumbers = new List<RollingNumber>();
        readonly Grid lit = new Grid { ClipToBounds = true, HorizontalAlignment = HorizontalAlignment.Left };
        readonly Dictionary<byte, GlideGroup> glides = new Dictionary<byte, GlideGroup>();
        readonly Dictionary<byte, RadioButton> awaiting = new Dictionary<byte, RadioButton>();
        readonly Sparks sparks = new Sparks(Hex(Ink));
        static readonly DependencyProperty LightProperty = DependencyProperty.Register("Light", typeof(double), typeof(MainWindow),
            new PropertyMetadata(0.0, (d, e) => { var w = (MainWindow)d; w.LayoutLight(); w.Tint(); }));
        readonly System.Windows.Shapes.Ellipse userDot = Dot("#F1F0EC");

        readonly Grid columns = new Grid();
        readonly StackPanel left, right;
        readonly Grid rgb = new Grid();
        readonly TextBlock rgbHint = Text("Rot, Grün und Blau lassen sich nur im Farbmodus „Benutzer“ ändern.", 14, Ink3);
        bool updating;
        readonly Arranger arranger = new Arranger();
        DragSnap snap;
        ZoneLayout zones = ZoneLayout.Get(Settings.Get("layout", "Mitte"));

        static SolidColorBrush Hex(string s) { return new SolidColorBrush((Color)ColorConverter.ConvertFromString(s)); }
        static TextBlock Text(string t, double size, string color)
        {
            var b = new TextBlock { Text = t, FontSize = size, Foreground = Hex(color), TextWrapping = TextWrapping.Wrap };
            if (Lang.Knows(t)) Lang.Bind(() => b.Text = Lang.T(t));
            return b;
        }
        static void SetName(DependencyObject o, Func<string> name) { Lang.Bind(() => AutomationProperties.SetName(o, name())); }
        static System.Windows.Shapes.Ellipse Dot(string c) { return new System.Windows.Shapes.Ellipse { Width = 12, Height = 12, Fill = Hex(c), Stroke = Hex("#66000000"), StrokeThickness = 1, Margin = new Thickness(0, 0, 8, 0), VerticalAlignment = VerticalAlignment.Center }; }

        public MainWindow()
        {
            Title = "Y44w Control"; MinWidth = 560; MinHeight = 420;
            Width = Math.Min(1080, SystemParameters.WorkArea.Width); Height = Math.Min(1040, SystemParameters.WorkArea.Height);
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            Background = Hex(Ground); Foreground = Hex(Ink); FontSize = 15;
            FontFamily = new FontFamily("Segoe UI Variable Text, Segoe UI");
            Resources.MergedDictionaries.Add(styles);

            onDark = PanelText(Ink, Ink2); onLight = PanelText("#121211", "#2A2926");
            bezel = MakePanel();

            profileName = new TextBox { Width = 170, MaxLength = 40, Style = (Style)styles["Field"] };
            SetName(profileName, () => Lang.T("Profilname"));
            profileName.KeyDown += (s, e) => { if (e.Key == Key.Enter) SaveProfile(); };

            left = new StackPanel(); right = new StackPanel();
            BuildColumns();

            var body = new StackPanel { Margin = new Thickness(32, 24, 28, 12) };
            body.Children.Add(bezel);
            body.Children.Add(WindowSection());
            body.Children.Add(columns);
            snap = new DragSnap(() => zones, ShowStatus) { Enabled = Settings.Get("snap", "1") == "1" };
            Closed += delegate { snap.Dispose(); };
            var scroll = new ScrollViewer { Content = body, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Focusable = false };

            var foot = new DockPanel { Margin = new Thickness(32, 10, 26, 4) };
            var reload = Btn("Werte neu einlesen", () => { ShowStatus(Lang.T("Lese Werte vom Monitor …"), false); worker.Run(() => { Ddc.Close(); worker.ReadAll(true); }); });
            DockPanel.SetDock(reload, Dock.Right); foot.Children.Add(reload); foot.Children.Add(status);
            var root = new DockPanel { Background = Hex(Ground) };
            var footBorder = new Border { Background = Hex("#1A1A18"), Child = foot };
            DockPanel.SetDock(footBorder, Dock.Bottom); root.Children.Add(footBorder); root.Children.Add(scroll);
            var layers = new Grid(); layers.Children.Add(root); layers.Children.Add(sparks);
            Content = layers;

            body.SizeChanged += delegate { Arrange(body.ActualWidth); };
            Arrange(Width - 60);

            worker.ValueRead = (c, v) => Dispatcher.BeginInvoke(new Action(() => ShowValue(c, v)));
            worker.Status = (s, e) => Dispatcher.BeginInvoke(new Action(() => ShowStatus(s, e)));
            ShowStatus(Lang.T("Lese Werte vom Monitor …"), false);
            ShowProfiles();
            Loaded += delegate { worker.Run(() => worker.ReadAll(true)); };
            SourceInitialized += delegate
            {
                IntPtr h = new WindowInteropHelper(this).Handle; int on = 1, color = 0x111212;
                DwmSetWindowAttribute(h, 20, ref on, 4); DwmSetWindowAttribute(h, 35, ref color, 4);
            };
        }

        FrameworkElement PanelText(string ink, string ink2)
        {
            var p = new StackPanel { VerticalAlignment = VerticalAlignment.Bottom, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(26, 0, 0, 12), IsHitTestVisible = false };
            var label = Text("Helligkeit", 18, ink2); label.TextWrapping = TextWrapping.NoWrap; bigLabels.Add(label);
            var n = new RollingNumber(new FontFamily("Segoe UI Variable Display, Segoe UI"), 132, 128, Hex(ink)) { Margin = new Thickness(-7, 0, 0, 0), HorizontalAlignment = HorizontalAlignment.Left };
            p.Children.Add(label); p.Children.Add(n); bigNumbers.Add(n);
            return p;
        }

        Border MakePanel()
        {
            Feature f = Features.Get(0x10);
            var s = NewSlider(f, "Panel", 0);
            lit.Children.Add(light); lit.Children.Add(onLight);
            light.HorizontalAlignment = HorizontalAlignment.Stretch;
            screen.Background = Hex("#0A0A09");
            screen.Children.Add(onDark); screen.Children.Add(lit); screen.Children.Add(s);
            screen.SizeChanged += delegate
            {
                LayoutLight();
                screen.Clip = new RectangleGeometry(new Rect(0, 0, screen.ActualWidth, screen.ActualHeight), 6, 6);
            };
            var b = new Border { Background = Hex("#2B2B28"), CornerRadius = new CornerRadius(14), Padding = new Thickness(8), Child = screen, Margin = new Thickness(0, 0, 0, 30),
                BorderThickness = new Thickness(1), BorderBrush = Hex("#3C3C38") };
            s.IsKeyboardFocusedChanged += delegate { b.BorderBrush = Hex(s.IsKeyboardFocused ? "#96948D" : "#3C3C38"); };
            Tint();
            return b;
        }

        void LayoutLight() { lit.Width = Math.Max(0, screen.ActualWidth * (double)GetValue(LightProperty) / 100); }

        void ShowBrightness(int v)
        {
            bool drag = sliders.ContainsKey(0x10) && sliders[0x10].IsMouseCaptured, first = !bigNumbers[0].HasValue;
            double way = Math.Abs(v - (double)GetValue(LightProperty));
            Motion.To(this, LightProperty, v, drag ? 0 : way <= 5 ? 160 : 600);
            foreach (var n in bigNumbers)
            {
                n.HasValue = true;
                Motion.To(n, RollingNumber.ValueProperty, v, first ? 900 : drag || way <= 5 ? 160 : 600);
                n.InvalidateMeasure(); n.InvalidateVisual();
            }
        }

        void Tint()
        {
            int mode; current.TryGetValue(Features.Color, out mode);
            double r = 0.95, g = 0.94, b = 0.92;
            if (mode == 5) { r = 1; g = 0.88; b = 0.79; }
            else if (mode == 8) { r = 0.83; g = 0.90; b = 1; }
            Color user = UserColor();
            if (mode == Features.CustomColor) { r = user.R / 255.0; g = user.G / 255.0; b = user.B / 255.0; }
            double level = 0.62 + 0.38 * (double)GetValue(LightProperty) / 100;
            light.Background = new SolidColorBrush(Color.FromRgb((byte)(255 * r * level), (byte)(255 * g * level), (byte)(255 * b * level)));
            userDot.Fill = new SolidColorBrush(user);
        }

        Color UserColor()
        {
            Func<byte, double> gain = c => { Slider s; return sliders.TryGetValue(c, out s) && current.ContainsKey(c) ? s.Value : 100; };
            double r = gain(0x16), g = gain(0x18), b = gain(0x1A), max = Math.Max(1, Math.Max(r, Math.Max(g, b)));
            Func<double, double, byte> part = (v, w) => (byte)(255 * w * (0.8 + 0.2 * v / max));
            return Color.FromRgb(part(r, 0.95), part(g, 0.94), part(b, 0.92));
        }

        void BuildColumns()
        {
            var tone = new Grid();
            contrast = SliderBlock(0x12);
            AddCells(tone, contrast, SliderBlock(0x62));
            lockHint.Visibility = Visibility.Collapsed;
            StackPanel picture = Section("Bild und Ton", tone, lockHint);

            AddCells(rgb, SliderBlock(0x16), SliderBlock(0x18), SliderBlock(0x1A));
            rgbHint.Visibility = Visibility.Collapsed;
            StackPanel colour = Section("Farbe", Choices(0x14), rgb, rgbHint);

            var row = new WrapPanel { Margin = new Thickness(0, 0, 0, 6) };
            row.Children.Add(profileName); row.Children.Add(Btn("Werte speichern", SaveProfile));
            var nameLabel = Text("Profilname", 15, Ink2); nameLabel.Margin = new Thickness(0, 0, 0, 7);
            profilePanel.Margin = new Thickness(-2, 0, 0, 0);
            left.Children.Add(Section("Profile", nameLabel, row, profilePanel, noProfiles));
            left.Children.Add(picture); left.Children.Add(colour);

            var play = new Grid(); AddCells(play, Choices(0xEF), Choices(0xEA));
            right.Children.Add(Section("Spielen", Choices(0xE0), play));
            right.Children.Add(Section("Eingang", Choices(0x60)));
            right.Children.Add(Section("Sprache", Languages()));

            columns.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(53, GridUnitType.Star) });
            columns.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(47, GridUnitType.Star) });
            columns.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            columns.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            columns.Children.Add(left); columns.Children.Add(right);
        }

        FrameworkElement Languages()
        {
            var w = new WrapPanel { Margin = new Thickness(-2, 0, 0, 0) };
            for (int i = 0; i < Lang.Codes.Length; i++)
            {
                string code = Lang.Codes[i];
                var r = new RadioButton { Content = Lang.Names[i], GroupName = "language", Style = (Style)styles["Pill"], Tag = code, IsChecked = code == Lang.Current };
                r.Click += delegate { SetLanguage(code); };
                w.Children.Add(r);
            }
            return new GlideGroup(w, Hex(Ink));
        }

        void SetLanguage(string code)
        {
            if (code == Lang.Current) return;
            Lang.Use(code);
            UpdateLock(); ShowProfiles();
            ShowStatus(Lang.T("Lese Werte vom Monitor …"), false);
            Remember("language", code);
            worker.Run(() => worker.ReadAll(true));
        }

        StackPanel WindowSection()
        {
            var name = Text("", 15, Ink2); name.Margin = new Thickness(0, 0, 0, 7);
            Action showName = () => name.Text = Lang.T("Aufteilung: {0}", Lang.T(zones.Name));
            Lang.Bind(showName);
            var w = new WrapPanel { Margin = new Thickness(-2, 0, 0, 0) };
            foreach (var l in ZoneLayout.All)
            {
                var item = l;
                var r = new RadioButton { GroupName = "layout", Style = (Style)styles["Pill"], Tag = l.Id };
                Lang.Bind(() => r.ToolTip = Lang.T(item.Name));
                SetName(r, () => Lang.T("Aufteilung: {0}", Lang.T(item.Name)));
                r.Content = Thumb(l, r);
                r.Checked += delegate { zones = item; showName(); };
                r.Click += delegate { Remember("layout", item.Id); };
                w.Children.Add(r);
            }
            var glide = new GlideGroup(w, Hex(Ink));
            foreach (RadioButton r in w.Children) if ((string)r.Tag == zones.Id) r.IsChecked = true;

            Button undo = null;
            undo = Btn("Rückgängig machen", () => { ShowStatus(arranger.Undo(), false); undo.IsEnabled = false; });
            undo.IsEnabled = false;
            var go = Btn("Fenster jetzt anordnen", () => { ShowStatus(arranger.Arrange(zones, Win.Candidates(), Win.WorkArea()), false); undo.IsEnabled = arranger.CanUndo; });
            var drag = new CheckBox { IsChecked = Settings.Get("snap", "1") == "1", Style = (Style)styles["Tick"] };
            Lang.Bind(() => drag.Content = Lang.T("Beim Ziehen mit Umschalttaste einrasten"));
            drag.Click += delegate { snap.Enabled = drag.IsChecked == true; Remember("snap", snap.Enabled ? "1" : "0"); };
            var row = new WrapPanel { Margin = new Thickness(-2, 6, 0, 0) };
            row.Children.Add(go); row.Children.Add(undo); row.Children.Add(drag);
            return Section("Fenster anordnen", name, glide, row);
        }

        static FrameworkElement Thumb(ZoneLayout l, Control owner)
        {
            const double W = 64, H = 20;
            var c = new Canvas { Width = W, Height = H, Margin = new Thickness(0, 2, 0, 2) };
            foreach (Rect z in l.Zones)
            {
                var b = new System.Windows.Shapes.Rectangle { Width = z.Width * W - 2, Height = z.Height * H - 2, RadiusX = 2, RadiusY = 2 };
                b.SetBinding(System.Windows.Shapes.Shape.FillProperty, new System.Windows.Data.Binding("Foreground") { Source = owner });
                Canvas.SetLeft(b, z.X * W + 1); Canvas.SetTop(b, z.Y * H + 1); c.Children.Add(b);
            }
            return c;
        }

        void Remember(string key, string value)
        {
            try { Settings.Set(key, value); }
            catch (Exception ex) { ShowStatus(Lang.T("Einstellung konnte nicht gespeichert werden: {0}", ex.Message), true); }
        }

        void Arrange(double width)
        {
            if (width <= 0) return;
            bezel.Height = Math.Round(Math.Max(190, (width - 18) / PanelRatio + 18));
            bool wide = width >= 780;
            Grid.SetColumnSpan(left, wide ? 1 : 2);
            Grid.SetColumn(right, wide ? 1 : 0); Grid.SetColumnSpan(right, wide ? 1 : 2); Grid.SetRow(right, wide ? 0 : 1);
            left.Margin = new Thickness(0, 0, wide ? 48 : 0, 0);
        }

        static void AddCells(Grid g, params FrameworkElement[] cells)
        {
            for (int i = 0; i < cells.Length; i++)
            {
                if (i > 0) g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(24) });
                g.ColumnDefinitions.Add(new ColumnDefinition());
                Grid.SetColumn(cells[i], i * 2); g.Children.Add(cells[i]);
            }
        }

        static StackPanel Section(string title, params UIElement[] content)
        {
            var p = new StackPanel { Margin = new Thickness(0, 0, 0, 26) };
            var t = Text(title, 21, Ink); t.FontWeight = FontWeights.SemiBold; t.Margin = new Thickness(0, 0, 0, 12);
            p.Children.Add(t);
            foreach (var c in content) p.Children.Add(c);
            return p;
        }

        Button Btn(string text, Action a)
        {
            var b = PlainBtn(text, a);
            Lang.Bind(() => b.Content = Lang.T(text));
            return b;
        }

        Button PlainBtn(string text, Action a)
        {
            var b = new Button { Content = text, Style = (Style)styles["Btn"] };
            b.Click += delegate { a(); };
            return b;
        }

        Slider NewSlider(Feature f, string style, double thumb)
        {
            var s = new Slider { Maximum = 100, SmallChange = 1, LargeChange = 5, IsSnapToTickEnabled = true, TickFrequency = 1, IsEnabled = false, Style = (Style)styles[style] };
            SetName(s, () => Lang.T(f.Name));
            Action<MouseEventArgs> follow = e =>
            {
                // Position am Elternelement messen, damit die Dehnung die Messung nicht verschiebt
                double w = s.ActualWidth - thumb, x = e.GetPosition((IInputElement)s.Parent).X;
                if (w <= 0) return;
                s.Value = Math.Round(Math.Max(0, Math.Min(100, (x - thumb / 2) / w * 100)));
                if (thumb > 0) Motion.Stretch(s, x < 0 ? x : Math.Max(0, x - s.ActualWidth));
            };
            s.PreviewMouseLeftButtonDown += (o, e) => { s.Focus(); s.CaptureMouse(); follow(e); e.Handled = true; };
            s.PreviewMouseMove += (o, e) => { if (s.IsMouseCaptured) follow(e); };
            s.PreviewMouseLeftButtonUp += (o, e) => { if (s.IsMouseCaptured) { s.ReleaseMouseCapture(); e.Handled = true; } };
            if (thumb > 0)
            {
                s.LostMouseCapture += delegate { Motion.Release(s); if (!s.IsMouseOver) Thicken(s, 4); };
                s.MouseEnter += delegate { Thicken(s, 8); };
                s.MouseLeave += delegate { if (!s.IsMouseCaptured) Thicken(s, 4); };
            }
            s.ValueChanged += delegate
            {
                ShowNumber(f.Code, (int)s.Value);
                if (Features.IsRgb(f.Code)) Tint();
                if (!updating) worker.Set(f.Code, (int)s.Value);
            };
            sliders[f.Code] = s;
            return s;
        }

        static void Thicken(Slider s, double height)
        {
            foreach (string part in new[] { "R1", "R2" })
            {
                var e = s.Template.FindName(part, s) as FrameworkElement;
                if (e != null) Motion.To(e, HeightProperty, height, 160);
            }
        }

        void ShowNumber(byte code, int v)
        {
            if (code == 0x10) ShowBrightness(v);
            else numbers[code].Text = v.ToString();
        }

        FrameworkElement SliderBlock(byte code)
        {
            Feature f = Features.Get(code);
            var p = new StackPanel { Margin = new Thickness(0, 0, 0, 8) };
            var head = new DockPanel();
            var num = Text("–", 15, Ink); num.FontWeight = FontWeights.SemiBold;
            DockPanel.SetDock(num, Dock.Right); head.Children.Add(num); head.Children.Add(Text(f.Name, 15, Ink2));
            numbers[code] = num;
            p.Children.Add(head); p.Children.Add(NewSlider(f, "Line", 16));
            return p;
        }

        FrameworkElement Choices(byte code)
        {
            Feature f = Features.Get(code);
            var p = new StackPanel { Margin = new Thickness(0, 0, 0, 12) };
            if (code != Features.Input) { var l = Text(f.Name, 15, Ink2); l.Margin = new Thickness(0, 0, 0, 7); p.Children.Add(l); }
            var w = new WrapPanel { Margin = new Thickness(-2, 0, 0, 0) }; var list = new List<RadioButton>();
            foreach (Option o in f.Options)
            {
                Option opt = o;
                var r = new RadioButton { GroupName = "g" + code, Style = (Style)styles["Pill"], Tag = opt.Value, IsEnabled = false };
                SetName(r, () => Lang.T(f.Name) + ": " + Lang.T(opt.Title));
                var title = new TextBlock(); Lang.Bind(() => title.Text = Lang.T(opt.Title));
                r.Content = title;
                var dot = code == Features.Color ? ModeDot(opt.Value) : null;
                if (dot != null)
                {
                    var c = new StackPanel { Orientation = Orientation.Horizontal };
                    r.Content = c; c.Children.Add(dot); c.Children.Add(title);
                }
                r.Click += delegate { Choose(f, opt); };
                list.Add(r); w.Children.Add(r);
            }
            pills[code] = list;
            glides[code] = new GlideGroup(w, Hex(Ink)); p.Children.Add(glides[code]);
            return p;
        }

        FrameworkElement ModeDot(int mode)
        {
            if (mode == 5) return Dot("#FFC9A8");
            if (mode == 6) return Dot("#F1F0EC");
            if (mode == 8) return Dot("#B9D3FF");
            return mode == Features.CustomColor ? userDot : null;
        }

        void ShowStatus(string s, bool error) { status.Text = s; status.Foreground = Hex(error ? Warn : Ink2); }

        void Choose(Feature f, Option o)
        {
            if (f.Code == Features.Input)
            {
                int cur; bool known = current.TryGetValue(f.Code, out cur);
                if (known && cur == o.Value) return;
                if (MessageBox.Show(this, Lang.T("Auf „{0}“ umschalten?\n\nDas Bild dieses PCs verschwindet dann. Zurück geht es über die Tasten am Monitor.", o.Title),
                    Lang.T("Eingang wechseln"), MessageBoxButton.OKCancel, MessageBoxImage.Warning, MessageBoxResult.Cancel) != MessageBoxResult.OK)
                { if (known) ShowValue(f.Code, cur); return; }
            }
            int before;
            if (!(current.TryGetValue(f.Code, out before) && before == o.Value)) awaiting[f.Code] = pills[f.Code].First(r => (int)r.Tag == o.Value);
            ShowStatus(Lang.T("{0}: sende …", Lang.T(f.Name)), false);
            worker.Set(f.Code, o.Value);
        }

        void ShowValue(byte code, int v)
        {
            current[code] = v;
            Slider s;
            if (sliders.TryGetValue(code, out s))
            {
                if (s.IsMouseCaptureWithin || worker.IsPending(code)) return;
                updating = true; s.Value = v; updating = false;
                ShowNumber(code, v);
                s.IsEnabled = true;
            }
            else
            {
                foreach (var r in pills[code]) { r.IsEnabled = true; if (!worker.IsPending(code)) r.IsChecked = (int)r.Tag == v; }
                glides[code].Place(true);
                RadioButton clicked;
                if (!worker.IsPending(code) && awaiting.TryGetValue(code, out clicked))
                {
                    awaiting.Remove(code);
                    if ((int)clicked.Tag == v) sparks.Burst(clicked);
                }
            }
            if (code == Features.Color)
            {
                bool user = v == Features.CustomColor;
                rgb.IsEnabled = user; rgb.Opacity = user ? 1 : 0.35;
                rgbHint.Visibility = user ? Visibility.Collapsed : Visibility.Visible;
            }
            UpdateLock();
            Tint();
        }

        // Bei eingeschaltetem dynamischem Kontrast nimmt der Monitor weder Helligkeit noch Kontrast an.
        void UpdateLock()
        {
            int v; bool locked = current.TryGetValue(Features.Dynamic, out v) && v == 1;
            foreach (byte c in new byte[] { 0x10, 0x12 }) sliders[c].IsEnabled = current.ContainsKey(c) && !locked;
            foreach (var l in bigLabels) l.Text = Lang.T(locked ? "Helligkeit, gesperrt" : "Helligkeit");
            contrast.Opacity = locked ? 0.35 : 1;
            lockHint.Visibility = locked ? Visibility.Visible : Visibility.Collapsed;
        }

        void SaveProfile()
        {
            string name = profileName.Text.Replace("|", " ").Trim();
            if (name == "") { ShowStatus(Lang.T("Gib zuerst einen Profilnamen ein."), true); profileName.Focus(); return; }
            var d = new Dictionary<byte, int>();
            foreach (byte c in Features.ProfileOrder) { int v; if (current.TryGetValue(c, out v) && Features.IsAllowed(c, v)) d[c] = v; }
            if (d.Count == 0) { ShowStatus(Lang.T("Noch keine Werte vom Monitor gelesen."), true); return; }
            try
            {
                var all = Profiles.Load(Profiles.PathName);
                if (all.ContainsKey(name) && MessageBox.Show(this, Lang.T("Profil „{0}“ überschreiben?", name), Lang.T("Profil"), MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
                all[name] = d; Profiles.Save(Profiles.PathName, all);
                profileName.Text = ""; ShowProfiles(); ShowStatus(Lang.T("Profil „{0}“ gespeichert.", name), false);
            }
            catch (Exception ex) { ShowStatus(Lang.T("Profil konnte nicht gespeichert werden: {0}", ex.Message), true); }
        }

        void ShowProfiles()
        {
            profilePanel.Children.Clear();
            try
            {
                foreach (var p in Profiles.Load(Profiles.PathName))
                {
                    string name = p.Key; var vals = p.Value;
                    var b = PlainBtn(name, () => { ShowStatus(Lang.T("Lade Profil „{0}“ …", name), false); worker.Run(() => worker.ApplyProfile(name, vals)); });
                    var del = new MenuItem { Header = Lang.T("Profil löschen") };
                    del.Click += delegate
                    {
                        if (MessageBox.Show(this, Lang.T("Profil „{0}“ löschen?", name), Lang.T("Profil"), MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
                        try { var all = Profiles.Load(Profiles.PathName); all.Remove(name); Profiles.Save(Profiles.PathName, all); ShowProfiles(); }
                        catch (Exception ex) { ShowStatus(Lang.T("Löschen fehlgeschlagen: {0}", ex.Message), true); }
                    };
                    b.ContextMenu = new ContextMenu(); b.ContextMenu.Items.Add(del);
                    b.ToolTip = Lang.T("Klicken lädt das Profil. Zum Löschen rechtsklicken.");
                    profilePanel.Children.Add(b);
                }
            }
            catch (Exception ex) { ShowStatus(Lang.T("Profile konnten nicht gelesen werden: {0}", ex.Message), true); }
            noProfiles.Visibility = profilePanel.Children.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}
