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
    public partial class GameHostForm : Form, ISidebarActionsProvider
    {
        private readonly int _quizId;
        private List<Question> _questions = new List<Question>();
        private bool _finishHandled = false;
        private bool _quizFinished = false;
        private bool _actFinishEnabled = true;
        private bool _actResultsEnabled = true;
        private BorderedPanel _pnlProgress;
        private Label _title;
        private MarqueeStrip _marquee;
        private BorderedPanel _pnlBoard;
        private BorderedPanel _pnlDist;
        private PixelStar _podiumStar;
        public GameHostForm() : this(null) { }
        public GameHostForm(Quiz quiz)
        {
            _quizId = quiz != null ? quiz.QuizId : 0;

            InitializeComponent();
            WindowState = FormWindowState.Maximized;
            Text = "Monitor Sesi — " + (quiz != null ? quiz.Title : "");
            _lblTitle.Text = quiz != null ? quiz.Title : "";
            UiTheme.Apply(this);
            ApplyStageLayout();
            StageLayout.HookRelayout(this, LayoutStage);
            LayoutStage();
        }

        private void ApplyStageLayout()
        {
            _title = StageLayout.ScreenTitle(this, "Monitor Sesi", 15, 10);
            _marquee = StageLayout.Marquee(this, 17, 44, 150, 9);
            _lblTitle.Location = new Point(15, 66);
            _lblInfo.Location = new Point(15, 94);
            _lblInfo.ForeColor = UiTheme.Muted;

            var pnlProgress = new BorderedPanel
            {
                Location = new Point(15, 124),
                Size = new Size(560, 226),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                FillColor = UiTheme.Surface
            };
            _pnlProgress = pnlProgress;
            Controls.Add(pnlProgress);
            pnlProgress.Controls.Add(_lblProgress);
            _lblProgress.Location = new Point(14, 8);
            _lblProgress.ForeColor = UiTheme.CyanDeep;
            _lblProgress.BackColor = Color.Transparent;
            _lblProgress.Text = "PROGRES PLAYER";
            _lblProgress.Font = UiTheme.DisplayFont(11F);
            _lblProgress.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            pnlProgress.Controls.Add(_gridProgress);
            _gridProgress.Location = new Point(14, 38);
            _gridProgress.Size = new Size(532, 174);

            var pnlBoard = new BorderedPanel
            {
                Location = new Point(600, 124),
                Size = new Size(350, 226),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right,
                FillColor = UiTheme.Surface
            };
            _pnlBoard = pnlBoard;
            Controls.Add(pnlBoard);
            pnlBoard.Controls.Add(_lblBoard);
            _lblBoard.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblBoard.Location = new Point(14, 8);
            _lblBoard.ForeColor = UiTheme.CyanDeep;
            _lblBoard.BackColor = Color.Transparent;
            _lblBoard.Text = "LEADERBOARD LIVE";
            _lblBoard.Font = UiTheme.DisplayFont(11F);
            pnlBoard.Controls.Add(_gridBoard);
            _gridBoard.Location = new Point(14, 38);
            _gridBoard.Size = new Size(322, 174);
            _gridBoard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            _pnlPodium = StageLayout.ReplacePanel(_pnlPodium, UiTheme.PanelAlt, UiTheme.Ink, 2);
            _pnlPodium.Location = new Point(15, 362);
            _pnlPodium.Size = new Size(935, 88);
            _pnlPodium.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _lblPodium.Location = new Point(56, 6);
            _lblPodium.Size = new Size(867, 76);
            _lblPodium.TextAlign = ContentAlignment.MiddleLeft;
            _lblPodium.Font = UiTheme.BodyFont(11F);
            _lblPodium.ForeColor = UiTheme.GoldText;
            _podiumStar = new PixelStar { Location = new Point(10, 18), Size = new Size(36, 36) };
            _pnlPodium.Controls.Add(_podiumStar);
            _podiumStar.BringToFront();
            _lblPodium.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            var pnlDist = new BorderedPanel
            {
                Location = new Point(15, 462),
                Size = new Size(935, 124),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                FillColor = UiTheme.Surface
            };
            _pnlDist = pnlDist;
            Controls.Add(pnlDist);
            pnlDist.Controls.Add(_lblDist);
            _lblDist.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblDist.Location = new Point(14, 8);
            _lblDist.Font = UiTheme.DisplayFont(11F);
            _lblDist.ForeColor = UiTheme.CyanDeep;
            _lblDist.BackColor = Color.Transparent;

            _lblDist.Text = "DISTRIBUSI JAWABAN PER SOAL (UNTUK DISKUSI)";
            pnlDist.Controls.Add(_cmbQuestion);
            _cmbQuestion.Location = new Point(681, 6);
            _cmbQuestion.Size = new Size(240, 28);
            _cmbQuestion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _cmbQuestion.BackColor = UiTheme.PanelAlt;
            _cmbQuestion.DropDownWidth = 240;
            _cmbQuestion.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbQuestion.TabStop = false;
            pnlDist.Controls.Add(_gridDist);
            _gridDist.Location = new Point(14, 40);
            _gridDist.Size = new Size(907, 72);
            _gridDist.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            _colPPlayer.HeaderText = "PLAYER";
            _colPProgres.HeaderText = "PROGRES";
            _colPSkor.HeaderText = "SKOR";
            _colPStatus.HeaderText = "STATUS";
            _colBPlayer.HeaderText = "PLAYER";
            _colBSkor.HeaderText = "SKOR";
            _colBBenar.HeaderText = "BENAR";
            _colDOpsi.HeaderText = "OPSI";
            _colDJumlah.HeaderText = "JUMLAH";
            _colDPersen.HeaderText = "%";
        }

        private void LayoutStage()
        {
            if (DesignMode || ClientSize.Width <= 0 || ClientSize.Height <= 0) return;
            if (_pnlProgress == null || _pnlBoard == null || _pnlDist == null || _pnlPodium == null) return;

            int W = ClientSize.Width, H = ClientSize.Height;
            float f = Math.Max(1f, Math.Min(1.45f,
                Math.Min(W / 980f, H / 620f)));
            float gv = f;
            int mx = StageLayout.S(15, f);

            if (_title != null)
            {
                _title.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                _title.AutoSize = true;
                _title.Font = UiTheme.DisplayFont(16F * f);
                _title.Location = new Point(mx, StageLayout.S(10, f));

                if (_marquee != null)
                {
                    _marquee.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                    _marquee.Location = new Point(mx + 2,
                        _title.Bottom + StageLayout.S(4, f));
                    _marquee.Size = new Size(StageLayout.S(150, f),
                        StageLayout.S(9, f));
                    _marquee.BringToFront();
                }
            }

            int titleY = StageLayout.S(66, gv);
            if (_marquee != null)
                titleY = Math.Max(titleY, _marquee.Bottom + StageLayout.S(6, gv));

            _lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblTitle.AutoSize = false;
            _lblTitle.AutoEllipsis = true;
            _lblTitle.Font = UiTheme.BodyFont(12F * f, FontStyle.Bold);
            _lblTitle.Location = new Point(mx, titleY);
            _lblTitle.Size = new Size(W - 2 * mx, _lblTitle.Font.Height + 2);

            int infoY = Math.Max(StageLayout.S(94, gv),
                _lblTitle.Bottom + StageLayout.S(4, gv));
            _lblInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblInfo.AutoSize = false;
            _lblInfo.AutoEllipsis = true;
            _lblInfo.Font = UiTheme.BodyFont(10F * f);
            _lblInfo.Location = new Point(mx, infoY);
            _lblInfo.Size = new Size(W - 2 * mx, _lblInfo.Font.Height + 2);

            int headerBottom = _lblInfo.Bottom;
            int gap = StageLayout.S(25, f);
            int midTop = headerBottom + StageLayout.S(10, gv);

            int midH = StageLayout.S(226, gv);
            int podH = StageLayout.S(72, gv);
            int distH = StageLayout.S(170, gv);

            int extra = H - mx - midTop - midH - podH - distH -
                StageLayout.S(24, gv);
            if (extra > 0)
            {
                int midExtra = extra * 2 / 3;
                midH += midExtra;
                distH += extra - midExtra;
            }
            else if (extra < 0)
            {
                midH = Math.Max(StageLayout.S(120, gv), midH + extra);
            }

            int distTop = H - mx - distH;
            int podTop = distTop - StageLayout.S(12, gv) - podH;
            int innerW = W - 2 * mx - gap;
            int progressW = (int)Math.Round(innerW * 560.0 / 910.0);
            int boardW = innerW - progressW;
            int gridH = Math.Max(40, midH - StageLayout.S(60, gv));

            _pnlProgress.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _pnlProgress.Location = new Point(mx, midTop);
            _pnlProgress.Size = new Size(progressW, midH);
            _gridProgress.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _gridProgress.Location = new Point(StageLayout.S(14, f),
                StageLayout.S(46, gv));
            _gridProgress.Size = new Size(progressW - StageLayout.S(28, f), gridH);

            _pnlBoard.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _pnlBoard.Location = new Point(mx + progressW + gap, midTop);
            _pnlBoard.Size = new Size(boardW, midH);
            _gridBoard.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _gridBoard.Location = new Point(StageLayout.S(14, f),
                StageLayout.S(46, gv));
            _gridBoard.Size = new Size(boardW - StageLayout.S(28, f), gridH);

            _pnlPodium.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _pnlPodium.Location = new Point(mx, podTop);
            _pnlPodium.Size = new Size(W - 2 * mx, podH);

            if (_podiumStar != null)
            {
                _podiumStar.Location = new Point(StageLayout.S(12, f),
                    Math.Max(0, (podH - StageLayout.S(36, gv)) / 2));
                _podiumStar.Size = new Size(StageLayout.S(36, gv),
                    StageLayout.S(36, gv));
                _podiumStar.BringToFront();
            }

            _lblPodium.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblPodium.Font = UiTheme.BodyFont(11F * f);
            _lblPodium.Location = new Point(StageLayout.S(56, f),
                StageLayout.S(6, gv));
            _lblPodium.Size = new Size(W - 2 * mx - StageLayout.S(70, f),
                podH - StageLayout.S(12, gv));

            int distW = W - 2 * mx;
            _pnlDist.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _pnlDist.Location = new Point(mx, distTop);
            _pnlDist.Size = new Size(distW, distH);

            int comboW = StageLayout.S(150, f);
            _cmbQuestion.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _cmbQuestion.Font = UiTheme.BodyFont(10F * f);
            _cmbQuestion.Location = new Point(
                distW - StageLayout.S(14, f) - comboW,
                StageLayout.S(12, gv));
            _cmbQuestion.Size = new Size(comboW,
                Math.Max(StageLayout.S(28, gv), _cmbQuestion.Font.Height + 6));

            _gridDist.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _gridDist.Location = new Point(StageLayout.S(14, f),
                StageLayout.S(48, gv));
            _gridDist.Size = new Size(distW - StageLayout.S(28, f),
                distH - StageLayout.S(56, gv));

            _lblProgress.Font = UiTheme.DisplayFont(11F * f);
            _lblProgress.Location = new Point(StageLayout.S(14, f),
                StageLayout.S(8, gv));
            _lblProgress.BringToFront();

            _lblBoard.Font = UiTheme.DisplayFont(11F * f);
            _lblBoard.Location = new Point(StageLayout.S(14, f),
                StageLayout.S(8, gv));
            _lblBoard.BringToFront();

            _lblDist.Font = UiTheme.DisplayFont(11F * f);
            _lblDist.Location = new Point(StageLayout.S(14, f),
                StageLayout.S(8, gv));
            _lblDist.BringToFront();

            foreach (var g in new[] { _gridProgress, _gridBoard, _gridDist })
            {
                g.DefaultCellStyle.Font = UiTheme.BodyFont(10F * f);
                g.ColumnHeadersDefaultCellStyle.Font =
                    UiTheme.BodyFont(10F * f, FontStyle.Bold);
                g.RowTemplate.Height = StageLayout.S(26, gv);
                g.ColumnHeadersHeight = StageLayout.S(28, gv);
            }
        }

        public IReadOnlyList<SidebarAction> GetSidebarActions()
        {
            return new List<SidebarAction>
            {
                new SidebarAction("Akhiri Sesi", () => btnFinish_Click(this, EventArgs.Empty), 
                    SidebarActionKind.Danger) { Enabled = _actFinishEnabled },
                new SidebarAction("Lihat Hasil", () => btnResults_Click(this, EventArgs.Empty), 
                    SidebarActionKind.Primary) { Enabled = _actResultsEnabled },
            };
        }

        private void SetSessionActionStates(bool finishEnabled, bool resultsEnabled)
        {
            if (_actFinishEnabled == finishEnabled && _actResultsEnabled == resultsEnabled) return;
            _actFinishEnabled = finishEnabled;
            _actResultsEnabled = resultsEnabled;
            if (ShellForm.Current != null) ShellForm.Current.RefreshSidebarActions();
        }

        private void GameHostForm_Load(object sender, EventArgs e)
        {
            if (DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            _questions = DatabaseService.GetQuestions(_quizId);
            _cmbQuestion.Items.Clear();
            foreach (var q in _questions)
                _cmbQuestion.Items.Add("Soal " + q.OrderNo);
            if (_cmbQuestion.Items.Count > 0) _cmbQuestion.SelectedIndex = 0;
            
            RefreshMonitor();
            _timer.Start();
        }

        private void GameHostForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            _timer.Stop();
        }

        private void _timer_Tick(object sender, EventArgs e)
        {
            RefreshMonitor();
        }

        private void cmbQuestion_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshDistribution();
        }

        private void btnFinish_Click(object sender, EventArgs e)
        {
            FinishSession();
        }

        private void btnResults_Click(object sender, EventArgs e)
        {
            var q = DatabaseService.GetQuizById(_quizId);
            if (q != null) ShellForm.Current.Navigate(new ResultsForm(q));
        }

        private static void ResetGridForRefresh(DataGridView g)
        {
            if (g.IsCurrentCellInEditMode) g.CancelEdit();
            g.Rows.Clear();
        }

        private static void SettleGrid(DataGridView g)
        {
            g.CurrentCell = null;
            g.ClearSelection();
        }

        private void RefreshMonitor()
        {
            try
            {
                var quiz = DatabaseService.GetQuizById(_quizId);
                if (quiz == null) return;
                _quizFinished = quiz.Status == "Finished";
                if (_questions.Count == 0) _questions = DatabaseService.GetQuestions(_quizId);

                var progress = DatabaseService.GetPlayerProgress(_quizId);
                _lblTitle.Text = quiz.Title + " — kode " + quiz.LobbyCode +
                    " — Status: " + quiz.Status.ToUpperInvariant();
                _lblInfo.Text = "Player: " + progress.Count +
                    "  |  Soal: " + _questions.Count;

                ResetGridForRefresh(_gridProgress);
                foreach (var p in progress)
                {
                    string status = p.IsFinished ? "Selesai" : "Menjawab";
                    int rowIndex = _gridProgress.Rows.Add(p.Nickname,
                        p.AnsweredCount + "/" + p.TotalQuestions,
                        FormatScore(p.TotalScore),
                        status);

                    if (p.IsFinished)
                        _gridProgress.Rows[rowIndex].DefaultCellStyle.BackColor =
                            UiTheme.SelectedRow;
                }
                SettleGrid(_gridProgress);

                var board = DatabaseService.GetLeaderboard(_quizId);
                ResetGridForRefresh(_gridBoard);
                for (int i = 0; i < board.Count; i++)
                {
                    int rowIndex = _gridBoard.Rows.Add(board[i].Nickname,
                        FormatScore(board[i].TotalScore),
                        board[i].CorrectCount);

                    if (i == 0)
                        _gridBoard.Rows[rowIndex].DefaultCellStyle.BackColor =
                            UiTheme.SelectedRow;
                }
                SettleGrid(_gridBoard);

                RefreshDistribution();
                ShowPodium(board, quiz.Status == "Finished");

                if (quiz.Status == "Finished")
                {
                    SetSessionActionStates(false, true);
                    _finishHandled = true;
                }
            }
            catch (Exception ex) { ErrorLog.Write("GameHostForm.RefreshMonitor", ex); }
        }

        private void RefreshDistribution()
        {
            try
            {
                int idx = _cmbQuestion.SelectedIndex;
                if (idx < 0 || idx >= _questions.Count) return;

                var q = _questions[idx];
                string[] optionTexts = { q.OptionA, q.OptionB, q.OptionC, q.OptionD };
                var dist = DatabaseService.GetAnswerDistribution(q.QuestionId);

                ResetGridForRefresh(_gridDist);
                foreach (var d in dist)
                {
                    int optionIndex = d.Option.Length > 0 ? d.Option[0] - 'A' : -1;
                    string optionText = optionIndex >= 0 && optionIndex < optionTexts.Length
                        ? optionTexts[optionIndex] : "";
                    bool isCorrect = _quizFinished && string.Equals(d.Option, q.CorrectOption,
                        StringComparison.OrdinalIgnoreCase);

                    string label = d.Option + " — " + optionText;
                    if (isCorrect) label += " (kunci)";

                    string percent = d.Percent.ToString("0.#",
                        System.Globalization.CultureInfo.GetCultureInfo("id-ID")) + "%";

                    int rowIndex = _gridDist.Rows.Add(label, d.Count, percent);
                    if (isCorrect)
                        _gridDist.Rows[rowIndex].DefaultCellStyle.BackColor =
                            UiTheme.SelectedRow;
                }
                SettleGrid(_gridDist);
            }
            catch (Exception ex) { ErrorLog.Write("GameHostForm.RefreshDistribution", ex); }
        }

        private void FinishSession()
        {
            var quiz = DatabaseService.GetQuizById(_quizId);
            if (quiz == null || quiz.Status == "Finished") return;
            if (MessageBox.Show("Akhiri sesi sekarang? Player yang belum selesai tidak dapat melanjutkan menjawab.",
                    "Akhiri Sesi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            DatabaseService.SetQuizState(_quizId, "Finished", quiz.CurrentQuestionOrder);
            _finishHandled = true;
            SetSessionActionStates(false, true);
            ShowPodium(DatabaseService.GetLeaderboard(_quizId), true);
            MessageBox.Show("Sesi diakhiri. Podium ditampilkan di strip podium.", "Sesi Selesai",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefreshMonitor();
        }

        private static string FormatScore(int score)
        {
            return score.ToString("#,0",
                System.Globalization.CultureInfo.GetCultureInfo("id-ID"));
        }

        private void ShowPodium(List<LeaderboardRow> board, bool finished)
        {
            if (board.Count == 0)
            {
                _lblPodium.Text = finished
                    ? "Podium: belum ada player."
                    : "Podium sementara: belum ada player.";
                return;
            }

            var sb = new System.Text.StringBuilder();
            sb.Append(finished ? "Podium: " : "Podium sementara: ");

            for (int i = 0; i < Math.Min(3, board.Count); i++)
            {
                if (i > 0) sb.Append("   ");
                sb.Append((i + 1) + ". " + board[i].Nickname + " " +
                    FormatScore(board[i].TotalScore));
            }

            _lblPodium.Text = sb.ToString();
        }
    }
}
