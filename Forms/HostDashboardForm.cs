using Brainrot.Services;
using System.Globalization;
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
    public partial class HostDashboardForm : Form, INavigationAware, ISidebarActionsProvider
    {
        private BorderedPanel _summaryStrip;
        private BorderedPanel _statusStrip;
        private Label _lblDbStatus;
        private Label _lblAiInfo;
        private MarqueeStrip _marquee;

        public HostDashboardForm()
        {
            InitializeComponent();
            WindowState = FormWindowState.Maximized;
            UiTheme.Apply(this);
            ApplyStageLayout();
            StageLayout.HookRelayout(this, LayoutStage);
            LayoutStage();

            _grid.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) btnEdit_Click(s, EventArgs.Empty);
            };
        }

        private void ApplyStageLayout()
        {
            _lblTitle.Font = UiTheme.DisplayFont(17F);
            _lblTitle.ForeColor = UiTheme.GoldText;
            _marquee = StageLayout.Marquee(this, 22, 50, 150, 9);
            _grid.Top = 76;
            _grid.Height -= 31;

            var strip = new BorderedPanel
            {
                Location = new Point(20, 452),
                Size = new Size(860, 56),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                FillColor = UiTheme.PanelAlt
            };

            _summaryStrip = strip;
            Controls.Add(strip);
            strip.Controls.Add(_lblHint);
            _lblHint.ForeColor = UiTheme.Muted;
            _lblHint.Location = new Point(14, 16);

            _statusStrip = new BorderedPanel
            {
                FillColor = UiTheme.PanelAlt,
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };

            Controls.Add(_statusStrip);
            _lblDbStatus = new Label { AutoSize = false };
            _lblAiInfo = new Label { AutoSize = false };
            _statusStrip.Controls.Add(_lblDbStatus);
            _statusStrip.Controls.Add(_lblAiInfo);
        }

        private void LayoutStage()
        {
            if (DesignMode || ClientSize.Width <= 0 || ClientSize.Height <= 0) return;
            float f = UiScale.FactorOf(this);
            int W = ClientSize.Width, H = ClientSize.Height;
            int m = StageLayout.S(20, f);
            int stripH = StageLayout.S(56, f);
            int stripTop = H - m - stripH;
            _lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblTitle.AutoSize = false;
            int titleW = TextRenderer.MeasureText(_lblTitle.Text, _lblTitle.Font,
                new Size(int.MaxValue, int.MaxValue),
                TextFormatFlags.SingleLine | TextFormatFlags.NoPadding).Width;
            _lblTitle.Location = new Point(m, StageLayout.S(16, f));
            _lblTitle.Size = new Size(titleW + StageLayout.S(28, f),
                (int)Math.Ceiling(_lblTitle.Font.Height * 1.4));
            int gridTop = StageLayout.S(76, f);

            if (_marquee != null)
            {
                _marquee.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                _marquee.Location = new Point(m + 2, _lblTitle.Bottom + StageLayout.S(4, f));
                _marquee.BringToFront();
                gridTop = Math.Max(gridTop, _marquee.Bottom + StageLayout.S(10, f));
            }

            if (_summaryStrip != null)
            {
                _summaryStrip.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                _summaryStrip.Location = new Point(m, stripTop);
                _summaryStrip.Size = new Size(W - 2 * m, stripH);
                _lblHint.Location = new Point(StageLayout.S(14, f), StageLayout.S(16, f));
                _lblHint.MaximumSize = new Size(Math.Max(0, _summaryStrip.ClientSize.Width - StageLayout.S(28, f)), 0);
            }

            int gridBottom = stripTop;
            if (_statusStrip != null && _lblDbStatus != null && _lblAiInfo != null)
            {
                int innerX = StageLayout.S(12, f);
                int innerW = Math.Max(80, W - 2 * m - 2 * innerX);
                int dbH = TextRenderer.MeasureText(_lblDbStatus.Text ?? "", _lblDbStatus.Font,
                    new Size(innerW, int.MaxValue),
                    TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl).Height;
                dbH = Math.Max(dbH, _lblDbStatus.Font.Height);
                int aiH = TextRenderer.MeasureText(_lblAiInfo.Text ?? "", _lblAiInfo.Font,
                    new Size(innerW, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl).Height;
                aiH = Math.Max(aiH, _lblAiInfo.Font.Height);
                int statusH = StageLayout.S(8, f) + dbH + StageLayout.S(4, f) + aiH + StageLayout.S(10, f);
                int StatusTop = stripTop - StageLayout.S(12, f) - statusH;
                _statusStrip.Location = new Point(m, StatusTop);
                _statusStrip.Size = new Size(W - 2 * m, statusH);
                _lblDbStatus.Location = new Point(innerX, StageLayout.S(8, f));
                _lblDbStatus.Size = new Size(innerW, dbH);
                _lblAiInfo.Location = new Point(innerX, _lblDbStatus.Bottom + StageLayout.S(4, f));
                _lblAiInfo.Size = new Size(innerW, aiH);
                gridBottom = StatusTop;
            }

            _grid.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _grid.Location = new Point(m, gridTop);
            _grid.Size = new Size(W - 2 * m, Math.Max(80, gridBottom - StageLayout.S(12, f) - gridTop));
            LayoutGridColumns(f);
        }

        private void LayoutGridColumns(float f)
        {
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _grid.ColumnHeadersHeight = Math.Max(StageLayout.S(34, f), (int)Math.Ceiling(_grid.Font.Height * 2.0) + StageLayout.S(4, f));

            SetCol(_colId, DataGridViewAutoSizeColumnMode.DisplayedCells, 40, f);
            SetCol(_colTitle, DataGridViewAutoSizeColumnMode.Fill, 200, f, 34f);
            SetCol(_colHost, DataGridViewAutoSizeColumnMode.Fill, 120, f, 22f);
            SetCol(_colSubject, DataGridViewAutoSizeColumnMode.Fill, 120, f, 22f);
            SetCol(_colLobbyCode, DataGridViewAutoSizeColumnMode.AllCells, 100, f);
            SetCol(_colStatus, DataGridViewAutoSizeColumnMode.AllCells, 80, f);
            SetCol(_colQuestionCount, DataGridViewAutoSizeColumnMode.AllCells, 88, f);
            SetCol(_colCreatedAt, DataGridViewAutoSizeColumnMode.DisplayedCells, 150, f);

            foreach(DataGridViewColumn col in _grid.Columns)
            {
                col.HeaderCell.Style.SelectionBackColor = _grid.ColumnHeadersDefaultCellStyle.SelectionBackColor;
                col.HeaderCell.Style.SelectionForeColor = _grid.ColumnHeadersDefaultCellStyle.SelectionForeColor;
            }
        }

        private static void SetCol(DataGridViewColumn col, DataGridViewAutoSizeColumnMode mode, int minDesign, float f, float weight = 100f)
        {
            if (col == null) return;
            col.AutoSizeMode = mode;
            col.MinimumWidth = StageLayout.S(minDesign, f);
            if (mode == DataGridViewAutoSizeColumnMode.Fill) col.FillWeight = weight;
        }

        public IReadOnlyList<SidebarAction> GetSidebarActions()
        {
            return new List<SidebarAction>
            {
                new SidebarAction("Buat Baru", () => btnNew_Click(this, EventArgs.Empty), SidebarActionKind.Primary),
                new SidebarAction("Kelola Soal", () => btnQuestions_Click(this, EventArgs.Empty)),
                new SidebarAction("Buka Lobby", () => btnLobby_Click(this, EventArgs.Empty)),
                new SidebarAction("Monitor Quiz", () => btnMonitor_Click(this, EventArgs.Empty), SidebarActionKind.Primary),
                new SidebarAction("Hasil & Rekap", () => btnResult_Click(this, EventArgs.Empty), SidebarActionKind.Primary),
                new SidebarAction("Hapus", () => btnDelete_Click(this, EventArgs.Empty), SidebarActionKind.Danger),
                new SidebarAction("Refresh", () => btnRefresh_Click(this, EventArgs.Empty), SidebarActionKind.Primary),
            };
        }

        private void HostDashboardForm_Load(object sender, EventArgs e)
        {
            if (DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            RefreshDbStatus();
            RefreshAiInfo();
            RefreshGrid();
        }

        public void OnNavigatedBack()
        {
            RefreshDbStatus();
            RefreshAiInfo();
            RefreshGrid();
        }

        private void RefreshDbStatus()
        {
            try
            {
                DatabaseService.Initialize();
                _lblDbStatus.Text = "Database: TERHUBUNG - Mode: " +
                    (DatabaseService.IsNetworkMode ? "LAN (Folder share)" : "Lokal") +
                    "\nSQLite: " + DatabaseService.DbFilePath;
                _lblDbStatus.ForeColor = UiTheme.Success;
            }
            catch (Exception ex)
            {
                _lblDbStatus.Text = "Database: GAGAL - " + ex.Message +
                    "\nFile database yang dicoba: " + DatabaseService.DbFilePath +
                    "\nCek izin tulis pada folder tersebut.";
                _lblDbStatus.ForeColor = UiTheme.Curtain;
            }
            LayoutStage();
        }

        private void RefreshAiInfo()
        {
            var s = AppSettings.Current;
            _lblAiInfo.Text = "AI aktif: " + s.AiProvider + " | " + s.AiBaseUrl + " | model: " + s.AiModel;
            LayoutStage();
        }

        private void RefreshGrid()
        {
            int? currentId = null;
            if (_grid.CurrentRow != null && _grid.CurrentRow.Cells[0].Value != null)
                currentId = Convert.ToInt32(_grid.CurrentRow.Cells[0].Value);

            try
            {
                _grid.Rows.Clear();
                foreach (var q in DatabaseService.GetQuizzes())
                {
                    int rowIdx = _grid.Rows.Add(q.QuizId, q.Title, q.HostName, q.Subject, q.LobbyCode, q.Status, q.QuestionCount,
                        q.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));

                    if (currentId.HasValue && q.QuizId == currentId.Value)
                    {
                        _grid.Rows[rowIdx].Selected = true;
                        _grid.CurrentCell = _grid.Rows[rowIdx].Cells[1];
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat daftar quiz: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ShellForm.Current.Navigate(new QuizEditorForm());
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var q = SelectedQuiz();
            if (q == null) return;
            if (q.Status == "Live" || q.Status == "Finished")
            {
                MessageBox.Show(
                    "Quiz berstatus " + q.Status + " tidak bisa diedit. " +
                    (q.Status == "Live"
                    ? "Akhiri sesi dulu dari Monitor Quiz, lalu Buka Lobby baru untuk mereset."
                    : "Buka Lobby baru untuk mereset sesi sebelum mengedit quiz."),
                    "Quiz Terkunci",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            ShellForm.Current.Navigate(new QuizEditorForm(q));
        }

        private void btnQuestions_Click(object sender, EventArgs e)
        {
            var q = SelectedQuiz();
            if (q != null) ShellForm.Current.Navigate(new QuestionManagerForm(q));
        }

        private void btnLobby_Click(object sender, EventArgs e)
        {
            var q = SelectedQuiz();
            if (q == null) return;
            var questions = DatabaseService.GetQuestions(q.QuizId);
            if(questions.Count == 0)
            {
                MessageBox.Show("Quiz ini belum punya soal, tambahkan soal melalui Kelola Soal.",
                    "Lobby", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (q.Status == "Live")
            {
                MessageBox.Show(
                    "Quiz ini sedang Live, jadi lobby baru tidak bisa dibuka sekarang.\n\n" +
                    "Pakai Monitor Quiz untuk memantau sesi, atau akhiri sesi dulu dari Monitor sebelum membuka lobby baru.",
                    "Quiz Sedang Live",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (q.Status == "Finished")
            {
                var oldPlayers = DatabaseService.GetPlayers(q.QuizId);
                if (oldPlayers.Count > 0 &&
                    MessageBox.Show(
                        "Quiz ini masih menyimpan " + oldPlayers.Count + " player dari sesi sebelumnya.\n\n" +
                        "Buka lobby baru akan menghapus player, jawaban, skor, dan hasil sesi lama. Lanjutkan?",
                        "Reset Sesi",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;

                DatabaseService.ResetQuizSession(q.QuizId);
            }
            else if (q.Status != "Lobby")
            {
                DatabaseService.SetQuizState(q.QuizId, "Lobby", 0);
            }

            var fresh = DatabaseService.GetQuizById(q.QuizId);
            if (fresh == null)
            {
                MessageBox.Show("Data quiz tidak ditemukan lagi. Daftar akan dimuat ulang.",
                    "Lobby", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                RefreshGrid();
                return;
            }
            ShellForm.Current.Navigate(new LobbyHostForm(fresh));
        }

        private void btnMonitor_Click(object sender, EventArgs e)
        {
            var q = SelectedQuiz();
            if (q == null) return;

            if (q.Status != "Live")
            {
                MessageBox.Show(
                    "Monitor hanya bisa dibuka saat quiz berstatus Live. Status quiz ini: " + q.Status + ".",
                    "Monitor Quiz",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            ShellForm.Current.Navigate(new GameHostForm(q));
        }


        private void btnResult_Click(object sender, EventArgs e)
        {
            var q = SelectedQuiz();
            if (q != null) ShellForm.Current.Navigate(new ResultsForm(q));
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var q = SelectedQuiz();
            if (q == null) return;
            if (q.Status == "Live" || q.Status == "Finished")
            {
                MessageBox.Show(
                    "Quiz berstatus " + q.Status + " tidak bisa dihapus. " +
                    (q.Status == "Live"
                    ? "Akhiri sesi dulu dari Monitor Quiz, lalu Buka Lobby baru untuk mereset."
                    : "Buka Lobby baru untuk mereset sesi sebelum menghapus quiz."),
                    "Quiz Terkunci",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Hapus quiz '" + q.Title + "' beserta semua soal, player, dan jawabannya?",
                    "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                DatabaseService.DeleteQuiz(q.QuizId);
                RefreshGrid();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private Quiz SelectedQuiz()
        {
            var row = _grid.CurrentRow;
            if (row == null || row.Index < 0 || row.Cells[0].Value == null)
            {
                MessageBox.Show("Pilih quiz dulu dari daftar.", "Dashboard",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }
            return DatabaseService.GetQuizById(Convert.ToInt32(row.Cells[0].Value));
        }
    }
}
