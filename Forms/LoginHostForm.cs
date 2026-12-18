using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Brainrot.Services;

namespace Brainrot.Forms
{
    public partial class LoginHostForm : Form
    {

        private BorderedPanel _cardLogin;
        private PixelStar _decoStar;
        private CoinIcon _decoCoin; 
        private double _appliedFactor = 1.0;
        public LoginHostForm()
        {
            InitializeComponent();
            WindowState = FormWindowState.Maximized;
            AutoScroll = true;
            UiTheme.Apply(this);
            Spotlights.Attach(this);
            _lblError.ForeColor = UiTheme.Curtain;
            ApplyStageLayout();
            Resize += LoginHostForm_Resize;
        }

        private void ApplyStageLayout()
        {
            _panelContent.BackColor = Color.Transparent;
            _panelContent.Size = new Size(800, 420);

            _lblTitle.AutoSize = false;
            _lblTitle.BackColor = Color.Transparent;
            _lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            _lblTitle.Font = UiTheme.DisplayFont(25F);
            _lblTitle.ForeColor = UiTheme.GoldText;
            _lblTitle.Location = new Point(200, 10);
            _lblTitle.Size = new Size(400,
                (int)Math.Ceiling(_lblTitle.Font.Height * 1.4));

            _decoStar = new PixelStar { Size = new Size(44, 44), Location = new Point(150, 16) };
            _panelContent.Controls.Add(_decoStar);
            _decoCoin = new CoinIcon { Size = new Size(44, 44), Location = new Point(606, 16) };
            _panelContent.Controls.Add(_decoCoin);
            _decoStar.BringToFront();
            _decoCoin.BringToFront();

            _cardLogin = new BorderedPanel
            {
                Location = new Point(222, 110),
                Size = new Size(356, 268),
                FillColor = UiTheme.Surface
            };
            _panelContent.Controls.Add(_cardLogin);

            _cardLogin.Controls.Add(_lblCardTitle);
            _lblCardTitle.AutoSize = false;
            _lblCardTitle.BackColor = Color.Transparent;
            _lblCardTitle.TextAlign = ContentAlignment.MiddleCenter;
            _lblCardTitle.Location = new Point(0, 24);
            _lblCardTitle.Font = UiTheme.DisplayFont(16F);
            _lblCardTitle.ForeColor = UiTheme.GoldText;
            _lblCardTitle.Size = new Size(356,
                (int)Math.Ceiling(_lblCardTitle.Font.Height * 1.4));

            PlaceField(ref _txtUsername, 76, "username", '\0');
            PlaceField(ref _txtPassword, 136, "password", '*');

            _cardLogin.Controls.Add(_lblError);
            _lblError.AutoSize = false;
            _lblError.BackColor = Color.Transparent;
            _lblError.TextAlign = ContentAlignment.MiddleCenter;
            _lblError.Location = new Point(0, 192);
            _lblError.Size = new Size(356, 20);

            _cardLogin.Controls.Add(_btnLogin);
            _btnLogin.FlatStyle = FlatStyle.Flat;
            _btnLogin.FlatAppearance.BorderSize = 0;
            _btnLogin.BackColor = UiTheme.Surface;
            _btnLogin.ForeColor = UiTheme.Muted;
            _btnLogin.Font = UiTheme.BodyFont(11F);
            _btnLogin.Location = new Point(256, 222);
            _btnLogin.Size = new Size(80, 24);
        }

        private void PlaceField(ref TextBox txt, int y, string placeholder, char passwordChar)
        {
            Control oldWrap = txt.Parent;
            if (oldWrap != null && oldWrap.Parent != null)
                oldWrap.Parent.Controls.Remove(oldWrap);

            var pill = new BorderedPanel
            {
                Location = new Point(20, y),
                Size = new Size(316, 48),
                FillColor = UiTheme.PanelAlt,
                BorderColor = UiTheme.Ink,
                BorderWidth = 2,
                CornerRadius = 24
            };
            _cardLogin.Controls.Add(pill);

            txt = new TextBox
            {
                PlaceholderText = placeholder,
                PasswordChar = passwordChar,
                BorderStyle = BorderStyle.None,
                BackColor = UiTheme.PanelAlt,
                ForeColor = UiTheme.Ink,
                Font = UiTheme.BodyFont(11F),
                TextAlign = HorizontalAlignment.Center,
                Multiline = true,
                WordWrap = false,
                Bounds = new Rectangle(12, 14, 292, 28)
            };
            pill.Controls.Add(txt);
            txt.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    _btnLogin_Click(this, EventArgs.Empty);
                }
            };
            pill.BringToFront();
        }

        private void _btnLogin_Click(object sender, EventArgs e)
        {
            var s = AppSettings.Current;
            string username = _txtUsername.Text.Trim();
            string password = _txtPassword.Text;

            if (s.HostPasswordUnreadable)
            {
                _lblError.Text = "Password Host tersimpan tidak bisa dibaca di PC/user Windows ini. " +
                    "Akun tidak dibuat ulang otomatis. Kosongkan HostPasswordEncrypted di " +
                    "brainrot.settings.json bila memang mau reset akun Host.";
                return;
            }

            if (!s.HasHostPassword)
            {
                if (string.IsNullOrWhiteSpace(username) ||
                    password.Length < 8 ||
                    password == "password-awal")
                {
                    _lblError.Text = "Buat username dan password Host minimal 8 karakter.";
                    return;
                }

                if (MessageBox.Show(
                        "Akun Host belum dibuat. Simpan username dan password yang kamu ketik sebagai akun Host?",
                        "Buat Akun Host",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                var copy = new AppSettings
                {
                    AiProvider = s.AiProvider,
                    AiBaseUrl = s.AiBaseUrl,
                    AiApiKeyEncrypted = s.AiApiKeyEncrypted,
                    AiModel = s.AiModel,
                    SqliteDbPath = s.SqliteDbPath,
                    HostUsername = username,
                    HostPasswordEncrypted = s.HostPasswordEncrypted
                };
                copy.HostPassword = password;
                try
                {
                    copy.Save();
                    s = copy;
                }
                catch (Exception ex)
                {
                    ErrorLog.Write("LoginHostForm.BuatAkun", ex);
                    _lblError.Text = "Gagal menyimpan akun Host: " + ex.Message;
                    return;
                }
            }

            if (password == "password-awal")
            {
                _lblError.Text = "Password bawaan lama tidak diterima lagi. Kosongkan " +
                    "HostPasswordEncrypted di brainrot.settings.json lalu buat akun Host baru.";
                return;
            }

            bool ok = username.Equals(s.HostUsername, StringComparison.OrdinalIgnoreCase)
                        && password.Equals(s.HostPassword);
            if (ok)
            {
                ShellForm.Current.HostAuthenticated = true;
                ShellForm.Current.SetRole(AppRole.Host);
                ShellForm.Current.NavigateRoot(new HostDashboardForm());
                // Server lokal dinyalakan sesudah host login; player
                // gabung memakai IP host ini, tanpa folder share.
                // Berhenti saat logout (ShellForm.ResetToRoleSelect)
                // atau aplikasi ditutup.
                string serverError = LanServer.Start();
                if (serverError != null)
                {
                    MessageBox.Show(serverError, "Server Lokal",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                _lblError.Text = "Username atau password salah.";
                _txtPassword.Clear();
                _txtPassword.Focus();
            }
        }

        private void LoginHostForm_Load(object sender, EventArgs e)
        {
            if (DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            CenterContentPanel();
            _txtUsername.Focus();
        }

        private void LoginHostForm_Resize(object sender, EventArgs e)
        {
            CenterContentPanel();
        }

        internal void CenterContentPanel()
        {
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0) return;

            double f = Math.Min(ClientSize.Width / 1050.0, ClientSize.Height / 800.0);
            f = Math.Max(0.75, Math.Min(1.55, f));
            double ratio = f / _appliedFactor;
            if (Math.Abs(ratio - 1.0) > 0.01)
            {
                InputWrap.SuspendSync = true;
                _panelContent.Scale(new SizeF((float)ratio, (float)ratio));
                _appliedFactor = f;
                foreach (var txt in new[] { _txtUsername, _txtPassword })
                {
                    Control wrap = txt.Parent;
                    int ix = (int)Math.Round(12 * f);
                    int iy = (int)Math.Round(14 * f);
                    txt.Bounds = new Rectangle(ix, iy,
                        wrap.Width - ix * 2, (int)Math.Round(28 * f));
                }
                InputWrap.SuspendSync = false;
            }

            int x = Math.Max(0, (ClientSize.Width - _panelContent.Width) / 2);
            int y = Math.Max(0, (ClientSize.Height - _panelContent.Height) / 2);
            _panelContent.Location = new Point(x, y);
            AutoScrollMinSize = _panelContent.Size;
        }
    }
}
