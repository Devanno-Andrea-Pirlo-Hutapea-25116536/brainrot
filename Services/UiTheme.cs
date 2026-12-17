using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Brainrot.Services
{

    public static class UiTheme
    {

        public static readonly Color AppBg = Color.FromArgb(0xFF, 0xFF, 0xFF);
        public static readonly Color Surface = Color.FromArgb(0xFF, 0xFF, 0xFF);
        public static readonly Color PanelAlt = Color.FromArgb(0xF4, 0xF2, 0xFF);
        public static readonly Color Ink = Color.FromArgb(0x17, 0x12, 0x33);
        public static readonly Color Muted = Color.FromArgb(0x5E, 0x58, 0x90);
        public static readonly Color Line = Color.FromArgb(0xC9, 0xC4, 0xE4);
        public static readonly Color Faint = Color.FromArgb(0xE6, 0xE3, 0xF7);
        public static readonly Color Panel = Surface;
        public static readonly Color Head = PanelAlt;
        public static readonly Color HeadText = Color.FromArgb(0x0E, 0x7C, 0x99);
        public static readonly Color SelectedRow = Color.FromArgb(0xFF, 0xF3, 0xC4);
        public static readonly Color AltRow = Color.FromArgb(0xF9, 0xF8, 0xFF);

        public static readonly Color PrimaryColor = Color.FromArgb(0xFF, 0xD2, 0x3F);
        public static readonly Color AccentHover = Color.FromArgb(0xFF, 0xC7, 0x1D);
        public static readonly Color AccentPressed = Color.FromArgb(0xF0, 0xB4, 0x00);

        public static readonly Color GoldText = Color.FromArgb(0x8F, 0x6A, 0x00);
        public static readonly Color MagentaDeep = Color.FromArgb(0xD8, 0x1B, 0x74);
        public static readonly Color CyanDeep = Color.FromArgb(0x0E, 0x7C, 0x99);
        public static readonly Color Curtain = Color.FromArgb(0x8E, 0x12, 0x30);
        public static readonly Color Success = Color.FromArgb(0x1E, 0x9E, 0x4A);

        public static readonly Color PodiumSilver = Color.FromArgb(0xC9, 0xCF, 0xEA);
        public static readonly Color PodiumBronze = Color.FromArgb(0xE0, 0x9A, 0x5F);
        public static readonly Color PodiumSilverText = Color.FromArgb(0x6A, 0x71, 0x94);
        public static readonly Color PodiumBronzeText = Color.FromArgb(0xA8, 0x64, 0x2A);

        public static readonly Color[] AnswerColors =
        {
            Color.FromArgb(0x2E, 0x5B, 0xFF),
            Color.FromArgb(0xFF, 0x3E, 0xA5),
            Color.FromArgb(0x0E, 0x7C, 0x99),
            Color.FromArgb(0xFF, 0x8A, 0x00),
        };

        public static readonly Color DangerText = Curtain;
        public static readonly Color DangerFill = Color.FromArgb(0xFF, 0x5A, 0x5A);
        public static readonly Color DangerFillHover = Color.FromArgb(0xF0, 0x4E, 0x4E);
        public static readonly Color DangerFillPressed = Color.FromArgb(0xDE, 0x43, 0x43);
        public static readonly Color DangerBorder = Color.FromArgb(0xDF, 0xA9, 0xB8);
        public static readonly Color DangerHoverBg = Color.FromArgb(0xF9, 0xEC, 0xEF);

        public static readonly Color AccentColor = Color.FromArgb(0x29, 0xE6, 0xFF);
        public static readonly Color AccentCyanHover = Color.FromArgb(0x1E, 0xD3, 0xF2);
        public static readonly Color AccentCyanPressed = Color.FromArgb(0x14, 0xBC, 0xDD);

        public static readonly Color SecondaryHover = PanelAlt;

        public static readonly Color SidebarBg = PanelAlt;
        public static readonly Color SidebarText = Ink;
        public static readonly Color SidebarMuted = Muted;
        public static readonly Color SidebarHover = SelectedRow;
        public static readonly Color SidebarPressed = Color.FromArgb(0xFF, 0xE9, 0xA8);

        private static readonly FontFamily _displayEmbedded = AppFonts.GetFamily("Bungee");
        private static readonly FontFamily _bodyEmbedded = AppFonts.GetFamily("Plus Jakarta Sans");

        private static string ResolveFamily(string preferred, string fallback)
        {
            foreach (FontFamily ff in FontFamily.Families)
                if (string.Equals(ff.Name, preferred, StringComparison.OrdinalIgnoreCase))
                    return preferred;
            return fallback;
        }

        public static readonly string DisplayFamily =
            _displayEmbedded != null ? "Bungee" : ResolveFamily("Bungee", "Segoe UI");
        public static readonly string BodyFamily =
            _bodyEmbedded != null ? "Plus Jakarta Sans" : ResolveFamily("Plus Jakarta Sans", "Segoe UI");

        private static readonly Dictionary<string, Font> _fontCache = new Dictionary<string, Font>();

        public static readonly Font BaseFont = BodyFont(10);
        public static readonly Font BoldFont = BodyFont(10, FontStyle.Bold);

        private static Font Cached(string key, Func<Font> create)
        {
            Font font;
            if (!_fontCache.TryGetValue(key, out font))
            {
                font = create();
                _fontCache[key] = font;
            }
            return font;
        }

        public static Font DisplayFont(float size)
        {
            return Cached("D" + size, () =>
                _displayEmbedded != null
                    ? new Font(_displayEmbedded, size, FontStyle.Regular)
                    : DisplayFamily == "Segoe UI"
                        ? new Font(DisplayFamily, size, FontStyle.Bold)
                        : new Font(DisplayFamily, size, FontStyle.Regular));
        }

        public static Font BodyFont(float size)
        {
            return BodyFont(size, FontStyle.Regular);
        }

        public static Font BodyFont(float size, FontStyle style)
        {
            return Cached("B" + size + style, () =>
                _bodyEmbedded != null
                    ? new Font(_bodyEmbedded, size, style)
                    : new Font(BodyFamily, size, style));
        }

        public static string SingleLine(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            return text.Replace("\r\n", " ").Replace("\n", " ").Replace("\r", " ").Trim();
        }

        public static FontFamily BodyFamilyObject
        {
            get { return _bodyEmbedded ?? new FontFamily(BodyFamily); }
        }

        public static void Apply(Form form)
        {
            form.BackColor = AppBg;
            form.Font = BaseFont;
            ApplyTo(form.Controls);

            InputWrap.WrapAll(form);
        }

        private static void ApplyTo(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                NormalizeFont(c);
                if (c is Button btn)
                {
                    if (!"primary".Equals(btn.Tag) && !"accent".Equals(btn.Tag))
                    {
                        if (IsDanger(btn)) Danger(btn);
                        else Secondary(btn);
                    }

                    RoundedCorners.Apply(btn);
                }
                else if (c is DataGridView grid)
                {
                    Grid(grid);
                }
                else if (c is ComboBox cbo)
                {

                    cbo.FlatStyle = FlatStyle.Flat;
                    cbo.BackColor = PanelAlt;
                }
                else if (c is Label lbl)
                {
                    ApplyTitleLabel(lbl);
                }
                if (c.HasChildren) ApplyTo(c.Controls);
            }
        }

        private static void NormalizeFont(Control c)
        {
            Font f = c.Font;
            if (f == null) return;
            string fam = f.FontFamily.Name;
            if (fam == "Segoe UI Semibold")
                c.Font = BodyFont(f.Size, FontStyle.Bold);
            else if (fam == "Segoe UI")
                c.Font = BodyFont(f.Size, f.Style);
        }

        private static void ApplyTitleLabel(Label lbl)
        {
            if (!lbl.Font.Bold) return;
            lbl.Font = DisplayFont(lbl.Font.Size);
            if (lbl.ForeColor == Color.FromArgb(0x33, 0x33, 0x33)
                || lbl.ForeColor == SystemColors.ControlText
                || lbl.ForeColor == Color.Black)
                lbl.ForeColor = Ink;
        }

        public static void Primary(Button btn)
        {
            btn.Tag = "primary";
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = PrimaryColor;
            btn.ForeColor = Ink;
            btn.FlatAppearance.BorderColor = Ink;
            btn.FlatAppearance.BorderSize = 2;
            btn.FlatAppearance.MouseOverBackColor = AccentHover;
            btn.FlatAppearance.MouseDownBackColor = AccentPressed;
            btn.Font = BodyFont(btn.Font.Size, FontStyle.Bold);
            btn.UseVisualStyleBackColor = false;
        }

        public static void Secondary(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = Surface;
            btn.FlatAppearance.BorderColor = Ink;
            btn.FlatAppearance.BorderSize = 2;
            btn.FlatAppearance.MouseOverBackColor = SecondaryHover;
            btn.FlatAppearance.MouseDownBackColor = SelectedRow;
            btn.UseVisualStyleBackColor = false;

            if (btn.ForeColor == SystemColors.ControlText || btn.ForeColor == Color.Black)
                btn.ForeColor = Ink;
        }

        private static bool IsDanger(Button btn)
        {
            string n = btn.Name ?? "";
            return n.IndexOf("Delete", StringComparison.OrdinalIgnoreCase) >= 0
                || n.IndexOf("Hapus", StringComparison.OrdinalIgnoreCase) >= 0
                || n.IndexOf("Kick", StringComparison.OrdinalIgnoreCase) >= 0
                || n.IndexOf("Keluarkan", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static void Danger(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = DangerFill;
            btn.ForeColor = Color.White;
            btn.FlatAppearance.BorderColor = Ink;
            btn.FlatAppearance.BorderSize = 2;
            btn.FlatAppearance.MouseOverBackColor = DangerFillHover;
            btn.FlatAppearance.MouseDownBackColor = DangerFillPressed;
            btn.UseVisualStyleBackColor = false;
        }

        public static void Accent(Button btn)
        {
            btn.Tag = "accent";
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = AccentColor;
            btn.ForeColor = Ink;
            btn.FlatAppearance.BorderColor = Ink;
            btn.FlatAppearance.BorderSize = 2;
            btn.FlatAppearance.MouseOverBackColor = AccentCyanHover;
            btn.FlatAppearance.MouseDownBackColor = AccentCyanPressed;
            btn.Font = BodyFont(btn.Font.Size, FontStyle.Bold);
            btn.UseVisualStyleBackColor = false;
        }

        public static void Grid(DataGridView grid)
        {
            grid.BackgroundColor = Surface;

            grid.BorderStyle = BorderStyle.None;
            RoundedRegion.Apply(grid, 12, Ink, 2);
            grid.GridColor = Line;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Head;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = HeadText;
            grid.ColumnHeadersDefaultCellStyle.Font = BoldFont;

            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Head;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = HeadText;
            grid.RowHeadersDefaultCellStyle.SelectionBackColor = Head;
            grid.RowHeadersDefaultCellStyle.SelectionForeColor = HeadText;
            grid.DefaultCellStyle.BackColor = Surface;
            grid.DefaultCellStyle.ForeColor = Ink;
            grid.AlternatingRowsDefaultCellStyle.BackColor = AltRow;
            grid.DefaultCellStyle.SelectionBackColor = SelectedRow;
            grid.DefaultCellStyle.SelectionForeColor = Ink;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
        }

        public static Panel GroupPanel(int x, int y, int w, int h)
        {
            return new Panel
            {
                Location = new Point(x, y),
                Width = w,
                Height = h,
                BackColor = Panel,
                BorderStyle = BorderStyle.FixedSingle
            };
        }
    }
}
