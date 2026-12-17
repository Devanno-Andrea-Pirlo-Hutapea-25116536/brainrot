using Brainrot.Services;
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
    public partial class QuestionManagerForm : Form, INavigationAware, ISidebarActionsProvider
    {
        private readonly int _quizId;
        private bool _loading;
        private bool _quickPanelEdited;
        private bool _syncingQuickPanel;
        private Label _title;
        private MarqueeStrip _marquee;
        private Label _lblSub;
        private const int ColTime = 7;
        private const int ColPoints = 8;
        public QuestionManagerForm() : this(null) { }
        public QuestionManagerForm(Quiz quiz)
        {
            _quizId = quiz != null ? quiz.QuizId : 0;

            InitializeComponent();
            WindowState = FormWindowState.Maximized;
            Text = "Kelola Soal - " + (quiz != null ? quiz.Title : "");
            _numAiCount.Minimum = 1;
            _numAiCount.Maximum = 20;
            _numAiCount.Value = 5;
            _numAiCount.ReadOnly = false;
            _numAiCount.Enabled = true;
            _cmbAiDifficulty.Items.Clear();
            _cmbAiDifficulty.Items.AddRange(new object[]
            {
                "Campuran", "1 - Mudah", "2 - Sedang", "3 - Sulit"
            });
            _cmbAiDifficulty.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbAiDifficulty.SelectedIndex = 0;
            _cmbAiDifficulty.Enabled = true;
            UiTheme.Accent(_btnApplySelected);
            UiTheme.Primary(_btnApplyAll);
            UiTheme.Primary(_btnGenerate);
            UiTheme.Apply(this);
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.MultiSelect = true;
            _numQuickTime.Minimum = 5;
            _numQuickTime.Maximum = 120;
            _numQuickTime.Increment = 5;
            _numQuickTime.Value = Question.DefaultTimeLimitSec;
            _numQuickPoints.Minimum = 100;
            _numQuickPoints.Maximum = 10000;
            _numQuickPoints.Increment = 100;
            _numQuickPoints.Value = Question.DefaultPoints;
            _numQuickTime.ValueChanged += (s, e) => { if (!_syncingQuickPanel) _quickPanelEdited = true; };
            _numQuickPoints.ValueChanged += (s, e) => { if (!_syncingQuickPanel) _quickPanelEdited = true; };
            ApplyStageLayout(quiz);
            StageLayout.HookRelayout(this, LayoutStage);
            LayoutStage();
        }

        private void ApplyStageLayout(Quiz quiz)
        {
            _title = StageLayout.ScreenTitle(this, "Kelola Soal", 20, 12);
            _marquee = StageLayout.Marquee(this, 22, 46, 150, 9);
            var lblSub = new Label
            {
                Text = quiz != null ? "Quiz: " + quiz.Title + " - kode " + quiz.LobbyCode : "",
                Font = UiTheme.BodyFont(10F),
                ForeColor = UiTheme.Muted,
                AutoSize = true,
                Location = new Point(20, 66)
            };
            _lblSub = lblSub;
            Controls.Add(lblSub);
            _grid.Location = new Point(20, 92);
            _grid.Height = 250;

            _quickPanel = StageLayout.ReplacePanel(_quickPanel, UiTheme.Surface, UiTheme.Ink, 2);
            _quickPanel.Location = new Point(20, 362);
            _quickPanel.Size = new Size(425, 140);
            _quickPanel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            _lblQuickTitle.Location = new Point(12, 10);
            _lblQuickTitle.ForeColor = UiTheme.CyanDeep;
            _lblQuickStatus.Location = new Point(12, 36);
            _lblQuickStatus.Size = new Size(401, 20);
            _lblQuickStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _lblQuickStatus.ForeColor = UiTheme.Muted;
            _lblQT.Location = new Point(12, 66);
            _numQuickTime.Location = new Point(68, 63);
            _numQuickTime.BackColor = UiTheme.PanelAlt;
            _lblQTUnit.Location = new Point(144, 66);
            _lblQP.Location = new Point(188, 66);
            _numQuickPoints.Location = new Point(234, 63);
            _numQuickPoints.BackColor = UiTheme.PanelAlt;
            _lblQPUnit.Location = new Point(330, 66);
            _btnApplySelected.Location = new Point(12, 102);
            _btnApplySelected.Size = new Size(196, 36);
            _btnApplySelected.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _btnApplySelected.FlatAppearance.BorderColor = UiTheme.Ink;
            _btnApplySelected.FlatAppearance.BorderSize = 2;
            _btnApplyAll.Location = new Point(216, 102);
            _btnApplyAll.Size = new Size(197, 36);
            _btnApplyAll.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _btnApplyAll.FlatAppearance.BorderSize = 2;

            _pnlAi = StageLayout.ReplacePanel(_pnlAi, UiTheme.Surface, UiTheme.Ink, 2);
            _pnlAi.Location = new Point(459, 362);
            _pnlAi.Size = new Size(425, 140);
            _pnlAi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _lblAiTitle.Location = new Point(12, 10);
            _lblAiTitle.ForeColor = UiTheme.CyanDeep;
            _lblAiCount.Location = new Point(12, 44);
            _numAiCount.Location = new Point(100, 44);
            _numAiCount.BackColor = UiTheme.PanelAlt;
            _lblAiDiff.Location = new Point(178, 44);
            _cmbAiDifficulty.Location = new Point(252, 41);
            _cmbAiDifficulty.Size = new Size(161, 28);
            _cmbAiDifficulty.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _cmbAiDifficulty.BackColor = UiTheme.PanelAlt;
            _btnGenerate.Location = new Point(12, 84);
            _btnGenerate.Size = new Size(240, 40);
            _btnGenerate.FlatAppearance.BorderSize = 2;
            _lblInfo.Location = new Point(264, 84);
            _lblInfo.Size = new Size(149, 52);
            _lblInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _lblMaterialSource.ForeColor = UiTheme.Muted;
        }

        private void LayoutStage()
        {
            if (DesignMode || ClientSize.Width <= 0 || ClientSize.Height <= 0) return;
            float f = UiScale.FactorOf(this);
            int W = ClientSize.Width, H = ClientSize.Height;
            int m = StageLayout.S(20, f);
            int panelH = StageLayout.S(190, f);
            int panelsTop = H - m - panelH;
            int labelY = panelsTop - StageLayout.S(8, f);
            int gridTop = StageLayout.S(92, f);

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
                if (_marquee != null)
                {
                    _marquee.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                    _marquee.Location = new Point(m + 2, _title.Bottom + StageLayout.S(4, f));
                    _marquee.BringToFront();
                    if (_lblSub != null)
                    {
                        _lblSub.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                        _lblSub.Location = new Point(m, _marquee.Bottom + StageLayout.S(6, f));
                        gridTop = Math.Max(gridTop, _lblSub.Bottom + StageLayout.S(8, f));
                    }
                }
            }

            _grid.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _grid.Location = new Point(m, gridTop);
            _grid.Size = new Size(W - 2 * m, Math.Max(80, labelY - StageLayout.S(8, f) - gridTop));
            LayoutGridColumns(f);



            int gap = StageLayout.S(14, f);
            int quickW = (W - 2 * m - gap) / 2;
            _quickPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _quickPanel.Location = new Point(m, panelsTop);
            _quickPanel.Size = new Size(quickW, panelH);

            int aiX = m + quickW + gap;
            int aiW = W - m - aiX;
            _pnlAi.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _pnlAi.Location = new Point(aiX, panelsTop);
            _pnlAi.Size = new Size(aiW, panelH);

            float g = Math.Min(f, Math.Max(0.5f, (Math.Min(quickW, aiW) - 36) / 336f));
            LayoutQuickPanelChildren(f, g, quickW);
            LayoutAiPanelChildren(f, g, aiW);
        }

        private void LayoutQuickPanelChildren(float f, float g, int quickW)
        {
            bool narrow = quickW < StageLayout.S(592, f);
            int numW = narrow ? (quickW - StageLayout.S(48, f)) / 2 : StageLayout.S(180, f);
            int pointsX = narrow ? StageLayout.S(16, f) + numW + StageLayout.S(16, f) : StageLayout.S(216, f);
            _lblQuickTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblQuickTitle.Location = new Point(StageLayout.S(16, f), StageLayout.S(12, f));
            _lblQT.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblQT.Location = new Point(StageLayout.S(16, f), StageLayout.S(48, f));
            _numQuickTime.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _numQuickTime.Location = new Point(StageLayout.S(16, f), StageLayout.S(72, f));
            _numQuickTime.Size = new Size(numW, StageLayout.S(44, f));
            _lblQTUnit.Visible = false;
            _lblQP.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblQP.Location = new Point(pointsX, StageLayout.S(48, f));
            _numQuickPoints.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _numQuickPoints.Location = new Point(pointsX, StageLayout.S(72, f));
            _numQuickPoints.Size = new Size(numW, StageLayout.S(44, f));
            _lblQPUnit.Visible = false;
            int btnX = narrow ? StageLayout.S(16, f) : StageLayout.S(416, f);
            int btnW = narrow ? numW : Math.Max(StageLayout.S(160, f), quickW - btnX - StageLayout.S(16, f));
            _btnApplySelected.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _btnApplySelected.Location = new Point(btnX, StageLayout.S(narrow ? 124 : 48, f));
            _btnApplySelected.Size = new Size(btnW, StageLayout.S(narrow ? 36 : 44, f));
            _btnApplySelected.FlatAppearance.BorderSize = 2;
            _btnApplyAll.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _btnApplyAll.Location = narrow
                ? new Point(pointsX, StageLayout.S(124, f))
                : new Point(btnX, StageLayout.S(104, f));
            _btnApplyAll.Size = new Size(btnW, StageLayout.S(narrow ? 36 : 44, f));
            _btnApplyAll.FlatAppearance.BorderSize = 2;
            _lblQuickStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblQuickStatus.Location = new Point(StageLayout.S(16, f), StageLayout.S(narrow ? 166 : 150, f));
            _lblQuickStatus.Size = new Size(quickW - StageLayout.S(32, f), StageLayout.S(narrow ? 20 : 22, f));
        }

        private void LayoutAiPanelChildren(float f, float g, int aiW)
        {
            bool narrow = aiW < StageLayout.S(612, f);
            int numW = narrow ? (aiW - StageLayout.S(48, f)) / 2 : StageLayout.S(180, f);
            int diffX = narrow ? StageLayout.S(16, f) + numW + StageLayout.S(16, f) : StageLayout.S(216, f);
            _lblAiTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblAiTitle.Location = new Point(StageLayout.S(16, f), StageLayout.S(12, f));
            if (_lblMaterialSource.Parent != _pnlAi) _pnlAi.Controls.Add(_lblMaterialSource);
            _lblMaterialSource.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblMaterialSource.AutoSize = false;
            _lblMaterialSource.AutoEllipsis = true;
            _lblMaterialSource.Location = new Point(StageLayout.S(16, f), StageLayout.S(40, f));
            _lblMaterialSource.Size = new Size(aiW - StageLayout.S(32, f), StageLayout.S(22, f));
            _lblAiCount.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblAiCount.Location = new Point(StageLayout.S(16, f), StageLayout.S(72, f));
            _numAiCount.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _numAiCount.Location = new Point(StageLayout.S(16, f), StageLayout.S(96, f));
            _numAiCount.Size = new Size(numW, StageLayout.S(44, f));
            _lblAiDiff.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblAiDiff.Location = new Point(diffX, StageLayout.S(72, f));
            _cmbAiDifficulty.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _cmbAiDifficulty.Location = new Point(diffX, StageLayout.S(94, f));
            _cmbAiDifficulty.Size = new Size(narrow ? numW : StageLayout.S(200, f), StageLayout.S(44, f));
            _btnGenerate.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _btnGenerate.Location = narrow
                ? new Point(StageLayout.S(16, f), StageLayout.S(124, f))
                : new Point(StageLayout.S(436, f), StageLayout.S(96, f));
            _btnGenerate.Size = narrow
                ? new Size(aiW - StageLayout.S(32, f), StageLayout.S(36, f))
                : new Size(Math.Max(StageLayout.S(160, f), aiW - StageLayout.S(452, f)), StageLayout.S(44, f));
            _btnGenerate.FlatAppearance.BorderColor = UiTheme.Ink;
            _btnGenerate.FlatAppearance.BorderSize = 2;
            _lblInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblInfo.AutoSize = false;
            _lblInfo.Location = new Point(StageLayout.S(16, f), StageLayout.S(narrow ? 166 : 150, f));
            _lblInfo.Size = new Size(aiW - StageLayout.S(32, f), StageLayout.S(narrow ? 20 : 30, f));
            _lblInfo.BringToFront();
        }

        private void LayoutGridColumns(float f)
        {
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _grid.ColumnHeadersHeight = Math.Max(StageLayout.S(34, f),
                (int)Math.Ceiling(_grid.Font.Height * 2.0) + StageLayout.S(4, f));

            SetCol(_colId, DataGridViewAutoSizeColumnMode.DisplayedCells, 40, f);
            SetCol(_colOrderNo, DataGridViewAutoSizeColumnMode.DisplayedCells, 42, f);
            SetCol(_colType, DataGridViewAutoSizeColumnMode.AllCells, 100, f);
            SetCol(_colSource, DataGridViewAutoSizeColumnMode.AllCells, 72, f);
            SetCol(_colText, DataGridViewAutoSizeColumnMode.Fill, 150, f);
            SetCol(_colCorrect, DataGridViewAutoSizeColumnMode.DisplayedCells, 58, f);
            SetCol(_colDifficulty, DataGridViewAutoSizeColumnMode.DisplayedCells, 56, f);
            SetCol(_colTime, DataGridViewAutoSizeColumnMode.DisplayedCells, 64, f);
            SetCol(_colPoints, DataGridViewAutoSizeColumnMode.DisplayedCells, 70, f);

            foreach (DataGridViewColumn col in _grid.Columns)
            {
                col.HeaderCell.Style.SelectionBackColor =
                    _grid.ColumnHeadersDefaultCellStyle.SelectionBackColor;
                col.HeaderCell.Style.SelectionForeColor =
                    _grid.ColumnHeadersDefaultCellStyle.SelectionForeColor;
            }
        }

        private static void SetCol(DataGridViewColumn col, DataGridViewAutoSizeColumnMode mode, int minDesign, float f)
        {
            if (col == null) return;
            col.AutoSizeMode = mode;
            col.MinimumWidth = StageLayout.S(minDesign, f);
        }

        public IReadOnlyList<SidebarAction> GetSidebarActions()
        {
            return new List<SidebarAction>
            {
                new SidebarAction("Tambah Soal", () => btnAdd_Click(this, EventArgs.Empty), SidebarActionKind.Primary),
                new SidebarAction("Edit Soal", () => btnEdit_Click(this, EventArgs.Empty)),
                new SidebarAction("Hapus", () => btnDelete_Click(this, EventArgs.Empty), SidebarActionKind.Danger),
                new SidebarAction("Naik", () => btnUp_Click(this, EventArgs.Empty)),
                new SidebarAction("Turun", () => btnDown_Click(this, EventArgs.Empty)),
            };
        }

        private void QuestionManagerForm_Load(object sender, EventArgs e)
        {
            if (DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            RefreshGrid();
            RefreshMaterialSource();
        }

        public void OnNavigatedBack()
        {
            RefreshGrid();
            RefreshMaterialSource();
        }

        private bool EnsureQuizEditable()
        {
            var quiz = DatabaseService.GetQuizById(_quizId);
            if (quiz == null || (quiz.Status != "Live" && quiz.Status != "Finished"))
                return true;

            MessageBox.Show(
                "Quiz berstatus " + quiz.Status + " tidak bisa diubah. " +
                (quiz.Status == "Live"
                ? "Akhiri sesi dulu dari Monitor Quiz, lalu Buka Lobby baru untuk mereset."
                : "Buka Lobby baru dari Dashboard untuk mereset sesi sebelum mengedit soal."),
                "Quiz Terkunci",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return false;
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!EnsureQuizEditable()) return;
            int next = DatabaseService.GetQuestions(_quizId).Count + 1;
            ShellForm.Current.Navigate(new QuestionEditForm(_quizId, next));
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!EnsureQuizEditable()) return;
            var q = SelectedQuestion();
            if (q != null) ShellForm.Current.Navigate(new QuestionEditForm(_quizId, q.OrderNo, q));
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!EnsureQuizEditable()) return;
            var ids = new List<int>();
            foreach (DataGridViewRow row in _grid.SelectedRows)
            {
                if (row.Cells[0].Value != null) ids.Add(Convert.ToInt32(row.Cells[0].Value));
            }
            if (ids.Count == 0)
            {
                var q = SelectedQuestion();
                if (q == null) return;
                ids.Add(q.QuestionId);
            }
            string confirm = ids.Count == 1
                ? "Hapus 1 soal terpilih? Jawaban player untuk soal ini ikut terhapus."
                : "Hapus " + ids.Count + " soal terpilih? Jawaban player untuk soal-soal ini ikut terhapus.";
            if (MessageBox.Show(confirm, "Konfirmasi Hapus Soal",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                int deleted = DatabaseService.DeleteQuestions(ids, _quizId);
                RefreshGrid();
                _lblQuickStatus.Text = deleted + " soal terhapus. Urutan soal dirapikan ulang.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menghapus soal: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUp_Click(object sender, EventArgs e)
        {
            MoveQuestion(-1);
        }
        private void btnDown_Click(object sender, EventArgs e)
        {
            MoveQuestion(1);
        }
        private void btnApplySelected_Click(object sender, EventArgs e)
        {
            ApplyToSelected();
        }
        private void btnApplyAll_Click(object sender, EventArgs e)
        {
            ApplyToAll();
        }


        private async void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                await GenerateAiAsync();
            }
            catch (Exception ex)
            {
                _btnGenerate.Enabled = true;
                MessageBox.Show("Generate gagal: " + ex.Message, "Generate AI",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Grid_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (_loading) return;
            if (!EnsureQuizEditable()) { RefreshGridDeferred(); return; }
            if (e.ColumnIndex != ColTime && e.ColumnIndex != ColPoints) return;
            var row = _grid.Rows[e.RowIndex];
            if (row.Cells[0].Value == null) return;
            int questionId = Convert.ToInt32(row.Cells[0].Value);
            var q = DatabaseService.GetQuestions(_quizId).FirstOrDefault(x => x.QuestionId == questionId);
            if (q == null) { RefreshGridDeferred(); return; }

            int newTime = q.TimeLimitSec;
            int newPoints = q.Points;
            bool ok = true;
            if (e.ColumnIndex == ColTime)
                ok = int.TryParse(Convert.ToString(row.Cells[ColTime].Value), out newTime);
            else
                ok = int.TryParse(Convert.ToString(row.Cells[ColPoints].Value), out newPoints);

            string fieldName = e.ColumnIndex == ColTime ? "Waktu" : "Poin";
            if (!ok)
            {
                MessageBox.Show(fieldName + " harus berupa angka bulat.", "Edit " + fieldName,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                RefreshGridDeferred();
                return;
            }
            try
            {
                DatabaseService.UpdateQuestionTimePoints(questionId, newTime, newPoints);
                _lblQuickStatus.Text = "Soal No " + q.OrderNo + " diperbarui: " + newTime + " dtk, " + newPoints + " poin.";
                SyncQuickPanel(newTime, newPoints);
                RefreshGridDeferred();
            }
            catch (ArgumentOutOfRangeException)
            {
                MessageBox.Show("Nilai di luar rentang. Waktu harus 5-120 detik dan poin harus 100-10000.",
                    "Edit " + fieldName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                RefreshGridDeferred();
            }
        }

        private void Grid_SelectionChanged(object sendr, EventArgs e)
        {
            if (_loading) return;
            if (_grid.SelectedRows.Count == 0) return;
            var row = _grid.SelectedRows[0];
            if (int.TryParse(Convert.ToString(row.Cells[ColTime].Value), out int t) &&
                int.TryParse(Convert.ToString(row.Cells[ColPoints].Value), out int p))
            {
                SyncQuickPanel(t, p);
            }
        }

        private void SyncQuickPanel(int time, int points)
        {
            if (_quickPanelEdited) return;
            _syncingQuickPanel = true;
            try
            {
                _numQuickTime.Value = Math.Min(_numQuickTime.Maximum, Math.Max(_numQuickTime.Minimum, time));
                _numQuickPoints.Value = Math.Min(_numQuickPoints.Maximum, Math.Max(_numQuickPoints.Minimum, points));
            }
            finally
            {
                _syncingQuickPanel = false;
            }
        }

        private void ApplyToSelected()
        {
            if (!EnsureQuizEditable()) return;
            var ids = new List<int>();
            foreach (DataGridViewRow row in _grid.SelectedRows)
            {
                if (row.Cells[0].Value != null) ids.Add(Convert.ToInt32(row.Cells[0].Value));
            }
            if (ids.Count == 0)
            {
                MessageBox.Show("Pilih minimal satu baris soal di tabel dulu (Ctrl+klik untuk memilih banyak).",
                    "Atur Waktu & Poin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int t = (int)_numQuickTime.Value;
            int p = (int)_numQuickPoints.Value;
            foreach (int id in ids) DatabaseService.UpdateQuestionTimePoints(id, t, p);
            RefreshGrid();
            _lblQuickStatus.Text = "Waktu & Poin diterapkan ke " + ids.Count + " soal terpilih (" + t + " dtk,  " + p + " poin).";
            _quickPanelEdited = false;
        }

        private void ApplyToAll()
        {
            if (!EnsureQuizEditable()) return;
            int total = DatabaseService.GetQuestions(_quizId).Count;
            if (total == 0)
            {
                MessageBox.Show("Belum ada soal pada quiz ini.", "Atur Waktu & Poin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int t = (int)_numQuickTime.Value;
            int p = (int)_numQuickPoints.Value;
            if (MessageBox.Show("Terapkan waktu " + t + " detik dan poin " + p + " ke semua " + total + " soal?",
                "Atur Waktu & Poin", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            int changed = DatabaseService.BulkUpdateTimePoints(_quizId, t, p);
            RefreshGrid();
            _lblQuickStatus.Text = "Waktu & Poin diterapkan ke " + changed + " soal (" + t + " dtk, " + p + " poin).";
            _quickPanelEdited = false;

        }

        private void RefreshMaterialSource()
        {
            try
            {
                var quiz = DatabaseService.GetQuizById(_quizId);
                if (quiz != null && !string.IsNullOrWhiteSpace(quiz.MaterialText))
                    _lblMaterialSource.Text = "Materi sumber: " + (quiz.MaterialTitle ?? "(teks tempelan)") +
                        " - " + quiz.MaterialText.Length + " karakter terbaca.";
                else
                    _lblMaterialSource.Text = "Belum ada materi. Isi materi dulu dengan klik dua kali quiz di dashboard.";
            }
            catch (Exception ex) { ErrorLog.Write("QuestionManagerForm.RefreshMaterialSource", ex); }
        }

        private async Task GenerateAiAsync()
        {
            if (!EnsureQuizEditable()) return;
            var quiz = DatabaseService.GetQuizById(_quizId);
            if (quiz == null || string.IsNullOrWhiteSpace(quiz.MaterialText))
            {
                MessageBox.Show("Quiz ini belum punya materi. Isi materi dulu dengan klik dua kali quiz di dashboard (upload file atau tempel teks).",
                    "Generate AI", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int difficulty = Math.Max(0, _cmbAiDifficulty.SelectedIndex);
            _btnGenerate.Enabled = false;
            _lblInfo.Text = "Sedang membuat soal... (menghubungi AI, fallback offline bila gagal)";
            try
            {
                var svc = new AiService();
                AiGenerateResult result = await svc.GenerateQuestionsAsync(quiz.MaterialText, (int)_numAiCount.Value, difficulty);
                if (result.Questions.Count == 0)
                {
                    MessageBox.Show("Tidak ada soal yang berhasil dibuat dari materi ini. Materi mungkin terlalu pendek.",
                        "Generate AI", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (MessageBox.Show(
                    result.Message + "\n\nDiminta " + (int)_numAiCount.Value + " soal, yang valid " +
                    result.Questions.Count + " soal" +
                    (result.Questions.Count < (int)_numAiCount.Value
                        ? " (" + ((int)_numAiCount.Value - result.Questions.Count) + " tidak berhasil dibuat atau dilewati)"
                        : "") +
                    ".\nSimpan soal ini ke quiz?",
                        "Generate AI",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    _lblInfo.Text = "Hasil generate dibatalkan, tidak ada soal yang disimpan.";
                    return;
                }

                int order = DatabaseService.GetQuestions(_quizId).Count;
                var batch = new List<Question>();
                foreach (var g in result.Questions)
                {
                    order++;
                    batch.Add(new Question
                    {
                        QuizId = _quizId,
                        OrderNo = order,
                        QuestionText = g.QuestionText,
                        QuestionType = g.QuestionType ?? "MultipleChoice",
                        OptionA = g.OptionA,
                        OptionB = g.OptionB,
                        OptionC = g.OptionC,
                        OptionD = g.OptionD,
                        CorrectOption = g.CorrectOption ?? "A",
                        Explanation = g.Explanation,
                        Source = "AI",
                        Difficulty = g.Difficulty < 1 || g.Difficulty > 3 ? 1 : g.Difficulty,
                        TimeLimitSec = Question.DefaultTimeLimitSec,
                        Points = Question.DefaultPoints
                    });
                }
                DatabaseService.AddQuestions(batch);
                _lblInfo.Text = result.Message;
                MessageBox.Show(result.Message + "\n\nSoal hasil generate sudah tersimpan dengan sumber 'AI'. " +
                    "Tinjau lewat tombol Edit, dan hapus yang tidak layak sebelum quiz dibuka.",
                    "Generate AI", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Generate gagal: " + ex.Message, "Generate AI",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _btnGenerate.Enabled = true;
            }
        }

        private void MoveQuestion(int delta)
        {
            if (!EnsureQuizEditable()) return;
            var q = SelectedQuestion();
            if (q == null) return;
            var all = DatabaseService.GetQuestions(_quizId);
            int idx = all.FindIndex(x => x.QuestionId == q.QuestionId);
            int target = idx + delta;
            if (target < 0 || target >= all.Count) return;
            DatabaseService.SwapQuestionOrder(all[idx], all[target]);
            RefreshGrid();
        }

        private Question SelectedQuestion()
        {
            if (_grid.CurrentRow == null || _grid.CurrentRow.Cells[0].Value == null) return null;
            int id = Convert.ToInt32(_grid.CurrentRow.Cells[0].Value);
            return DatabaseService.GetQuestions(_quizId).FirstOrDefault(q => q.QuestionId == id);
        }

        private void RefreshGridDeferred()
        {
            if (IsDisposed || _grid.IsDisposed) return;
            BeginInvoke(new Action(RefreshGrid));
        }


        private void RefreshGrid()
        {
            if (IsDisposed || _grid.IsDisposed) return;
            EnsureGridColumns();

            var selectedIds = new HashSet<int>();
            foreach (DataGridViewRow row in _grid.SelectedRows)
                if (row.Cells[0].Value != null)
                    selectedIds.Add(Convert.ToInt32(row.Cells[0].Value));

            int? currentId = null;
            if (_grid.CurrentRow != null && _grid.CurrentRow.Cells[0].Value != null)
                currentId = Convert.ToInt32(_grid.CurrentRow.Cells[0].Value);

            _loading = true;
            try
            {
                _grid.Rows.Clear();
                foreach (var q in DatabaseService.GetQuestions(_quizId))
                {
                    string text = q.QuestionText.Length > 80 ? q.QuestionText.Substring(0, 80) + "..." : q.QuestionText;
                    int rowIdx = _grid.Rows.Add(q.QuestionId, q.OrderNo, q.QuestionType, q.Source, text,
                        q.CorrectOption, q.Difficulty, q.TimeLimitSec, q.Points);

                    if (selectedIds.Contains(q.QuestionId))
                        _grid.Rows[rowIdx].Selected = true;
                    if (currentId.HasValue && q.QuestionId == currentId.Value)
                    {
                        int restoreRow = rowIdx;
                        BeginInvoke(new Action(() =>
                        {
                            if (!IsDisposed && !_grid.IsDisposed && restoreRow < _grid.Rows.Count)
                                _grid.CurrentCell = _grid.Rows[restoreRow].Cells[1];
                        }));
                    }
                }
            }
            finally { _loading = false; }
        }

        private void EnsureGridColumns()
        {
            _grid.AutoGenerateColumns = false;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;

            if (_grid.Columns.Count == 0)
            {
                _grid.Columns.AddRange(new DataGridViewColumn[]
                {
                    _colId, _colOrderNo, _colType, _colSource, _colText,
                    _colCorrect, _colDifficulty, _colTime, _colPoints
                });
            }

            foreach (DataGridViewColumn col in _grid.Columns)
                col.ReadOnly = col != _colTime && col != _colPoints;
        }
        private void _lblQTUnit_Click(object sender, EventArgs e)
        {

        }
    }
}
