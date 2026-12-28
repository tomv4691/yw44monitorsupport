using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Y44w
{
    public static class Motion
    {
        public static bool Enabled = SystemParameters.ClientAreaAnimation;

        public static void To(DependencyObject target, DependencyProperty prop, double value, int ms, IEasingFunction ease = null)
        {
            var a = (IAnimatable)target;
            if (!Enabled || ms <= 0) { a.BeginAnimation(prop, null); target.SetValue(prop, value); return; }
            a.BeginAnimation(prop, new DoubleAnimation(value, TimeSpan.FromMilliseconds(ms)) { EasingFunction = ease ?? new CubicEase { EasingMode = EasingMode.EaseOut } });
        }

        public static double Rubber(double distance, double limit) { return limit * Math.Tanh(distance / (2 * limit)); }

        public static void Stretch(FrameworkElement e, double overshoot)
        {
            if (!Enabled || e.ActualWidth <= 0) return;
            var t = e.RenderTransform as ScaleTransform;
            if (t == null || t.IsFrozen) e.RenderTransform = t = new ScaleTransform(1, 1);
            if (overshoot == 0) { if (t.ScaleX != 1) To(t, ScaleTransform.ScaleXProperty, 1, 90); return; }
            e.RenderTransformOrigin = new Point(overshoot > 0 ? 0 : 1, 0.5);
            To(t, ScaleTransform.ScaleXProperty, 1 + Math.Abs(Rubber(overshoot, 12)) / e.ActualWidth, 0);
        }

        public static void Release(FrameworkElement e)
        {
            var t = e.RenderTransform as ScaleTransform;
            if (t != null && !t.IsFrozen) To(t, ScaleTransform.ScaleXProperty, 1, 650, new ElasticEase { Oscillations = 2, Springiness = 5, EasingMode = EasingMode.EaseOut });
        }
    }

    public class RollingNumber : FrameworkElement
    {
        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(double), typeof(RollingNumber),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.AffectsMeasure));
        public double Value { get { return (double)GetValue(ValueProperty); } set { SetValue(ValueProperty, value); } }

        readonly FormattedText[] digits = new FormattedText[10];
        readonly FormattedText dash;
        readonly double line;
        public bool HasValue;

        public RollingNumber(FontFamily font, double size, double lineHeight, Brush ink)
        {
            line = lineHeight;
            var face = new Typeface(font, FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);
            Func<string, FormattedText> make = s => new FormattedText(s, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, face, size, ink, VisualTreeHelper.GetDpi(this).PixelsPerDip);
            for (int i = 0; i < 10; i++) digits[i] = make(i.ToString());
            dash = make("–");
        }

        public static double Position(double value, int place)
        {
            double p = value;
            for (int i = 0; i < place; i++) { double q = p / 10, whole = Math.Floor(q); p = whole + Math.Max(0, (q - whole) * 10 - 9); }
            return p;
        }

        struct Wheel { public int A, B; public double Part, Width, Opacity; }

        List<Wheel> Wheels()
        {
            var list = new List<Wheel>();
            double v = Math.Max(0, Value), near = Math.Round(v);
            if (Math.Abs(v - near) < 1e-6) v = near;
            for (int place = 2; place >= 0; place--)
            {
                double p = Position(v, place), whole = Math.Floor(p);
                double show = place == 0 ? 1 : Math.Min(1, p);
                if (show <= 0) continue;
                var w = new Wheel { A = (int)whole % 10, B = ((int)whole + 1) % 10, Part = p - whole, Opacity = show };
                w.Width = (digits[w.A].WidthIncludingTrailingWhitespace * (1 - w.Part) + digits[w.B].WidthIncludingTrailingWhitespace * w.Part) * show;
                list.Add(w);
            }
            return list;
        }

        protected override Size MeasureOverride(Size available)
        {
            return new Size(HasValue ? Wheels().Sum(w => w.Width) : dash.WidthIncludingTrailingWhitespace, line);
        }

        protected override void OnRender(DrawingContext dc)
        {
            if (!HasValue) { dc.DrawText(dash, new Point(0, (line - dash.Height) / 2)); return; }
            double x = 0;
            foreach (var w in Wheels())
            {
                double top = (line - digits[w.A].Height) / 2;
                dc.PushClip(new RectangleGeometry(new Rect(x - 4, 0, w.Width + 8, line)));
                dc.PushOpacity(w.Opacity);
                dc.DrawText(digits[w.A], new Point(x, top - w.Part * line));
                if (w.Part > 0) dc.DrawText(digits[w.B], new Point(x, top + (1 - w.Part) * line));
                dc.Pop(); dc.Pop();
                x += w.Width;
            }
        }
    }

    public class GlideGroup : Grid
    {
        readonly Border mark = new Border { CornerRadius = new CornerRadius(7), HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Visibility = Visibility.Hidden };
        readonly TranslateTransform at = new TranslateTransform();
        readonly WrapPanel panel;

        public GlideGroup(WrapPanel buttons, Brush fill)
        {
            panel = buttons; mark.Background = fill; mark.RenderTransform = at;
            Children.Add(mark); Children.Add(buttons);
            buttons.SizeChanged += delegate { Place(false); };
            foreach (System.Windows.Controls.Primitives.ToggleButton b in buttons.Children)
            {
                b.Checked += delegate { Place(true); };
                b.SizeChanged += delegate { Place(false); };
            }
        }

        public void Place(bool glide)
        {
            var b = panel.Children.OfType<System.Windows.Controls.Primitives.ToggleButton>().FirstOrDefault(x => x.IsChecked == true);
            if (b == null || b.ActualWidth <= 0) { mark.Visibility = Visibility.Hidden; return; }
            Point p = b.TranslatePoint(new Point(2, 2), this);
            int ms = glide && mark.Visibility == Visibility.Visible ? 260 : 0;
            if (double.IsNaN(mark.Width)) { mark.Width = 0; mark.Height = 0; }
            Motion.To(at, TranslateTransform.XProperty, p.X, ms); Motion.To(at, TranslateTransform.YProperty, p.Y, ms);
            Motion.To(mark, WidthProperty, b.ActualWidth - 4, ms); Motion.To(mark, HeightProperty, b.ActualHeight - 4, ms);
            mark.Visibility = Visibility.Visible;
        }
    }

    public class Sparks : FrameworkElement
    {
        static readonly DependencyProperty AgeProperty = DependencyProperty.Register("Age", typeof(double), typeof(Sparks),
            new FrameworkPropertyMetadata(1.0, FrameworkPropertyMetadataOptions.AffectsRender));
        Rect box;
        readonly Brush ink;
        public int Count;

        public Sparks(Brush brush) { ink = brush; IsHitTestVisible = false; ClipToBounds = true; }

        public void Burst(FrameworkElement around)
        {
            Count++;
            if (!Motion.Enabled || !around.IsVisible) return;
            box = new Rect(around.TranslatePoint(new Point(0, 0), this), new Size(around.ActualWidth, around.ActualHeight));
            Motion.To(this, AgeProperty, 0, 0);
            Motion.To(this, AgeProperty, 1, 480);
        }

        protected override void OnRender(DrawingContext dc)
        {
            double age = (double)GetValue(AgeProperty);
            if (age >= 1 || box.IsEmpty) return;
            var pen = new Pen(ink, 2) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
            double cx = box.X + box.Width / 2, cy = box.Y + box.Height / 2;
            dc.PushOpacity(Math.Min(1, (1 - age) * 2));
            for (int i = 0; i < 10; i++)
            {
                double a = Math.PI * 2 * (i + 0.5) / 10, dx = Math.Cos(a), dy = Math.Sin(a);
                double edge = Math.Min(box.Width / 2 / Math.Max(1e-6, Math.Abs(dx)), box.Height / 2 / Math.Max(1e-6, Math.Abs(dy)));
                double from = edge + 2 + 9 * age, to = from + 7 * (1 - age);
                dc.DrawLine(pen, new Point(cx + dx * from, cy + dy * from), new Point(cx + dx * to, cy + dy * to));
            }
            dc.Pop();
        }
    }
}
