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
    public partial class LobbyHostForm : Form, ISidebarActionsProvider
    {
        private readonly Quiz _quiz;
        private BorderedPanel _codePanel;
        private Label _title;
        private MarqueeStrip _marquee;
        private Label _lblHint;
        private Label _lblHostIp;
        private string _lastPlayersSig;
        public LobbyHostForm() : this(null) { }
        public LobbyHostForm(Quiz quiz)
        {
            _quiz = quiz;
            InitializeComponent();
            _timer.Interval = 1500;
            WindowState = FormWindowState.Maximized;
            Text = "Lobby Host — " + (quiz != null ? quiz.Title : "");
            _lblCode.Text = quiz != null ? quiz.LobbyCode : "------";
            UiTheme.Apply(this);
            _gridPlayers.AllowUserToAddRows = false;
            _gridPlayers.ReadOnly = true;
            _gridPlayers.CellMouseDown += GridPlayers_CellMouseDown;
            Spotlights.Attach(this);
            _lblCode.ForeColor = UiTheme.GoldText;
            ApplyStageLayout();
            StageLayout.HookRelayout(this, LayoutStage);
            LayoutStage();
        }

        private void ApplyStageLayout()
        {
            _title = StageLayout.ScreenTitle(this, "Lobby Host", 20, 12);
            _marquee = StageLayout.Marquee(this, 22, 46, 150, 9);
            _lblTitle.Location = new Point(20, 74);
            _lblTitle.Size = new Size(504, 24);
            _lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            _lblTitle.Font = UiTheme.BodyFont(11F);
            _lblTitle.ForeColor = UiTheme.Muted;
            _lblTitle.BackColor = Color.Transparent;

            var codePanel = new BorderedPanel
            {
                Location = new Point(20, 102),
                Size = new Size(560, 140),
                Anchor = AnchorStyles.Top | AnchorStyles.Left,
                FillColor = UiTheme.PanelAlt,
                BorderColor = UiTheme.GoldText,
                BorderWidth = 2
            };
            _codePanel = codePanel;
            Controls.Add(codePanel);
            var mqTop = StageLayout.Marquee(codePanel, 10, 7, 540, 16);
            mqTop.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            codePanel.Controls.Add(_lblCode);
            _lblCode.Location = new Point(10, 28);
            _lblCode.Size = new Size(540, 96);
            _lblCode.Font = UiTheme.DisplayFont(36F);
            _lblCode.BackColor = Color.Transparent;

            _lblCount.Text = "PLAYER: 0";
            _lblCount.Font = UiTheme.DisplayFont(14F);
            _lblCount.ForeColor = UiTheme.Success;
            _lblCount.BackColor = Color.Transparent;
            _lblCount.TextAlign = ContentAlignment.MiddleLeft;

            _lblHint = new Label
            {
                Text = "Klik kanan player untuk mengeluarkannya, atau pakai tombol Keluarkan Player di sidebar.",
                Font = UiTheme.BodyFont(10F),
                ForeColor = UiTheme.Muted,
                BackColor = Color.Transparent
            };
            Controls.Add(_lblHint);
            // IP yang diisi player di Pengaturan (mode server lokal).
            _lblHostIp = new Label
            {
                Font = UiTheme.BodyFont(11F, FontStyle.Bold),
                ForeColor = UiTheme.CyanDeep,
                BackColor = Color.Transparent
            };
            Controls.Add(_lblHostIp);
            RefreshHostIpLabel();

            _gridPlayers.Location = new Point(20, 258);
            _gridPlayers.Size = new Size(504, 340);
        }

        private void LayoutStage()
        {
            if (DesignMode || ClientSize.Width <= 0 || ClientSize.Height <= 0) return;
            if (_codePanel == null) return;
            float f = UiScale.FactorOf(this);
            int W = ClientSize.Width, H = ClientSize.Height;
            int m = StageLayout.S(20, f);

            if (_title != null)
            {
                _title.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                _title.AutoSize = false;
                int titleW = TextRenderer.MeasureText(_title.Text, _title.Font,
                    new Size(int.MaxValue, int.MaxValue),
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPadding).Width;
                _title.Location = new Point(m, StageLayout.S(12, f));
                _title.Size = new Size(titleW + StageLayout.S(28, f),
                    (int)Math.Ceiling(_title.Font.Height * 1.4));
                if (_marquee != null)
                {
                    _marquee.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                    _marquee.Location = new Point(m + 2, _title.Bottom + StageLayout.S(4, f));
                    _marquee.BringToFront();
                }
            }

            _lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblTitle.Location = new Point(m, StageLayout.S(74, f));
            _lblTitle.Size = new Size(W - 2 * m, StageLayout.S(24, f));

            int cardW = Math.Min(StageLayout.S(560, f), W - 2 * m - StageLayout.S(220, f));
            _codePanel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _codePanel.Location = new Point(m, StageLayout.S(102, f));
            _codePanel.Size = new Size(cardW, StageLayout.S(140, f));
            _lblCode.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblCode.Location = new Point(StageLayout.S(10, f), StageLayout.S(28, f));
            _lblCode.Size = new Size(_codePanel.ClientSize.Width - StageLayout.S(20, f), StageLayout.S(96, f));

            _lblCount.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblCount.Location = new Point(_codePanel.Right + StageLayout.S(32, f), StageLayout.S(150, f));
            _lblCount.Size = new Size(StageLayout.S(200, f), StageLayout.S(32, f));

            if (_lblHostIp != null)
            {
                _lblHostIp.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                _lblHostIp.Location = new Point(_codePanel.Right + StageLayout.S(32, f), StageLayout.S(186, f));
                _lblHostIp.Size = new Size(Math.Max(StageLayout.S(200, f),
                    W - _lblHostIp.Left - m), StageLayout.S(56, f));
            }

            int gridTop = StageLayout.S(258, f);
            int gridH = Math.Min(StageLayout.S(340, f), Math.Max(60, H - gridTop - StageLayout.S(60, f)));
            _gridPlayers.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _gridPlayers.Location = new Point(m, gridTop);
            _gridPlayers.Size = new Size(W - 2 * m, gridH);
            _gridPlayers.RowTemplate.Height = StageLayout.S(36, f);
            _gridPlayers.ColumnHeadersHeight = StageLayout.S(36, f);
            _colPlayerId.FillWeight = 18;
            _colNickname.FillWeight = 52;
            _colJoinedAt.FillWeight = 30;

            if (_lblHint != null)
            {
                _lblHint.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                _lblHint.Location = new Point(m, _gridPlayers.Bottom + StageLayout.S(12, f));
                _lblHint.Size = new Size(W - 2 * m, StageLayout.S(24, f));
            }
        }

        public IReadOnlyList<SidebarAction> GetSidebarActions()
        {
            return new List<SidebarAction>
            {
                new SidebarAction("Mulai Quiz", () => btnStart_Click(this, EventArgs.Empty), SidebarActionKind.Primary),
                new SidebarAction("Keluarkan Player", () => btnKick_Click(this, EventArgs.Empty), SidebarActionKind.Danger),
               
            };
        }

        private void LobbyHostForm_Load(object sender, EventArgs e)
        {
            if (DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            if (_quiz == null) return;

            RefreshPlayers();
            _timer.Start();
        }

        private void LobbyHostForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            _timer.Stop();
        }

        private void _timer_Tick(object sender, EventArgs e)
        {
            RefreshPlayers();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (_quiz == null) return;
            try
            {
                var questions = DatabaseService.GetQuestions(_quiz.QuizId);
                if (questions.Count == 0)
                {
                    MessageBox.Show("Quiz belum punya soal.", "Lobby", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                _timer.Stop();

                DatabaseService.StartSession(_quiz.QuizId);
                var fresh = DatabaseService.GetQuizById(_quiz.QuizId);
                if (fresh == null)
                {
                    _timer.Start();
                    MessageBox.Show("Data quiz tidak ditemukan lagi. Sesi tidak jadi dibuka.",
                        "Lobby", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                ShellForm.Current.Navigate(new GameHostForm(fresh));

                Close();
            }
            catch (Exception ex)
            {
                ErrorLog.Write("LobbyHostForm.btnStart", ex);
                _timer.Start();
                MessageBox.Show("Gagal memulai sesi: " + ex.Message,
                    "Lobby", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKick_Click(object sender, EventArgs e)
        {
            KickSelectedPlayer();
        }

        private void _menuKick_Click(object sender, EventArgs e)
        {
            KickSelectedPlayer();
        }

        private void RefreshHostIpLabel()
        {
            if (_lblHostIp == null) return;
            if (!LanServer.IsRunning)
            {
                _lblHostIp.Text = "Server lokal belum jalan.\nPlayer belum bisa gabung memakai IP host.";
                return;
            }
            var ips = LanServer.LocalIpAddresses();
            _lblHostIp.Text = ips.Count > 0
                ? "IP Host untuk player:\n" + string.Join("  /  ", ips)
                : "IP Host tidak terdeteksi.\nCek koneksi hotspot/LAN PC ini.";
        }


        private void RefreshPlayers()
        {
            if (_quiz == null) return;
            RefreshHostIpLabel();
            try
            {
                var players = DatabaseService.GetPlayers(_quiz.QuizId);
                string countText = "PLAYER: " + players.Count;
                if (_lblCount.Text != countText) _lblCount.Text = countText;

                // Grid hanya dibangun ulang kalau daftar player benar-benar
                // berubah; tanpa ini Rows.Clear() tiap tick bikin kedip.
                string sig = string.Join(",", players.Select(p => p.PlayerId + ":" + p.Nickname));
                if (sig == _lastPlayersSig) return;
                

                int? selectedId = null;
                if (_gridPlayers.CurrentRow != null && _gridPlayers.CurrentRow.Cells[_colPlayerId.Index].Value != null)
                    selectedId = Convert.ToInt32(_gridPlayers.CurrentRow.Cells[_colPlayerId.Index].Value);

                _gridPlayers.SuspendLayout();
                try
                {
                    _gridPlayers.Rows.Clear();
                    foreach (var p in players)
                    {
                        int rowIdx = _gridPlayers.Rows.Add(p.PlayerId, p.Nickname,
                            p.JoinedAt.ToString("HH:mm:ss"));
                        if (selectedId.HasValue && p.PlayerId == selectedId.Value)
                            _gridPlayers.CurrentCell = _gridPlayers.Rows[rowIdx].Cells[_colNickname.Index];
                    }
                }
                finally { _gridPlayers.ResumeLayout(); }
                _lastPlayersSig = sig;
            }
            catch (Exception ex) { ErrorLog.Write("LobbyHostForm.RefreshPlayers", ex); }
        }

        private void GridPlayers_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right || e.RowIndex < 0) return;
            _gridPlayers.ClearSelection();
            _gridPlayers.Rows[e.RowIndex].Selected = true;
            _gridPlayers.CurrentCell = _gridPlayers.Rows[e.RowIndex].Cells[_colNickname.Index];
        }


        private void KickSelectedPlayer()
        {

            if (_gridPlayers.CurrentRow == null || _gridPlayers.CurrentRow.Cells[_colPlayerId.Index].Value == null)
            {
                MessageBox.Show("Pilih player yang akan dikeluarkan dari daftar dulu.", "Keluarkan Player",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int playerId = Convert.ToInt32(_gridPlayers.CurrentRow.Cells[_colPlayerId.Index].Value);
            string nickname = Convert.ToString(_gridPlayers.CurrentRow.Cells[_colNickname.Index].Value);
            if (MessageBox.Show("Keluarkan player '" + nickname + "' dari lobby?\n" +
                    "Player tersebut akan terhapus dari quiz ini (termasuk jawabannya bila ada) dan harus join ulang bila ingin kembali.",
                    "Konfirmasi Keluarkan Player", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            try
            {
                DatabaseService.DeletePlayer(playerId);
                RefreshPlayers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mengeluarkan player: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
