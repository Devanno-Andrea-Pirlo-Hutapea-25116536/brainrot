using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;

namespace Brainrot.Services
{

    public class BorderedPanel : Panel
    {
        private Color _fillColor = UiTheme.Surface;
        private Color _borderColor = UiTheme.Ink;
        private int _borderWidth = 2;
        private int _cornerRadius = 12;

        public BorderedPanel()
        {
            BorderStyle = BorderStyle.None;
            DoubleBuffered = true;
            BackColor = _fillColor;
        }

        public Color FillColor
        {
            get { return _fillColor; }
            set { _fillColor = value; BackColor = value; Invalidate(); }
        }

        public Color BorderColor
        {
            get { return _borderColor; }
            set { _borderColor = value; Invalidate(); }
        }

        public int BorderWidth
        {
            get { return _borderWidth; }
            set { _borderWidth = Math.Max(1, value); Invalidate(); }
        }

        public int CornerRadius
        {
            get { return _cornerRadius; }
            set { _cornerRadius = Math.Max(0, value); UpdateRegion(); Invalidate(); }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateRegion();
        }

        private void UpdateRegion()
        {
            if (Width <= 1 || Height <= 1) return;
            var old = Region;
            Region = _cornerRadius > 0
                ? new Region(RoundedCorners.Path(new RectangleF(0, 0, Width, Height), _cornerRadius))
                : null;
            old?.Dispose();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using (var brush = new SolidBrush(_fillColor))
                e.Graphics.FillRectangle(brush, ClientRectangle);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width <= 1 || Height <= 1) return;

            using (var pen = new Pen(_borderColor, _borderWidth))
            {
                pen.Alignment = PenAlignment.Inset;
                if (_cornerRadius > 0)
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    float inset = _borderWidth / 2f;
                    using (var path = RoundedCorners.Path(
                        new RectangleF(inset, inset, Width - 1 - _borderWidth, Height - 1 - _borderWidth),
                        Math.Max(1, _cornerRadius - _borderWidth / 2)))
                        e.Graphics.DrawPath(pen, path);
                }
                else
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
                }
            }
        }
    }

    public class MarqueeStrip : Control
    {
        private int _dotCount = 9;
        private int _dotSize = 9;

        public MarqueeStrip()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Height = 14;
        }

        public int DotCount
        {
            get { return _dotCount; }
            set { _dotCount = Math.Max(1, value); Invalidate(); }
        }

        public int DotSize
        {
            get { return _dotSize; }
            set { _dotSize = Math.Max(2, value); Invalidate(); }
        }

        public Color DotColor { get; set; } = UiTheme.PrimaryColor;
        public Color RingColor { get; set; } = UiTheme.Ink;
        public float RingWidth { get; set; } = 1.5f;

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width <= 0 || Height <= 0) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            int n = _dotCount;

            float scale = Height / 14f;
            int d = Math.Min(Height, Math.Max(2, (int)Math.Round(_dotSize * scale)));
            float y = (Height - d) / 2f;
            using (var fill = new SolidBrush(DotColor))
            using (var ring = new Pen(RingColor, RingWidth))
            {
                for (int i = 0; i < n; i++)
                {

                    float x = n == 1 ? (Width - d) / 2f
                        : i * (Width - d) / (float)(n - 1);
                    var rect = new RectangleF(x, y, d, d);
                    e.Graphics.FillEllipse(fill, rect);
                    e.Graphics.DrawEllipse(ring, rect);
                }
            }
        }
    }

    public class SegmentedProgress : Control
    {
        private int _segmentCount = 24;
        private int _filledCount;
        private int _currentIndex = -1;
        private float _fraction;

        public SegmentedProgress()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Height = 16;
        }

        public int SegmentCount
        {
            get { return _segmentCount; }
            set
            {
                _segmentCount = Math.Max(1, value);
                if (_filledCount > _segmentCount) _filledCount = _segmentCount;
                Invalidate();
            }
        }

        public int FilledCount
        {
            get { return _filledCount; }
            set
            {
                _filledCount = Math.Max(0, Math.Min(_segmentCount, value));
                _fraction = _segmentCount > 0 ? _filledCount / (float)_segmentCount : 0f;
                Invalidate();
            }
        }

        public int CurrentIndex
        {
            get { return _currentIndex; }
            set { _currentIndex = value; Invalidate(); }
        }

        public float Fraction
        {
            get { return _fraction; }
            set
            {
                _fraction = Math.Max(0f, Math.Min(1f, value));
                _filledCount = (int)Math.Round(_fraction * _segmentCount);
                _currentIndex = -1;
                Invalidate();
            }
        }

        public Color FilledColor { get; set; } = UiTheme.PrimaryColor;
        public Color CurrentColor { get; set; } = UiTheme.PrimaryColor;
        public Color EmptyColor { get; set; } = UiTheme.Faint;
        public Color SegmentBorderColor { get; set; } = UiTheme.Ink;

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width <= 0 || Height <= 0) return;
            int n = _segmentCount;
            const float gap = 3f;
            float segW = (Width - 2 - gap * (n - 1)) / n;
            if (segW < 1f) segW = 1f;
            using (var fillBrush = new SolidBrush(FilledColor))
            using (var currentBrush = new SolidBrush(CurrentColor))
            using (var emptyBrush = new SolidBrush(EmptyColor))
            using (var border = new Pen(SegmentBorderColor, 1f))
            {
                for (int i = 0; i < n; i++)
                {
                    float x = 1 + i * (segW + gap);
                    Brush b = i == _currentIndex ? currentBrush
                        : i < _filledCount ? fillBrush
                        : emptyBrush;
                    e.Graphics.FillRectangle(b, x, 1, segW, Height - 2);
                    e.Graphics.DrawRectangle(border, x, 1, segW, Height - 2);
                }
            }
        }
    }

    public static class RoundedCorners
    {

        private static readonly ConditionalWeakTable<Button, object> _hooked
            = new ConditionalWeakTable<Button, object>();

        public const int ShadowOffset = 5;

        public static void Apply(Button btn)
        {
            if (btn == null) return;
            UpdateRegion(btn);
            if (_hooked.TryGetValue(btn, out _)) return;
            _hooked.Add(btn, new object());
            btn.SizeChanged += (s, e) => UpdateRegion(btn);
            btn.Paint += PaintFace;
            btn.MouseEnter += (s, e) => btn.Invalidate();
            btn.MouseLeave += (s, e) => btn.Invalidate();
            btn.MouseDown += (s, e) => btn.Invalidate();
            btn.MouseUp += (s, e) => btn.Invalidate();
        }

        public static int RadiusFor(int height)
        {
            int r = height / 4;
            if (r < 8) r = 8;
            if (r > 12) r = 12;
            return r;
        }

        public static GraphicsPath Path(RectangleF rect, float radius)
        {
            var path = new GraphicsPath();
            float d = Math.Min(radius * 2, Math.Min(rect.Width, rect.Height));
            if (d <= 0) { path.AddRectangle(rect); return path; }
            float x = rect.X, y = rect.Y, w = rect.Width, h = rect.Height;
            path.AddArc(x, y, d, d, 180, 90);
            path.AddArc(x + w - d, y, d, d, 270, 90);
            path.AddArc(x + w - d, y + h - d, d, d, 0, 90);
            path.AddArc(x, y + h - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static void UpdateRegion(Button btn)
        {
            if (btn.Width <= 1 || btn.Height <= 1) return;
            var old = btn.Region;
            using (var path = Path(new RectangleF(0, 0, btn.Width, btn.Height), RadiusFor(btn.Height)))
                btn.Region = new Region(path);
            old?.Dispose();
        }

        private static Color FaceColor(Button btn)
        {
            if (!btn.Enabled) return btn.BackColor;
            Point mouse = btn.PointToClient(Control.MousePosition);
            bool over = btn.ClientRectangle.Contains(mouse);
            if (!over) return btn.BackColor;
            if (Control.MouseButtons == MouseButtons.Left
                && btn.FlatAppearance.MouseDownBackColor != Color.Empty)
                return btn.FlatAppearance.MouseDownBackColor;
            if (btn.FlatAppearance.MouseOverBackColor != Color.Empty)
                return btn.FlatAppearance.MouseOverBackColor;
            return btn.BackColor;
        }

        private static void PaintFace(object sender, PaintEventArgs e)
        {
            if (!(sender is Button btn)) return;
            int W = btn.Width, H = btn.Height;
            if (W <= 4 || H <= 4) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int r = RadiusFor(H);
            int so = (W > 24 && H > 24) ? ShadowOffset : 0;

            if (so > 0)
            {
                using (var path = Path(new RectangleF(so, so, W - so, H - so), r))
                using (var brush = new SolidBrush(UiTheme.Ink))
                    g.FillPath(brush, path);
            }

            var face = new RectangleF(0, 0, W - so, H - so);
            using (var path = Path(face, r))
            using (var brush = new SolidBrush(FaceColor(btn)))
                g.FillPath(brush, path);

            int bw = btn.FlatAppearance.BorderSize;
            if (bw > 0)
            {
                float inset = bw / 2f;
                using (var path = Path(new RectangleF(inset, inset, face.Width - bw, face.Height - bw),
                    Math.Max(1, r - bw / 2)))
                using (var pen = new Pen(btn.FlatAppearance.BorderColor, bw))
                    g.DrawPath(pen, path);
            }

            if (btn.Image != null)
            {
                int ix = (int)((face.Width - btn.Image.Width) / 2);
                int iy = (int)((face.Height - btn.Image.Height) / 2);
                g.DrawImage(btn.Image, ix, iy);
            }
            if (!string.IsNullOrEmpty(btn.Text))
            {
                var textRect = Rectangle.Round(face);
                textRect.X += btn.Padding.Left; textRect.Width -= btn.Padding.Left + btn.Padding.Right;
                textRect.Y += btn.Padding.Top; textRect.Height -= btn.Padding.Top + btn.Padding.Bottom;
                TextFormatFlags flags = TextFormatFlags.WordBreak
                    | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
                switch (btn.TextAlign)
                {
                    case ContentAlignment.TopLeft: flags |= TextFormatFlags.Left | TextFormatFlags.Top; break;
                    case ContentAlignment.TopCenter: flags |= TextFormatFlags.HorizontalCenter | TextFormatFlags.Top; break;
                    case ContentAlignment.TopRight: flags |= TextFormatFlags.Right | TextFormatFlags.Top; break;
                    case ContentAlignment.MiddleLeft: flags |= TextFormatFlags.Left | TextFormatFlags.VerticalCenter; break;
                    case ContentAlignment.MiddleRight: flags |= TextFormatFlags.Right | TextFormatFlags.VerticalCenter; break;
                    case ContentAlignment.BottomLeft: flags |= TextFormatFlags.Left | TextFormatFlags.Bottom; break;
                    case ContentAlignment.BottomCenter: flags |= TextFormatFlags.HorizontalCenter | TextFormatFlags.Bottom; break;
                    case ContentAlignment.BottomRight: flags |= TextFormatFlags.Right | TextFormatFlags.Bottom; break;
                    default: flags |= TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter; break;
                }
                Color fore = btn.Enabled ? btn.ForeColor : SystemColors.GrayText;
                TextRenderer.DrawText(g, btn.Text, btn.Font, textRect, fore, flags);
            }
        }
    }

    public static class RoundedRegion
    {
        private class Params { public int Radius; public Color BorderColor; public int BorderWidth; }
        private static readonly ConditionalWeakTable<Control, Params> _map
            = new ConditionalWeakTable<Control, Params>();

        public static void Apply(Control c, int radius, Color borderColor, int borderWidth)
        {
            if (c == null) return;
            if (_map.TryGetValue(c, out var p))
            {
                p.Radius = radius; p.BorderColor = borderColor; p.BorderWidth = borderWidth;
                Update(c, p); c.Invalidate(); return;
            }
            p = new Params { Radius = radius, BorderColor = borderColor, BorderWidth = borderWidth };
            _map.Add(c, p);
            Update(c, p);
            c.SizeChanged += (s, e) => { if (_map.TryGetValue(c, out var q)) Update(c, q); };
            c.Paint += (s, e) =>
            {
                if (!_map.TryGetValue(c, out var q) || q.BorderWidth <= 0) return;
                if (c.Width <= 2 || c.Height <= 2) return;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                float inset = q.BorderWidth / 2f;
                using (var path = RoundedCorners.Path(
                    new RectangleF(inset, inset, c.Width - 1 - q.BorderWidth, c.Height - 1 - q.BorderWidth),
                    Math.Max(1, q.Radius - q.BorderWidth / 2)))
                using (var pen = new Pen(q.BorderColor, q.BorderWidth))
                    e.Graphics.DrawPath(pen, path);
            };
        }

        private static void Update(Control c, Params p)
        {
            if (c.Width <= 1 || c.Height <= 1) return;
            var old = c.Region;
            using (var path = RoundedCorners.Path(new RectangleF(0, 0, c.Width, c.Height), p.Radius))
                c.Region = new Region(path);
            old?.Dispose();
        }
    }

    public class PixelStar : Control
    {
        private static readonly string[] Map =
        {
            "....X....",
            "....X....",
            "....X....",
            ".XXXXXXX.",
            "XXXXXXXXX",
            "..XXXXX..",
            "..XX.XX..",
            ".X.....X.",
            "XX.....XX"
        };

        public PixelStar()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Size = new Size(36, 36);
        }

        public Color PixelColor { get; set; } = UiTheme.PrimaryColor;

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            float cell = Math.Min(Width / 9f, Height / 9f);
            if (cell < 1f) return;
            float ox = (Width - cell * 9) / 2f, oy = (Height - cell * 9) / 2f;
            using (var brush = new SolidBrush(PixelColor))
            {
                for (int row = 0; row < 9; row++)
                    for (int col = 0; col < 9; col++)
                        if (Map[row][col] == 'X')
                            e.Graphics.FillRectangle(brush, ox + col * cell, oy + row * cell, cell + 0.5f, cell + 0.5f);
            }
        }
    }

    public class CoinIcon : Control
    {
        public CoinIcon()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Size = new Size(30, 30);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width <= 4 || Height <= 4) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float r = Math.Min(Width, Height) * 0.35f;
            using (var path = RoundedCorners.Path(new RectangleF(1, 1, Width - 3, Height - 3), r))
            using (var fill = new SolidBrush(UiTheme.PrimaryColor))
            using (var pen = new Pen(UiTheme.Ink, 2f))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }

            float bw = Math.Max(3f, Width * 0.2f);
            using (var brush = new SolidBrush(UiTheme.GoldText))
                g.FillRectangle(brush, (Width - bw) / 2f, Height * 0.22f, bw, Height * 0.56f);

            float sw = Math.Max(3f, Width * 0.16f);
            using (var brush = new SolidBrush(UiTheme.SelectedRow))
                g.FillRectangle(brush, Width * 0.16f, Height * 0.15f, sw, sw);
        }
    }

    public static class InputWrap
    {

        public static bool SuspendSync;

        private class State
        {
            public BorderedPanel Panel;
            public bool Syncing;
        }

        private static readonly ConditionalWeakTable<TextBoxBase, State> _states
            = new ConditionalWeakTable<TextBoxBase, State>();
        private static readonly ConditionalWeakTable<Control, object> _wrappers
            = new ConditionalWeakTable<Control, object>();

        public static void WrapAll(Control root)
        {
            var list = new List<TextBoxBase>();
            Collect(root, list);
            foreach (var tb in list) Wrap(tb);
        }

        private static void Collect(Control parent, List<TextBoxBase> list)
        {
            // Textbox internal NumericUpDown/UpDownBase JANGAN dibungkus:
            // membungkusnya merusak isian angka (tidak bisa diketik/diklik).
            if (parent is UpDownBase) return;
            foreach (Control c in parent.Controls)
            {

                if (c is TextBoxBase tb && !_wrappers.TryGetValue(c, out _)
                    && (tb is TextBox || (tb is RichTextBox && !tb.ReadOnly)))
                    list.Add(tb);
                if (c.HasChildren) Collect(c, list);
            }
        }

        public static void Wrap(TextBoxBase tb)
        {
            if (tb == null || tb.Parent == null) return;
            if (_states.TryGetValue(tb, out _)) return;
            if (_wrappers.TryGetValue(tb.Parent, out _)) return;
            Control parent = tb.Parent;
            int idx = parent.Controls.IndexOf(tb);
            var st = new State();
            var panel = new BorderedPanel
            {
                FillColor = UiTheme.PanelAlt,
                BorderColor = UiTheme.Ink,
                BorderWidth = 2,
                CornerRadius = 10,
                Bounds = tb.Bounds,
                Anchor = tb.Anchor,
                Dock = tb.Dock,
                TabIndex = tb.TabIndex,
                Name = tb.Name + "Wrap"
            };
            st.Panel = panel;
            _states.Add(tb, st);
            _wrappers.Add(panel, new object());
            parent.Controls.Remove(tb);
            parent.Controls.Add(panel);
            if (idx >= 0) parent.Controls.SetChildIndex(panel, idx);
            tb.Anchor = AnchorStyles.None;
            tb.Dock = DockStyle.None;
            panel.Controls.Add(tb);
            tb.BorderStyle = BorderStyle.None;
            tb.BackColor = UiTheme.PanelAlt;
            LayoutInner(tb, st);
            panel.Resize += (s, e) => LayoutInner(tb, st);
            tb.LocationChanged += (s, e) =>
            {
                if (st.Syncing || SuspendSync) return;
                st.Syncing = true;
                panel.Location = tb.Location;
                st.Syncing = false;
                LayoutInner(tb, st);
            };
            tb.SizeChanged += (s, e) =>
            {
                if (st.Syncing || SuspendSync) return;
                st.Syncing = true;
                panel.Size = tb.Size;
                st.Syncing = false;
                LayoutInner(tb, st);
            };
            tb.VisibleChanged += (s, e) => { panel.Visible = tb.Visible; };
            panel.Visible = tb.Visible;
        }

        private static void LayoutInner(TextBoxBase tb, State st)
        {
            if (st.Syncing) return;
            st.Syncing = true;
            int w = st.Panel.ClientSize.Width, h = st.Panel.ClientSize.Height;
            if (w > 24 && h > 10)
            {
                bool multiline = tb is RichTextBox || (tb is TextBox t && t.Multiline);
                tb.Bounds = multiline
                    ? new Rectangle(10, 6, w - 20, h - 12)
                    : new Rectangle(10, 2, w - 20, h - 4);
            }
            st.Syncing = false;
        }
    }

    public static class Spotlights
    {
        private static readonly ConditionalWeakTable<Form, object> _attached
            = new ConditionalWeakTable<Form, object>();

        public static void Attach(Form form)
        {
            if (form == null) return;
            if (_attached.TryGetValue(form, out _)) return;
            _attached.Add(form, new object());
            form.Paint += (s, e) => Draw(e.Graphics, form.ClientSize);
            form.Resize += (s, e) => form.Invalidate();
        }

        public static void Draw(Graphics g, Size size)
        {
            if (size.Width <= 0 || size.Height <= 0) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color gold = UiTheme.PrimaryColor;

            using (var b = new SolidBrush(Color.FromArgb(31, gold)))
                g.FillPolygon(b, Cone(size,
                    0.406f, 0.594f,
                    0.211f, 0.789f,
                    0.80f));
            using (var b = new SolidBrush(Color.FromArgb(26, gold)))
                g.FillPolygon(b, Cone(size,
                    0.141f, 0.328f,
                    0.047f, 0.547f,
                    0.80f));
        }

        private static PointF[] Cone(Size size, float topFrom, float topTo,
            float bottomFrom, float bottomTo, float bottomY)
        {
            float w = size.Width, h = size.Height;
            return new[]
            {
                new PointF(topFrom * w, 0),
                new PointF(topTo * w, 0),
                new PointF(bottomTo * w, bottomY * h),
                new PointF(bottomFrom * w, bottomY * h)
            };
        }
    }

    public static class StageLayout
    {

        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Form, List<Action>> _relayouts
            = new System.Runtime.CompilerServices.ConditionalWeakTable<Form, List<Action>>();

        public static void HookRelayout(Form form, Action layout)
        {
            if (form == null || layout == null) return;
            List<Action> list = _relayouts.GetOrCreateValue(form);
            list.Add(layout);
            form.Load += (s, e) => layout();
            form.Resize += (s, e) => layout();
            form.VisibleChanged += (s, e) => { if (form.Visible) layout(); };
        }

        public static void Relayout(Form form)
        {
            if (form == null) return;
            if (_relayouts.TryGetValue(form, out var list))
                foreach (var layout in list.ToArray()) layout();
        }

        public static int S(float designPx, float factor)
        {
            return (int)Math.Round(designPx * factor);
        }

        public static Label ScreenTitle(Control parent, string text, int x, int y)
        {
            var lbl = new Label
            {
                AutoSize = true,
                Location = new Point(x, y),
                Font = UiTheme.DisplayFont(16F),
                ForeColor = UiTheme.GoldText,
                Text = text
            };
            parent.Controls.Add(lbl);
            return lbl;
        }

        public static MarqueeStrip Marquee(Control parent, int x, int y, int width, int dotCount)
        {
            var strip = new MarqueeStrip
            {
                Location = new Point(x, y),
                Width = width,
                DotCount = dotCount
            };
            parent.Controls.Add(strip);
            return strip;
        }

        public static BorderedPanel ReplacePanel(Panel old, Color fill, Color border, int borderWidth)
        {
            var bp = new BorderedPanel
            {
                Name = old.Name,
                Bounds = old.Bounds,
                Anchor = old.Anchor,
                Dock = old.Dock,
                TabIndex = old.TabIndex,
                FillColor = fill,
                BorderColor = border,
                BorderWidth = borderWidth
            };
            var children = new List<Control>();
            foreach (Control c in old.Controls) children.Add(c);
            foreach (Control c in children)
            {
                old.Controls.Remove(c);
                bp.Controls.Add(c);
            }
            Control parent = old.Parent;
            if (parent != null)
            {
                int idx = parent.Controls.IndexOf(old);
                parent.Controls.Remove(old);
                parent.Controls.Add(bp);
                if (idx >= 0) parent.Controls.SetChildIndex(bp, idx);
            }
            old.Dispose();
            return bp;
        }
    }
}