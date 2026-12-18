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
    public partial class AiSettingsForm : Form, ISidebarActionsProvider
    {
        private bool _populating;
        private readonly bool _hostMode;

        private BorderedPanel _aiPanel;
        private BorderedPanel _dbPanel;
        private BorderedPanel _hostPanel;

        private TextBox _txtHostUsername;
        private TextBox _txtHostPassword;
        private Button _btnBrowseDb;
        

        private Label _title;
        private MarqueeStrip _marquee;

        public AiSettingsForm(bool hostMode = true)
        {
            _hostMode = hostMode;
            InitializeComponent();
            WindowState = FormWindowState.Maximized;

            AutoScroll = true;
            UiTheme.Apply(this);
            UiTheme.Accent(_btnTest);
            UiTheme.Accent(_btnTestDb);
            ApplyStageLayout();
            StageLayout.HookRelayout(this, LayoutStage);
            LayoutStage();
            if (!IsDesignTime()) PopulateFromSettings();
        }

        private void ApplyStageLayout()
        {
            ClientSize = new Size(624, 922);
            _title = StageLayout.ScreenTitle(this, "Pengaturan", 20, 10);
            _marquee = StageLayout.Marquee(this, 22, 42, 150, 9);
            ReplaceField(ref _txtBaseUrl);
            ReplaceField(ref _txtApiKey, true);
            ReplaceField(ref _txtModel);
            ReplaceField(ref _txtDbPath);

            var aiPanel = new BorderedPanel
            {
                Location = new Point(20, 60),
                Size = new Size(584, 240),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                FillColor = UiTheme.Surface
            };
            _aiPanel = aiPanel;
            Controls.Add(aiPanel);
            var lblAiHead = new Label
            {
                Text = "KECERDASAN BUATAN (AI)",
                Font = UiTheme.DisplayFont(11F),
                ForeColor = UiTheme.CyanDeep,
                AutoSize = true,
                Location = new Point(16, 8)
            };
            aiPanel.Controls.Add(lblAiHead);
            aiPanel.Controls.Add(_lblPreset);
            _lblPreset.Location = new Point(16, 42);
            aiPanel.Controls.Add(_cmbPreset);
            _cmbPreset.Location = new Point(170, 40);
            _cmbPreset.Size = new Size(398, 28);
            _cmbPreset.BackColor = UiTheme.PanelAlt;
            _cmbPreset.Items.Clear();
            _cmbPreset.Items.AddRange(AppSettings.PresetNames);
            _cmbPreset.DropDownStyle = ComboBoxStyle.DropDownList;
            aiPanel.Controls.Add(_lblBaseUrl);
            _lblBaseUrl.Location = new Point(16, 80);
            aiPanel.Controls.Add(_txtBaseUrl.Parent);
            _txtBaseUrl.Location = new Point(170, 78);
            _txtBaseUrl.Size = new Size(398, 27);
            _txtBaseUrl.BackColor = UiTheme.PanelAlt;
            aiPanel.Controls.Add(_lblApiKey);
            _lblApiKey.Location = new Point(16, 118);
            aiPanel.Controls.Add(_txtApiKey.Parent);
            _txtApiKey.Location = new Point(170, 116);
            _txtApiKey.Size = new Size(398, 27);
            _txtApiKey.BackColor = UiTheme.PanelAlt;
            aiPanel.Controls.Add(_lblModel);
            _lblModel.Location = new Point(16, 156);
            aiPanel.Controls.Add(_txtModel.Parent);
            _txtModel.Location = new Point(170, 154);
            _txtModel.Size = new Size(398, 27);
            _txtModel.BackColor = UiTheme.PanelAlt;
            aiPanel.Controls.Add(_btnTest);
            _btnTest.Location = new Point(170, 192);
            _btnTest.Size = new Size(200, 36);
            _btnTest.FlatAppearance.BorderColor = UiTheme.Ink;
            _btnTest.FlatAppearance.BorderSize = 2;
            aiPanel.Controls.Add(_lblResult);
            _lblResult.Location = new Point(382, 192);
            _lblResult.Size = new Size(186, 36);
            _lblResult.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            var dbPanel = new BorderedPanel
            {
                Location = new Point(20, 312),
                Size = new Size(584, 238),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                FillColor = UiTheme.Surface
            };
            _dbPanel = dbPanel;
            Controls.Add(dbPanel);
            dbPanel.Controls.Add(_lblDbTitle);
            _lblDbTitle.Text = "DATABASE";
            _lblDbTitle.Font = UiTheme.DisplayFont(11F);
            _lblDbTitle.ForeColor = UiTheme.CyanDeep;
            _lblDbTitle.Location = new Point(16, 8);
            _lblDbTitle.AutoSize = true;
            _lblDbTitle.BackColor = Color.Transparent;

            dbPanel.Controls.Add(_grpSqlite);
            _grpSqlite.Location = new Point(14, 44);
            _grpSqlite.Size = new Size(556, 180);
            _grpSqlite.FillColor = UiTheme.Surface;
            var lblSqliteHead = new Label
            {
                Text = "Database - Lokal / LAN",
                Font = UiTheme.DisplayFont(10.5F),
                ForeColor = UiTheme.CyanDeep,
                AutoSize = true,
                Location = new Point(12, 10)
            };
            _grpSqlite.Controls.Add(lblSqliteHead);
            _txtDbPath.BackColor = UiTheme.PanelAlt;
            _grpSqlite.Controls.Add(_txtDbPath.Parent);
            _btnBrowseDb = new Button
            {
                Text = "Pilih File...",
                Location = new Point(452, 62),
                Size = new Size(132, 30),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                TabIndex = 3
            };
            RoundedCorners.Apply(_btnBrowseDb);
            _btnBrowseDb.Click += btnBrowseDb_Click;
            _grpSqlite.Controls.Add(_btnBrowseDb);
            UiTheme.Accent(_btnBrowseDb);

            var hostPanel = new BorderedPanel
            {
                Location = new Point(20, 502),
                Size = new Size(584, 124),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                FillColor = UiTheme.Surface
            };
            _hostPanel = hostPanel;
            Controls.Add(hostPanel);
            var lblHostHead = new Label
            {
                Text = "AKUN HOST",
                Font = UiTheme.DisplayFont(11F),
                ForeColor = UiTheme.CyanDeep,
                AutoSize = true,
                Location = new Point(16, 8)
            };
            hostPanel.Controls.Add(lblHostHead);
            var lblHostUser = new Label
            {
                Text = "Username:",
                AutoSize = true,
                Location = new Point(16, 42)
            };
            hostPanel.Controls.Add(lblHostUser);
            _txtHostUsername = new TextBox
            {
                Location = new Point(170, 40),
                Size = new Size(398, 27),
                BackColor = UiTheme.PanelAlt
            };
            hostPanel.Controls.Add(_txtHostUsername);
            var lblHostPass = new Label
            {
                Text = "Password:",
                AutoSize = true,
                Location = new Point(16, 80)
            };
            hostPanel.Controls.Add(lblHostPass);
            _txtHostPassword = new TextBox
            {
                Location = new Point(170, 78),
                Size = new Size(398, 27),
                BackColor = UiTheme.PanelAlt,
                PasswordChar = '*'
            };
            hostPanel.Controls.Add(_txtHostPassword);

            _lblNote.Location = new Point(20, 690);
            _lblNote.Size = new Size(584, 84);
            _lblNote.ForeColor = UiTheme.Muted;
            _lblNote.Text = "Player: isi IP host saja (contoh 192.168.18.111) untuk mode server lokal — " +
                "database hanya dibuka PC host, tanpa folder share dan tanpa credentials. " +
                "Host: isi path file database lokal (contoh C:\\ProgramData\\Brainrot\\Brainrot.db). " +
                "Path UNC (\\\\IP\\Brainrot\\Brainrot.db) adalah mode lama folder share.";
        }

        private void ReplaceField(ref TextBox txt, bool password = false)
        {
            string text = txt.Text;
            Control oldWrap = txt.Parent;
            if (oldWrap != null && oldWrap.Parent != null)
                oldWrap.Parent.Controls.Remove(oldWrap);
            var pill = new BorderedPanel
            {
                FillColor = UiTheme.PanelAlt,
                BorderColor = UiTheme.Ink,
                BorderWidth = 2,
                CornerRadius = 12
            };
            Controls.Add(pill);
            txt = new TextBox
            {
                Text = text,
                BorderStyle = BorderStyle.None,
                BackColor = UiTheme.PanelAlt,
                ForeColor = UiTheme.Ink,
                Font = UiTheme.BodyFont(11F),
                Multiline = !password,
                WordWrap = false,
                PasswordChar = password ? '*' : '\0'
            };
            pill.Controls.Add(txt);
        }

        private void PlaceInput(TextBox txt, Rectangle bounds)
        {
            Control pill = txt.Parent;
            if (pill is BorderedPanel)
            {
                pill.Bounds = bounds;
                pill.BringToFront();
                txt.Bounds = new Rectangle(12, Math.Max(4, (bounds.Height - 24) / 2), bounds.Width - 24, 24);
            }
            else txt.Bounds = bounds;
        }

        private void WrapHost(ref TextBox txt, bool password = false)
        {
            string text = txt.Text;
            _hostPanel.Controls.Remove(txt);
            var pill = new BorderedPanel
            {
                FillColor = UiTheme.PanelAlt,
                BorderColor = UiTheme.Ink,
                BorderWidth = 2,
                CornerRadius = 12
            };
            txt = new TextBox
            {
                Text = text,
                BorderStyle = BorderStyle.None,
                BackColor = UiTheme.PanelAlt,
                ForeColor = UiTheme.Ink,
                Font = UiTheme.BodyFont(11F),
                Multiline = !password,
                WordWrap = false,
                PasswordChar = password ? '*' : '\0'
            };
            pill.Controls.Add(txt);
            _hostPanel.Controls.Add(pill);
        }

        private void LayoutChildren(float f, int panelW, int grpW)
        {
            int S(float v) => StageLayout.S(v, f);
            _lblPreset.Location = new Point(S(16), S(42));
            _cmbPreset.Location = new Point(S(16), S(72));
            _cmbPreset.Size = new Size(S(420), S(32));
            _lblBaseUrl.Location = new Point(S(456), S(42));
            PlaceInput(_txtBaseUrl, new Rectangle(S(456), S(66), S(520), S(44)));
            _lblModel.Location = new Point(S(996), S(42));
            PlaceInput(_txtModel, new Rectangle(S(996), S(66), Math.Max(S(160), panelW - S(1012)), S(44)));
            _lblApiKey.Location = new Point(S(16), S(122));
            PlaceInput(_txtApiKey, new Rectangle(S(16), S(146), S(700), S(44)));
            _btnTest.Location = new Point(S(736), S(146));
            _btnTest.Size = new Size(S(260), S(44));
            _lblResult.Location = new Point(S(1016), S(146));
            _lblResult.Size = new Size(Math.Max(S(120), panelW - S(1032)), S(44));

            _lblDbPath.Location = new Point(S(16), S(36));
            PlaceInput(_txtDbPath, new Rectangle(S(16), S(60), Math.Max(S(200), grpW - S(208)), S(44)));
            _btnBrowseDb.Location = new Point(grpW - S(176), S(60));
            _btnBrowseDb.Size = new Size(S(160), S(44));
            _lblDbTestStatus.AutoSize = false;
            _lblDbTestStatus.Location = new Point(S(16), S(132));
            _lblDbTestStatus.Size = new Size(Math.Max(S(200), grpW - S(208)), S(28));
            _btnTestDb.Location = new Point(grpW - S(176), S(120));
            _btnTestDb.Size = new Size(S(160), S(44));
            if (_txtHostUsername.Parent == _hostPanel) WrapHost(ref _txtHostUsername);
            if (_txtHostPassword.Parent == _hostPanel) WrapHost(ref _txtHostPassword, true);
            PlaceInput(_txtHostUsername, new Rectangle(S(170), S(36), panelW - S(186), S(36)));
            PlaceInput(_txtHostPassword, new Rectangle(S(170), S(76), panelW - S(186), S(36)));
        }


        private void LayoutStage()
        {
            if (IsDesignTime() || ClientSize.Width <= 0 || ClientSize.Height <= 0) return;
            if (_aiPanel == null || _dbPanel == null || _hostPanel == null) return;
            float f = UiScale.FactorOf(this);
            int W = ClientSize.Width;
            int m = StageLayout.S(20, f);
            int panelW = Math.Max(W - 2 * m, StageLayout.S(1172, f));

            if (_title != null)
            {
                _title.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                _title.AutoSize = false;
                int titleW = TextRenderer.MeasureText(_title.Text, _title.Font,
                    new Size(int.MaxValue, int.MaxValue),
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPadding).Width;
                _title.Location = new Point(m, StageLayout.S(16, f));
                _title.Size = new Size(titleW + StageLayout.S(28, f),
                    (int)Math.Ceiling(_title.Font.Height * 1.4));
            }
            if (_marquee != null)
            {
                _marquee.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                int mqTop = _title != null
                    ? _title.Bottom + StageLayout.S(4, f)
                    : StageLayout.S(42, f);
                _marquee.Location = new Point(m + 2, mqTop);
                _marquee.BringToFront();
            }

            int aiTop = _marquee != null
            ? _marquee.Bottom + StageLayout.S(10, f)
            : StageLayout.S(60, f);

            _aiPanel.Visible = _hostMode;
            _hostPanel.Visible = _hostMode;

            _aiPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _aiPanel.Location = new Point(m, aiTop);
            _aiPanel.Size = new Size(panelW, StageLayout.S(240, f));

            int grpH = StageLayout.S(180, f);
            int grpW = Math.Max(200, panelW - StageLayout.S(28, f));
            _grpSqlite.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _grpSqlite.Location = new Point(StageLayout.S(14, f), StageLayout.S(56, f));
            _grpSqlite.Size = new Size(grpW, grpH);

            int dbH = StageLayout.S(56, f) + grpH + StageLayout.S(14, f);
            int dbTop = _hostMode
                ? _aiPanel.Bottom + StageLayout.S(12, f)
                : aiTop;

            _dbPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _dbPanel.Location = new Point(m, dbTop);
            _dbPanel.Size = new Size(panelW, dbH);

            _hostPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _hostPanel.Location = new Point(m, _dbPanel.Bottom + StageLayout.S(12, f));
            _hostPanel.Size = new Size(panelW, StageLayout.S(124, f));

            LayoutChildren(f, panelW, grpW);

            int noteTop = (_hostMode ? _hostPanel.Bottom : _dbPanel.Bottom)
                + StageLayout.S(12, f);

            _lblNote.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblNote.Location = new Point(m, noteTop);
            _lblNote.Size = new Size(panelW, StageLayout.S(84, f));
            AutoScrollMinSize = new Size(panelW + 2 * m, _lblNote.Bottom + m);

            _dbPanel.BringToFront();
            if (_hostMode)
            {
                _aiPanel.BringToFront();
                _hostPanel.BringToFront();
            }
        }

        public IReadOnlyList<SidebarAction> GetSidebarActions()
        {
            return new List<SidebarAction>
            {
                new SidebarAction("Simpan", () => btnSave_Click(this, EventArgs.Empty), SidebarActionKind.Primary),
            };
        }

        private bool IsDesignTime()
        {
            return DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime;
        }

        private void PopulateFromSettings()
        {
            var s = AppSettings.Current;
            _populating = true;
            _txtDbPath.Text = s.SqliteDbPath ?? "";

            if (_hostMode)
            {
                _cmbPreset.SelectedItem = AppSettings.PresetNames.Contains(s.AiProvider) ? s.AiProvider : "Custom";
                _txtBaseUrl.Text = s.AiBaseUrl ?? "";
                _txtApiKey.Text = s.AiApiKey ?? "";
                _txtModel.Text = s.AiModel ?? "";
                _txtHostUsername.Text = s.HostUsername ?? "";
                _txtHostPassword.Text = s.HostPassword ?? "";
            }

            _populating = false;
        }

        private void cmbPreset_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_populating || _cmbPreset.SelectedItem == null) return;
            var tmp = new AppSettings();
            AppSettings.ApplyPreset(tmp, _cmbPreset.SelectedItem.ToString());
            if (_cmbPreset.SelectedItem.ToString() != "Custom")
            {
                _txtBaseUrl.Text = tmp.AiBaseUrl;
                _txtModel.Text = tmp.AiModel;
            }
        }

        private async void btnTest_Click(object sender, EventArgs e)
        {
            var s = new AppSettings();
            SaveToSettings(s);
            _btnTest.Enabled = false;
            _lblResult.Text = "Menghubungi AI...";
            _lblResult.ForeColor = UiTheme.Ink;
            var svc = new AiService(s);
            var result = await svc.TestConnectionAsync();
            _lblResult.Text = result.Message;
            _lblResult.ForeColor = result.Success ? UiTheme.Success : UiTheme.Curtain;
            _btnTest.Enabled = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_hostMode &&
                (string.IsNullOrWhiteSpace(_txtHostUsername.Text) ||
                 _txtHostPassword.Text.Length < 8 ||
                 _txtHostPassword.Text == "password-awal"))
            {
                MessageBox.Show(
                    "Username Host wajib diisi dan password minimal 8 karakter, tidak boleh password bawaan.",
                    "Akun Host",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var cur = AppSettings.Current;
            var s = new AppSettings
            {
                AiProvider = cur.AiProvider,
                AiBaseUrl = cur.AiBaseUrl,
                AiApiKeyEncrypted = cur.AiApiKeyEncrypted,
                AiModel = cur.AiModel,
                SqliteDbPath = cur.SqliteDbPath,
                HostUsername = cur.HostUsername,
                HostPasswordEncrypted = cur.HostPasswordEncrypted
            };
            SaveToSettings(s);
            try
            {
                s.Save();
                // Tujuan koneksi bisa berubah; token sesi lama tidak
                // berlaku untuk host/mode yang baru.
                LanClient.ClearSession();
            }
            catch (Exception ex)
            {
                ErrorLog.Write("AiSettingsForm.btnSave", ex);
                MessageBox.Show("Gagal menyimpan pengaturan: " + ex.Message,
                    "Pengaturan AI", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            MessageBox.Show("Pengaturan tersimpan.", "Pengaturan AI",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnBrowseDb_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "Pilih File Database Brainrot";
                dlg.Filter = "File Database SQLite (*.db)|*.db|Semua File (*.*)|*.*";
                dlg.CheckFileExists = false;
                string current = _txtDbPath.Text.Trim();
                if (!string.IsNullOrEmpty(current))
                {
                    try
                    {
                        string dir = Path.GetDirectoryName(current);
                        if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                            dlg.InitialDirectory = dir;
                        dlg.FileName = Path.GetFileName(current);
                    }
                    catch { }
                }
                if (dlg.ShowDialog(this) == DialogResult.OK)
                    _txtDbPath.Text = dlg.FileName;
            }
        }

        private void btnTestDb_Click(object sender, EventArgs e)
        {
            // Isi IP polos = mode server lokal: yang dites ping server
            // host, bukan file database. Path file/UNC tetap dites
            // seperti mode lama.
            string target = _txtDbPath.Text.Trim();
            var result = LanClient.TryParseHost(target, out _, out _)
                ? LanClient.Ping(target)
                : DatabaseService.TestConnection(target);
            _lblDbTestStatus.Text = result.Ok ? "Tes koneksi: BERHASIL" : "Tes koneksi: GAGAL";
            _lblDbTestStatus.ForeColor = result.Ok ? UiTheme.Success : UiTheme.Curtain;
            MessageBox.Show(result.Message, "Tes Koneksi Database",
                MessageBoxButtons.OK, result.Ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        private void SaveToSettings(AppSettings s)
        {
            s.SqliteDbPath = UiTheme.SingleLine(_txtDbPath.Text);

            if (!_hostMode) return;

            s.AiProvider = _cmbPreset.SelectedItem.ToString();
            s.AiBaseUrl = UiTheme.SingleLine(_txtBaseUrl.Text);
            s.AiApiKey = UiTheme.SingleLine(_txtApiKey.Text);
            s.AiModel = UiTheme.SingleLine(_txtModel.Text);
            s.HostUsername = UiTheme.SingleLine(_txtHostUsername.Text);
            s.HostPassword = _txtHostPassword.Text;
        }
    }
}
