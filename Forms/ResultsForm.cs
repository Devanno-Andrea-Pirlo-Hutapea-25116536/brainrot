using Brainrot.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Brainrot.Forms
{
    public partial class ResultsForm : Form, ISidebarActionsProvider
    {
        private readonly int _quizId;
        private List<Question> _questions = new List<Question>();

        public ResultsForm() : this(null) { }

        public ResultsForm(Quiz quiz)
        {
            _quizId = quiz != null ? quiz.QuizId : 0;

            InitializeComponent();
            WindowState = FormWindowState.Maximized;
            Text = "Hasil & Rekap — " + (quiz != null ? quiz.Title : "");
            UiTheme.Apply(this);
            Spotlights.Attach(this);

            _lblPodiumTitle.ForeColor = UiTheme.GoldText;
            ApplyStageLayout();
            StageLayout.HookRelayout(this, LayoutStage);
            LayoutStage();
        }

        private BorderedPanel _pod1, _pod2, _pod3;
        private Label _podName1, _podName2, _podName3;
        private Label _podScore1, _podScore2, _podScore3;

        private BorderedPanel _pnlHardest;
        private BorderedPanel _pnlDist;
        private BorderedPanel _pnlBoard;
        private Label _title;
        private MarqueeStrip _marquee;

        private void ApplyStageLayout()
        {
            _title = StageLayout.ScreenTitle(this, "Hasil && Rekap", 20, 10);
            _marquee = StageLayout.Marquee(this, 22, 42, 150, 9);
            _lblStats.Location = new Point(20, 60);
            _lblStats.Font = UiTheme.BodyFont(10.5F);
            _lblStats.ForeColor = UiTheme.Muted;
            _title.BackColor = Color.Transparent;
            _lblStats.BackColor = Color.Transparent;
            _pnlPodium = StageLayout.ReplacePanel(_pnlPodium, UiTheme.Surface, UiTheme.Ink, 2);
            _pnlPodium.Location = new Point(20, 88);
            _pnlPodium.Size = new Size(880, 170);
            _pnlPodium.Controls.Add(_lblPodiumTitle);
            _lblPodiumTitle.Text = "PODIUM";
            _lblPodiumTitle.Font = UiTheme.DisplayFont(11F);
            _lblPodiumTitle.AutoSize = false;
            _lblPodiumTitle.Location = new Point(16, 10);
            _lblPodiumTitle.BackColor = Color.Transparent;
            _lblPodiumTitle.Size = new Size(150, 30);
            var mq = StageLayout.Marquee(_pnlPodium, 176, 13, 80, 5);
            mq.Height = 11;
            _lblPodium.Location = new Point(16, 40);
            _lblPodium.Size = new Size(848, 118);

            _pod1 = MakePodiumBlock(1, UiTheme.PrimaryColor);
            _pod2 = MakePodiumBlock(2, UiTheme.PodiumSilver);
            _pod3 = MakePodiumBlock(3, UiTheme.PodiumBronze);
            _podName1 = MakePodiumLabel(UiTheme.BodyFont(14F, FontStyle.Bold), UiTheme.Ink);
            _podName2 = MakePodiumLabel(UiTheme.BodyFont(14F, FontStyle.Bold), UiTheme.Ink);
            _podName3 = MakePodiumLabel(UiTheme.BodyFont(14F, FontStyle.Bold), UiTheme.Ink);
            _podScore1 = MakePodiumLabel(UiTheme.BodyFont(11.5F, FontStyle.Bold), UiTheme.Ink);
            _podScore2 = MakePodiumLabel(UiTheme.BodyFont(11.5F, FontStyle.Bold), UiTheme.Ink);
            _podScore3 = MakePodiumLabel(UiTheme.BodyFont(11.5F, FontStyle.Bold), UiTheme.Ink);
            _pod1.Controls.Add(_podName1);
            _pod1.Controls.Add(_podScore1);
            _pod2.Controls.Add(_podName2);
            _pod2.Controls.Add(_podScore2);
            _pod3.Controls.Add(_podName3);
            _pod3.Controls.Add(_podScore3);
            _pnlPodium.Resize += (s, e) => LayoutPodiumBlocks();
            LayoutPodiumBlocks();

            _lblBoard.Visible = false;
            _pnlBoard = new BorderedPanel
            {
                Location = new Point(20, 274),
                Size = new Size(880, 152),
                FillColor = UiTheme.Surface
            };
            Controls.Add(_pnlBoard);
            _pnlBoard.Controls.Add(_gridBoard);
            _gridBoard.Location = new Point(14, 14);
            _gridBoard.Size = new Size(852, 124);
            _gridBoard.RowTemplate.Height = 30;
            _gridBoard.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _gridBoard.ColumnHeadersHeight = 32;
            _gridHardest.RowTemplate.Height = 22;
            _gridHardest.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _gridHardest.ColumnHeadersHeight = 26;
            _gridDist.RowTemplate.Height = 22;
            _gridDist.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _gridDist.ColumnHeadersHeight = 26;
            _colPlayer.HeaderText = "PLAYER";
            _colSkor.HeaderText = "SKOR";
            _colBenar.HeaderText = "BENAR";
            _colStreak.HeaderText = "STREAK TERBAIK";
            _colAvg.HeaderText = "RATA2 WAKTU";
            _colHSoal.HeaderText = "SOAL";
            _colHSalah.HeaderText = "SALAH";
            _colHPersen.HeaderText = "% SALAH";
            _colDOpsi.HeaderText = "OPSI";
            _colDJumlah.HeaderText = "JUMLAH";

            var pnlHardest = new BorderedPanel
            {
                Location = new Point(20, 446),
                Size = new Size(430, 179),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                FillColor = UiTheme.Surface
            };
            _pnlHardest = pnlHardest;
            Controls.Add(pnlHardest);
            pnlHardest.Controls.Add(_lblHardest);
            _lblHardest.Location = new Point(14, 8);
            _lblHardest.Font = UiTheme.DisplayFont(11F);
            _lblHardest.ForeColor = UiTheme.CyanDeep;

            _lblHardest.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblHardest.AutoSize = false;
            pnlHardest.Controls.Add(_gridHardest);
            _gridHardest.Location = new Point(14, 38);
            _gridHardest.Size = new Size(402, 127);
            _gridHardest.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            var pnlDist = new BorderedPanel
            {
                Location = new Point(470, 446),
                Size = new Size(434, 179),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                FillColor = UiTheme.Surface
            };
            _pnlDist = pnlDist;
            Controls.Add(pnlDist);
            pnlDist.Controls.Add(_lblDist);
            _lblDist.Location = new Point(14, 8);
            _lblDist.Font = UiTheme.DisplayFont(11F);
            _lblDist.ForeColor = UiTheme.CyanDeep;

            _lblDist.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblDist.AutoSize = false;
            pnlDist.Controls.Add(_cmbQuestion);
            _cmbQuestion.Location = new Point(226, 6);
            _cmbQuestion.Size = new Size(194, 28);
            _cmbQuestion.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _cmbQuestion.BackColor = UiTheme.PanelAlt;
            _cmbQuestion.DropDownStyle = ComboBoxStyle.DropDownList;
            pnlDist.Controls.Add(_gridDist);
            _gridDist.Location = new Point(14, 40);
            _gridDist.Size = new Size(206, 125);
            _gridDist.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            pnlDist.Controls.Add(_lblCorrectInfo);
            _lblCorrectInfo.Location = new Point(232, 40);
            _lblCorrectInfo.Size = new Size(188, 125);
            _lblCorrectInfo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
        }

        private BorderedPanel MakePodiumBlock(int rank, Color fill)
        {
            var block = new BorderedPanel
            {
                FillColor = fill,
                BorderColor = UiTheme.Ink,
                BorderWidth = 2,
                Visible = false
            };
            var num = new Label
            {
                Text = rank.ToString(),
                Font = UiTheme.DisplayFont(20F),
                ForeColor = UiTheme.Ink,
                AutoSize = false,
                BackColor = Color.Transparent,
                Dock = DockStyle.Top,
                Height = 48,
                TextAlign = ContentAlignment.MiddleCenter
            };
            block.Controls.Add(num);
            _pnlPodium.Controls.Add(block);
            return block;
        }

        private Label MakePodiumLabel(Font font, Color color)
        {
            var lbl = new Label
            {
                Font = font,
                ForeColor = color,
                AutoSize = false,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Visible = false
            };
            _pnlPodium.Controls.Add(lbl);
            return lbl;
        }

        private void LayoutPodiumBlocks()
        {
            if (_pod1 == null || _pnlPodium == null) return;
            float r = _pnlPodium.ClientSize.Height / 170f;
            if (r <= 0) r = 1;
            int gap = Math.Max(8, (int)Math.Round(24 * r));
            int blockW = (_pnlPodium.ClientSize.Width * 21) / 100;
            int maxBlockW = (_pnlPodium.ClientSize.Width - 16 - 2 * gap) / 3;
            if (blockW > maxBlockW) blockW = Math.Max(60, maxBlockW);
            int total = blockW * 3 + gap * 2;
            int startX = Math.Max(8, (_pnlPodium.ClientSize.Width - total) / 2);
            int baseline = _pnlPodium.ClientSize.Height - (int)Math.Round(18 * r);
            PlacePodiumBlock(_pod2, _podName2, _podScore2, startX, baseline, (int)Math.Round(80 * r), blockW, r);
            PlacePodiumBlock(_pod1, _podName1, _podScore1, startX + blockW + gap, baseline, (int)Math.Round(100 * r), blockW, r);
            PlacePodiumBlock(_pod3, _podName3, _podScore3, startX + 2 * (blockW + gap), baseline, (int)Math.Round(78 * r), blockW, r);
        }

        private static void PlacePodiumBlock(BorderedPanel block, Label name, Label score, int x, int baseline, int height, int width, float r)
        {
            if (block.Parent != null && name.Parent != block.Parent)
                block.Parent.Controls.Add(name);
            int labelPad = (int)Math.Round(12 * r);
            block.Location = new Point(x, baseline - height);
            block.Size = new Size(width, height);
            name.Location = new Point(x - labelPad, baseline - height - (int)Math.Round(36 * r));
            name.Size = new Size(width + 2 * labelPad, (int)Math.Round(32 * r));
            int scoreTop = Math.Max(48, height - (int)Math.Round(28 * r));
            score.Location = new Point(0, scoreTop);
            score.Size = new Size(width, Math.Max(18, height - scoreTop - 2));
            name.BringToFront();
            score.BringToFront();
        }

        private void LayoutStage()
        {
            if (DesignMode || ClientSize.Width <= 0 || ClientSize.Height <= 0) return;
            if (_pnlHardest == null || _pnlDist == null || _pnlPodium == null) return;
            float f = UiScale.FactorOf(this);
            int W = ClientSize.Width, H = ClientSize.Height;
            int m = StageLayout.S(20, f);

            float gv = Math.Min(f, (H - m) / 575f);
            int panelH = StageLayout.S(205, gv);
            int bottomTop = H - m - panelH;

            int podiumTop = StageLayout.S(88, gv);
            if (_title != null)
            {
                _title.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                _title.AutoSize = false;
                int titleW = TextRenderer.MeasureText(_title.Text, _title.Font,
                    new Size(int.MaxValue, int.MaxValue),
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPadding).Width;
                _title.Location = new Point(m, StageLayout.S(10, f));
                _title.Size = new Size(titleW + StageLayout.S(40, f),
                    (int)(_title.Font.Height * 1.4));
                if (_marquee != null)
                {
                    _marquee.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                    _marquee.Location = new Point(m + 2, _title.Bottom + StageLayout.S(4, f));
                    _marquee.BringToFront();
                    _lblStats.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                    _lblStats.Location = new Point(m, _marquee.Bottom + StageLayout.S(6, gv));
                    podiumTop = Math.Max(podiumTop,
                        _lblStats.Bottom + StageLayout.S(8, gv));
                }
            }

            int podiumH = StageLayout.S(170, gv);
            _pnlPodium.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _pnlPodium.Location = new Point(m, podiumTop);
            _pnlPodium.Size = new Size(W - 2 * m, podiumH);
            _lblPodium.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblPodium.Location = new Point(StageLayout.S(16, f), StageLayout.S(40, gv));
            _lblPodium.Size = new Size(W - 2 * m - StageLayout.S(32, f), StageLayout.S(118, gv));

            int boardTop = _pnlPodium.Bottom + StageLayout.S(16, gv);
            int gridH = bottomTop - StageLayout.S(16, gv) - boardTop;
            if (gridH < 30)
            {

                int deficit = 30 - gridH;
                podiumH = Math.Max(StageLayout.S(110, gv), podiumH - deficit);
                _pnlPodium.Size = new Size(W - 2 * m, podiumH);
                _lblPodium.Size = new Size(W - 2 * m - StageLayout.S(32, f),
                    Math.Max(24, podiumH - StageLayout.S(52, gv)));
                boardTop = _pnlPodium.Bottom + StageLayout.S(16, gv);
                gridH = Math.Max(30, bottomTop - StageLayout.S(16, gv) - boardTop);
            }
            _pnlBoard.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _pnlBoard.Location = new Point(m, boardTop);
            _pnlBoard.Size = new Size(W - 2 * m, gridH);
            _gridBoard.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _gridBoard.Location = new Point(StageLayout.S(14, f), StageLayout.S(14, gv));
            _gridBoard.Size = new Size(W - 2 * m - StageLayout.S(28, f),
                Math.Max(40, gridH - StageLayout.S(28, gv)));

            int gap = StageLayout.S(16, f);
            int hardW = (W - 2 * m - gap) / 2;
            int distX = m + hardW + gap;
            int distW = W - m - distX;

            _pnlHardest.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _pnlHardest.Location = new Point(m, bottomTop);
            _pnlHardest.Size = new Size(hardW, panelH);
            LayoutPanelTitle(_lblHardest, hardW, f, gv, 0);
            _gridHardest.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _gridHardest.Location = new Point(StageLayout.S(14, f), StageLayout.S(38, gv));

            _gridHardest.Size = new Size(hardW - StageLayout.S(28, f),
                Math.Max(40, panelH - StageLayout.S(38, gv) - StageLayout.S(18, gv)));

            _pnlDist.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _pnlDist.Location = new Point(distX, bottomTop);
            _pnlDist.Size = new Size(distW, panelH);
            LayoutPanelTitle(_lblDist, distW, f, gv, StageLayout.S(138, f));
            _cmbQuestion.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _cmbQuestion.Location = new Point(distW - StageLayout.S(14, f) - StageLayout.S(110, f), StageLayout.S(6, gv));
            _cmbQuestion.Size = new Size(StageLayout.S(110, f),
                Math.Max(StageLayout.S(28, gv), _cmbQuestion.Font.Height + 6));
            int distGridW = distW - StageLayout.S(28, f);
            int innerBottomH = Math.Max(40, panelH - StageLayout.S(40, gv) - StageLayout.S(18, gv));
            _gridDist.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _gridDist.Location = new Point(StageLayout.S(14, f), StageLayout.S(40, gv));
            _gridDist.Size = new Size(distGridW, innerBottomH);
            _lblCorrectInfo.Visible = false;
        }

        private static void LayoutPanelTitle(Label lbl, int panelW, float f, float gv, int reserve)
        {
            if (lbl == null) return;
            lbl.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lbl.AutoSize = false;
            lbl.Visible = true;
            lbl.BackColor = Color.Transparent;
            lbl.TextAlign = ContentAlignment.MiddleLeft;
            int maxW = Math.Max(40, panelW - StageLayout.S(28, f) - reserve);
            lbl.Location = new Point(StageLayout.S(14, f), StageLayout.S(8, gv));
            lbl.Size = new Size(maxW, (int)(lbl.Font.Height * 1.4));
            lbl.BringToFront();
        }

        private void UpdatePodiumBlocks(List<LeaderboardRow> board)
        {
            bool any = board != null && board.Count > 0;
            _lblPodium.Visible = !any;
            var blocks = new[] { _pod1, _pod2, _pod3 };
            var names = new[] { _podName1, _podName2, _podName3 };
            var scores = new[] { _podScore1, _podScore2, _podScore3 };
            for (int i = 0; i < 3; i++)
            {
                bool show = any && i < board.Count;
                blocks[i].Visible = show;
                names[i].Visible = show;
                scores[i].Visible = show;
                if (show)
                {
                    names[i].Text = board[i].Nickname;
                    scores[i].Text = board[i].TotalScore.ToString();
                }
            }
        }

        public IReadOnlyList<SidebarAction> GetSidebarActions()
        {
            return new List<SidebarAction>
            {
                new SidebarAction("Export CSV", () => btnExport_Click(this, EventArgs.Empty), SidebarActionKind.Primary),
                new SidebarAction("Refresh", () => btnRefresh_Click(this, EventArgs.Empty)),
            };
        }

        private void ResultsForm_Load(object sender, EventArgs e)
        {
            if (DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            LoadData();
        }

        private void cmbQuestion_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshDistribution();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            ExportCsv();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private static string FormatAvgSeconds(double avgMs)
        {
            return (avgMs / 1000.0).ToString("0.0", CultureInfo.GetCultureInfo("id-ID")) + " dtk";
        }

        private static string FormatAvgSecondsPlain(double avgMs)
        {
            return (avgMs / 1000.0).ToString("0.0", CultureInfo.GetCultureInfo("id-ID"));
        }

        private void LoadData()
        {
            var stats = DatabaseService.GetQuizStats(_quizId);
            _lblStats.Text = "Statistik: " + stats.PlayerCount + " player • rata-rata skor " + stats.AverageScore +
                " • akurasi kelas " + stats.AccuracyPercent + "% (" + stats.CorrectAnswers + "/" + stats.TotalAnswers + " jawaban benar)";

            var board = DatabaseService.GetLeaderboard(_quizId);
            var sb = new StringBuilder();
            if (board.Count == 0) sb.AppendLine("Belum ada player.");
            string[] medals = { "1. ", "2. ", "3. " };
            for (int i = 0; i < Math.Min(3, board.Count); i++)
                sb.AppendLine(medals[i] + board[i].Nickname + " — " + board[i].TotalScore + " poin");
            _lblPodium.Text = sb.ToString();
            UpdatePodiumBlocks(board);

            _gridBoard.Rows.Clear();
            for (int i = 0; i < board.Count; i++)
            {
                var r = board[i];
                _gridBoard.Rows.Add(i + 1, r.Nickname, r.TotalScore, r.CorrectCount,
                    r.BestStreak, FormatAvgSeconds(r.AvgResponseMs));
            }

            if (_gridBoard.Rows.Count > 0)
            {
                _gridBoard.Rows[0].DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 196);
                _gridBoard.Rows[0].DefaultCellStyle.Font = UiTheme.BodyFont(_gridBoard.Font.Size, FontStyle.Bold);
            }

            _gridBoard.CurrentCell = null;
            _gridBoard.ClearSelection();
            _gridBoard.BeginInvoke(new Action(() =>
            {
                if (_gridBoard.Rows.Count > 0)
                    _gridBoard.FirstDisplayedScrollingRowIndex = 0;
            }));

            _gridHardest.Rows.Clear();
            foreach (var h in DatabaseService.GetHardestQuestions(_quizId))
            {
                string t = h.QuestionText.Length > 38 ? h.QuestionText.Substring(0, 38) + "..." : h.QuestionText;
                _gridHardest.Rows.Add("No " + h.OrderNo + " — " + t, h.WrongCount, h.WrongPercent + "%");
            }

            _questions = DatabaseService.GetQuestions(_quizId);
            _cmbQuestion.Items.Clear();
            foreach (var q in _questions)
            {
                _cmbQuestion.Items.Add("Soal " + q.OrderNo);
            }
            if (_cmbQuestion.Items.Count > 0) _cmbQuestion.SelectedIndex = 0;
        }

        private void RefreshDistribution()
        {
            _gridDist.Rows.Clear();
            _lblCorrectInfo.Text = "";
            if (_cmbQuestion.SelectedIndex < 0 || _cmbQuestion.SelectedIndex >= _questions.Count) return;
            var q = _questions[_cmbQuestion.SelectedIndex];
            foreach (var d in DatabaseService.GetAnswerDistribution(q.QuestionId))
            {
                int row = _gridDist.Rows.Add(d.Option, d.Count, d.Percent + "%");
                if (d.Option == q.CorrectOption)
                {
                    _gridDist.Rows[row].DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 196);
                    _gridDist.Rows[row].DefaultCellStyle.Font = UiTheme.BodyFont(_gridDist.Font.Size, FontStyle.Bold);
                }
            }

            _lblCorrectInfo.Text = "Kunci jawaban: " + q.CorrectOption +
                "\n\n" + q.QuestionText +
                (string.IsNullOrEmpty(q.Explanation) ? "" : "\n\nPenjelasan: " + q.Explanation);

            var hardest = DatabaseService.GetHardestQuestions(_quizId);
            var mine = hardest.FirstOrDefault(h => h.OrderNo == q.OrderNo);
            if (mine != null && mine.TotalAnswers > 0)
                _lblCorrectInfo.Text += "\n\nTingkat salah soal ini: " + mine.WrongPercent + "% (" + mine.WrongCount + " dari " + mine.TotalAnswers + " jawaban).";
        }

        private void ExportCsv()
        {
            using (var dlg = new SaveFileDialog())
            {
                dlg.Filter = "CSV (*.csv)|*.csv";
                dlg.FileName = "hasil-brainrot.csv";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                var sb = new StringBuilder();
                sb.AppendLine("Leaderboard");
                sb.AppendLine("Peringkat;Nickname;Skor;Benar;Total Dijawab;Streak Terbaik;Rata-rata Waktu (dtk)");
                var board = DatabaseService.GetLeaderboard(_quizId);
                for (int i = 0; i < board.Count; i++)
                {
                    var r = board[i];
                    sb.AppendLine((i + 1) + ";" + Csv(r.Nickname) + ";" + r.TotalScore + ";" + r.CorrectCount + ";" +
                        r.AnsweredCount + ";" + r.BestStreak + ";" + FormatAvgSecondsPlain(r.AvgResponseMs));
                }
                sb.AppendLine();
                sb.AppendLine("Distribusi Jawaban per Soal");
                sb.AppendLine("No Soal;Opsi A;Opsi B;Opsi C;Opsi D;Kunci");
                foreach (var q in DatabaseService.GetQuestions(_quizId))
                {
                    var dist = DatabaseService.GetAnswerDistribution(q.QuestionId);
                    sb.AppendLine(q.OrderNo + ";" + dist[0].Count + ";" + dist[1].Count + ";" + dist[2].Count + ";" + dist[3].Count + ";" + q.CorrectOption);
                }
                sb.AppendLine();
                sb.AppendLine("Soal Tersulit (persen salah tertinggi)");
                sb.AppendLine("No Soal;Soal;Total Jawaban;Salah;Persen Salah");
                foreach (var h in DatabaseService.GetHardestQuestions(_quizId))
                {
                    sb.AppendLine(h.OrderNo + ";" + Csv(h.QuestionText) + ";" + h.TotalAnswers + ";" + h.WrongCount + ";" + h.WrongPercent);
                }
                try
                {
                    File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);
                }
                catch (Exception ex)
                {
                    ErrorLog.Write("ResultsForm.ExportCsv", ex);
                    MessageBox.Show("Gagal menyimpan file: " + ex.Message +
                        "\n\nKalau file sedang terbuka di Excel, tutup dulu lalu export lagi.",
                        "Export CSV", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                MessageBox.Show("File tersimpan: " + dlg.FileName, "Export CSV",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private static string Csv(string value)
        {
            if (value == null) return "";
            string trimmed = value.TrimStart();
            if (trimmed.Length > 0 && "=+-@\t\r".IndexOf(trimmed[0]) >= 0)
                value = "'" + value;
            if (value.Contains(";") || value.Contains("\"") || value.Contains("\n"))
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            return value;
        }
    }
}
