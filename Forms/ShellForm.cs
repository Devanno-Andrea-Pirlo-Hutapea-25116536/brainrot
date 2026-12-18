using Brainrot.Services;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Brainrot.Forms
{
    public partial class ShellForm : Form
    {
        private System.Windows.Forms.Timer _resizeDebounce;
        private double _shellFactor = 1.0;
        private double _lastSidebarFactor = -1;
        private Panel _sidebarDivider;
        //private Label _lblAppLive;
        //private Label _lblAppSubtitle;

        public static ShellForm Current { get; private set; }
        private readonly List<Form> _stack = new List<Form>();
        private bool _shellDrivenClose;
        private bool _appClosing;
        public AppRole Role { get; private set; } = AppRole.None;
        public bool HostAuthenticated {  get; set; }

        public ShellForm()
        {
            InitializeComponent();
             _sidebar.BackColor = UiTheme.SidebarBg;

            Current = this;

            _lblAppTitle.Font = UiTheme.DisplayFont(15F);
            foreach (var b in new[] { _btnNavSettings, _btnNavExit })
            {
                b.Font = UiTheme.DisplayFont(11F);

                b.Left = 28;
                b.Width = 186;
                b.Height = 46;
                b.BackColor = UiTheme.Surface;
                b.ForeColor = UiTheme.SidebarText;
                b.FlatAppearance.BorderColor = UiTheme.Ink;
                b.FlatAppearance.BorderSize = 3;
                b.FlatAppearance.MouseOverBackColor = UiTheme.SidebarHover;
                b.FlatAppearance.MouseDownBackColor = UiTheme.SidebarPressed;
                FitButtonText(b, b.Width - b.Padding.Left - b.Padding.Right - 2);

                RoundedCorners.Apply(b);
            }
            _btnBack.Font = UiTheme.DisplayFont(11F);
            _btnBack.Bounds = new Rectangle(28, 14, 186, 46);
            _btnBack.BackColor = UiTheme.Surface;
            _btnBack.ForeColor = UiTheme.SidebarText;
            _btnBack.FlatAppearance.BorderColor = UiTheme.Ink;
            _btnBack.FlatAppearance.BorderSize = 3;
            _btnBack.FlatAppearance.MouseOverBackColor = UiTheme.SidebarHover;
            _btnBack.FlatAppearance.MouseDownBackColor = UiTheme.SidebarPressed;
            RoundedCorners.Apply(_btnBack);
            _lblAppTitle.Location = new Point(16, 72);
            _lblAppTitle.Size = new Size(198, 32);
            _lblAppTitle.ForeColor = UiTheme.GoldText;
            FitAppTitle();
            //_lblAppLive = new Label
            //{
            //    Text = "LIVE",
            //    ForeColor = UiTheme.AccentColor,
            //    BackColor = Color.Transparent,
            //    AutoEllipsis = false
            //};
            //_sidebar.Controls.Add(_lblAppLive);
            //_lblAppSubtitle = new Label
            //{
            //    Text = "Quiz Live Interaktif",
            //    ForeColor = UiTheme.Muted,
            //    BackColor = Color.Transparent,
            //    AutoEllipsis = false
            //};
            //_sidebar.Controls.Add(_lblAppSubtitle);
            AddCurtainStrips();

            _sidebarDivider = new Panel
            {
                Dock = DockStyle.Right,
                Width = 3,
                BackColor = UiTheme.PrimaryColor
            };
            _sidebar.Controls.Add(_sidebarDivider);

            ComputeShellFactor();
            LayoutSidebar();
            _resizeDebounce = new System.Windows.Forms.Timer { Interval = 180 };
            _resizeDebounce.Tick += (s, e) => { _resizeDebounce.Stop(); ShellDynamicPass(); };
            Resize += (s, e) => { _resizeDebounce.Stop(); _resizeDebounce.Start(); };
            Shown += (s, e) => ShellDynamicPass();
            RefreshSidebar();
        }

        private void FitAppTitle()
        {
            _lblAppTitle.AutoEllipsis = false;
            float size = 15F;
            while (size > 10F)
            {
                Font probe = UiTheme.DisplayFont(size);
                int w = TextRenderer.MeasureText(_lblAppTitle.Text, probe,
                    new Size(int.MaxValue, int.MaxValue),
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPadding).Width;
                if (w <= _lblAppTitle.Width - 8)
                {
                    _lblAppTitle.Font = probe;
                    break;
                }
                
                size -= 0.5F;
            }
            if (size <= 10F) _lblAppTitle.Font = UiTheme.DisplayFont(10F);
            int h = (int)Math.Ceiling(_lblAppTitle.Font.Height * 1.5);
            _lblAppTitle.Size = new Size(_lblAppTitle.Width, h);
        }

        private static void FitButtonText(Button btn, int availWidth)
        {
            if (btn == null || string.IsNullOrEmpty(btn.Text) || availWidth <= 0) return;
            float size = btn.Font.Size;
            while (size > 6.5F)
            {
                int w = TextRenderer.MeasureText(btn.Text, btn.Font,
                    new Size(int.MaxValue, int.MaxValue),
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPadding).Width;
                if (w <= availWidth) return;
                float next = size - 0.5F;

                btn.Font = UiTheme.DisplayFont(next);

                size = next;
            }
        }

        private void AddCurtainStrips()
        {
            var top = new Panel { Dock = DockStyle.Top, Height = 7, BackColor = UiTheme.Curtain };
            top.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 2, BackColor = UiTheme.PrimaryColor });
            var bottom = new Panel { Dock = DockStyle.Bottom, Height = 7, BackColor = UiTheme.Curtain };
            bottom.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 2, BackColor = UiTheme.PrimaryColor });
            Controls.Add(top);
            Controls.Add(bottom);
        }

        private Form ActiveScreen
        {
            get { return _stack.Count > 0 ? _stack[_stack.Count - 1] : null; }
        }

        private int SessionBaseIndex
        {
            get { return _stack.Count > 0 && _stack[0] is RoleSelectForm ? 1 : 0; }
        }
        private void ShellForm_Load(object sender, EventArgs e)
        {
            if (DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            if (_stack.Count == 0) Navigate(new RoleSelectForm());
        }

        private void ShellForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _appClosing = true;
            LanServer.Stop();
        }

        public void Navigate(Form screen)
        {
            if (screen == null) return;
            Form activate = ActiveScreen;
            if (activate != null) activate.Hide();
            // TANPA UiScale untuk semua layar (perbaikan 2026-12-10):
            // penskalaan AutoScale mengacak posisi kontrol. Jendela
            // fullscreen/maximized, tapi semua LayoutStage fluid dari
            // ClientSize aktual pada faktor 1.0 (grid/panel melebar
            // mengikuti jendela, panel kartu tetap di tengah), dan
            // sidebar diskalakan ComputeShellFactor - jadi tetap rapi.

            screen.TopLevel = false;
            screen.FormBorderStyle = FormBorderStyle.None;
            screen.WindowState = FormWindowState.Normal;
            screen.MinimumSize = Size.Empty;
            screen.FormClosed += EmbeddedScreen_FormClosed;

            _panelContent.Controls.Add(screen);
            screen.Show();

            if (screen is JoinPlayerForm join) join.CenterContentPanel();
            else if (screen is RoleSelectForm role) role.CenterContentPanel();
            else if (screen is LoginHostForm login) login.CenterContentPanel();

            screen.Dock = DockStyle.Fill;
            _stack.Add(screen);
            RefreshSidebar();
        }

        public void GoBack()
        {
            if (_stack.Count <= SessionBaseIndex + 1) return;
            PopTop();
            ShowTopWithRefresh();
        }

        public void NavigateRoot(Form screen)
        {
            while (_stack.Count > SessionBaseIndex + 1) PopTop();
            if (screen != null) Navigate(screen);
            else ShowTopWithRefresh();
        }

        public void SetRole(AppRole role)
        {
            Role = role;
            RefreshSidebar();
        }

        private void ApplySidebar()
        {
            bool hideSidebar = ActiveScreen is PlayerGameForm;
            _sidebar.Visible = !hideSidebar;
            if (_sidebarDivider != null) _sidebarDivider.Visible = !hideSidebar;
            _btnNavSettings.Visible = ActiveScreen is HostDashboardForm
                || ActiveScreen is JoinPlayerForm;
            _btnNavExit.Visible = ActiveScreen is HostDashboardForm;
            PositionSidebarButtons();
            StyleNavButtons();
        }

        private void PositionSidebarButtons()
        {
            float f = (float)_shellFactor;
            int S(float v) => StageLayout.S(v, f);
            int sidebarH = _sidebar.ClientSize.Height;
            if (sidebarH <= 0) sidebarH = S(650);

            _pnlActions.Location = new Point(0, S(170));
            if (Role == AppRole.Player)
            {
                _btnBack.Bounds = new Rectangle(S(28), sidebarH - S(104), S(186), S(46));
                _btnNavSettings.Left = S(28);
                _btnNavSettings.Width = S(186);
                _btnNavSettings.Height = S(46);
                _btnNavSettings.Top = _btnBack.Top - S(58);
            }
            else
            {
                _btnBack.Bounds = new Rectangle(S(28), sidebarH - S(104), S(186), S(46));
                int settingsTop = S(178);
                if (_pnlActions.Visible && _pnlActions.Height > 0)
                    settingsTop = _pnlActions.Top + _pnlActions.Height + S(12);
                _btnNavSettings.Left = S(28);
                _btnNavSettings.Width = S(186);
                _btnNavSettings.Height = S(46);
                _btnNavSettings.Top = settingsTop;
                _btnNavExit.Left = S(28);
                _btnNavExit.Width = S(186);
                _btnNavExit.Height = S(46);
                _btnNavExit.Top = sidebarH - S(104);
            }
            if (ActiveScreen is AiSettingsForm)
                _pnlActions.Location = new Point(0, sidebarH - S(162));
        }

        private void StyleNavButtons()
        {
            _btnNavSettings.BackColor = UiTheme.AccentColor;
            _btnNavExit.BackColor = UiTheme.Surface;
        }

        private void RefreshSidebar()
        {
            if (ActiveScreen is ISidebarActionsProvider provider)
            {
                BuildSidebarActions(provider);
                _pnlActions.Visible = true;
            }
            else
            {
                _pnlActions.Visible = false;
                ClearSidebarActions();
            }
            ApplySidebar();
            UpdateBackButton();
        }

        public void RefreshSidebarActions()
        {
            RefreshSidebar();
        }

        private void BuildSidebarActions(ISidebarActionsProvider provider)
        {
            ClearSidebarActions();
            var actions = provider.GetSidebarActions();
            if (actions == null) return;
            int y = 0;
            foreach (SidebarAction action in actions)
            {
                Color fill;
                Color fore;
                if (!action.Enabled)
                {
                    fill = UiTheme.Faint;
                    fore = UiTheme.SidebarMuted;
                }
                else
                {
                    switch (action.Kind)
                    {
                        case SidebarActionKind.Primary: fill = UiTheme.PrimaryColor; fore = UiTheme.SidebarText; break;
                        case SidebarActionKind.Accent: fill = UiTheme.AccentColor; fore = UiTheme.SidebarText; break;
                        case SidebarActionKind.Danger: fill = UiTheme.DangerFill; fore = Color.White; break;
                        default: fill = UiTheme.Surface; fore = UiTheme.SidebarText; break;
                    }
                }

                float sf = (float)_shellFactor;

                var btn = new Button
                {
                    Text = action.Text,
                    Tag = action,
                    Enabled = action.Enabled,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = fill,
                    ForeColor = fore,
                    Font = UiTheme.DisplayFont(11F * sf),
                    Padding = new Padding(0),
                    TextAlign = ContentAlignment.MiddleCenter,
                    UseVisualStyleBackColor = false,
                    Location = new Point(StageLayout.S(28, sf), y),
                    Size = new Size(StageLayout.S(186, sf), StageLayout.S(46, sf)),
                    Anchor = AnchorStyles.Top | AnchorStyles.Left,
                    TabIndex = y / Math.Max(1, StageLayout.S(58, sf))
                };

                btn.FlatAppearance.BorderColor = UiTheme.Ink;
                btn.FlatAppearance.BorderSize = 3;
                RoundedCorners.Apply(btn);

                btn.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(fill, 0.14f);
                btn.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(fill, 0.24f);

                FitButtonText(btn, btn.Width - btn.Padding.Left - btn.Padding.Right - 2);
                btn.Click += SidebarActionButton_Click;
                _pnlActions.Controls.Add(btn);
                y += StageLayout.S(58, (float)_shellFactor);
            }
            _pnlActions.Height = y;
        }

        private void ClearSidebarActions()
        {
            while(_pnlActions.Controls.Count > 0)
            {
                Control c = _pnlActions.Controls[0];
                _pnlActions.Controls.RemoveAt(0);
                c.Dispose();
            }
        }

        private void SidebarActionButton_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is SidebarAction action)
                action.Invoke?.Invoke();
        }

        public void ResetToRoleSelect()
        {
            // Logout / kembali ke Pilih Peran: server lokal berhenti,
            // token player dicabut.
            LanServer.Stop();
            LanClient.ClearSession();
            while (_stack.Count > SessionBaseIndex) PopTop();
            Role = AppRole.None;
            HostAuthenticated = false;
            ShowTopWithRefresh();
        }

        private void PopTop()
        {
            Form top = ActiveScreen;
            if (top == null) return;
            _stack.RemoveAt(_stack.Count - 1);
            _shellDrivenClose = true;
            try { top.Close(); }
            finally { _shellDrivenClose = false; }
        }

        private void ShowTopWithRefresh()
        {
            Form top = ActiveScreen;
            if (top != null)
            {
                top.Show();
                ApplyDynamicTo(top);
                if (top is INavigationAware aware) aware.OnNavigatedBack();
            }
            RefreshSidebar();
        }

        private void ComputeShellFactor()
        {
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0) return;
            double f = Math.Min(ClientSize.Width / 1280.0, ClientSize.Height / 800.0);
            _shellFactor = Math.Max(0.65, Math.Min(1.8, f));
        }

        private void LayoutSidebar()
        {
            float f = (float)_shellFactor;
            int S(float v) => StageLayout.S(v, f);
            _sidebar.Width = S(230);
            if (_sidebarDivider != null) { _sidebarDivider.Width = Math.Max(2, S(3)); _sidebarDivider.BringToFront(); }
            _btnBack.Bounds = new Rectangle(S(28), S(14), S(186), S(46));
            _btnBack.Font = UiTheme.DisplayFont(11F * f);
            bool fullBrand = !_btnBack.Visible;
            int brandTop = S(28);
            _lblAppTitle.Location = new Point(S(16), brandTop);
            _lblAppTitle.Width = S(198);
            //FitAppTitle();
            //if (_lblAppLive != null)
            //{
            //    _lblAppLive.Visible = false;
            //    _lblAppLive.Font = UiTheme.DisplayFont(11F * f);
            //    _lblAppLive.Location = new Point(S(16), brandTop + _lblAppTitle.Height + S(2));
            //    _lblAppLive.Size = new Size(S(198), (int)Math.Ceiling(_lblAppLive.Font.Height * 1.4));
            //    if (_lblAppSubtitle != null)
            //    {
            //        _lblAppSubtitle.Visible = false;
            //        _lblAppSubtitle.Font = UiTheme.BodyFont(8.5F * f);
            //        _lblAppSubtitle.Location = new Point(S(16), _lblAppLive.Bottom + S(2));
            //        _lblAppSubtitle.Size = new Size(S(198), S(18));
            //    }
            //}

            foreach (var b in new[] {_btnNavSettings, _btnNavExit})
            {
                b.Left = S(28);
                b.Width = S(186);
                b.Height = S(46);
                b.Font = UiTheme.DisplayFont(11F * f);
                FitButtonText(b, b.Width - b.Padding.Left - b.Padding.Right - 2);
            }

            int sidebarH = _sidebar.ClientSize.Height;
            _pnlActions.Location = new Point(0, S(170));
            _pnlActions.Width = _sidebar.Width - Math.Max(2, S(3));
            PositionSidebarButtons();
        }

        private void ShellDynamicPass()
        {
            ComputeShellFactor();
            LayoutSidebar();
            if (Math.Abs(_shellFactor - _lastSidebarFactor) > 0.02)
            {
                _lastSidebarFactor = _shellFactor;
                RefreshSidebar();
            }
            ApplyDynamicTo(ActiveScreen);
        }

        private void ApplyDynamicTo(Form screen)
        {
            if (screen == null || screen is PlayerGameForm) return;
            StageLayout.Relayout(screen);
            if (screen is JoinPlayerForm join) join.CenterContentPanel();
            else if (screen is RoleSelectForm role) role.CenterContentPanel();
            else if (screen is LoginHostForm login) login.CenterContentPanel();
        }

        private void EmbeddedScreen_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_shellDrivenClose || _appClosing) return;
            var form = (Form)sender;
            bool wasTop = ReferenceEquals(form, ActiveScreen);
            if (!_stack.Remove(form)) return;
            if (wasTop) ShowTopWithRefresh();
            else RefreshSidebar();
        }

        private void UpdateBackButton()
        {
            Form top = ActiveScreen;
            bool show = top != null && !(top is HostDashboardForm) && !(top is RoleSelectForm);
            _btnBack.Visible = show;
            LayoutSidebar();
            _btnBack.Enabled = show;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (ActiveScreen is JoinPlayerForm || ActiveScreen is LoginHostForm) ResetToRoleSelect();
            else GoBack();
        }

        private void btnNavSettings_Click(object sender, EventArgs e)
        {
            if (ActiveScreen is AiSettingsForm) return;
            Navigate(new AiSettingsForm(Role == AppRole.Host));
        }

        private void btnNavExit_Click(object sender, EventArgs e)
        {
            ResetToRoleSelect();
        }

    }
}
