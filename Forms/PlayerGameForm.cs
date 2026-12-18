using Brainrot.Services;
using System.Runtime.InteropServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Brainrot.Forms
{
    public partial class PlayerGameForm : Form
    {
        private readonly int _quizId;
        private readonly int _playerId;
        private readonly string _nickname;
        private Button[] _btnOptions = new Button[4];
        private SegmentedProgress _segProgress;
        private CoinIcon _feedbackCoin;
        private BorderedPanel _pnlBoardWrap;
        private bool _layoutReady;
        private Stopwatch _totalWatch = new Stopwatch();
        private Stopwatch _questionWatch = new Stopwatch();
        private List<Question> _sequence;
        private HashSet<int> _answeredIds = new HashSet<int>();
        private Question _currentQuestion;
        private int _currentIdx = -1;
        private bool _answeredCurrent = false;
        private bool _runStarted = false;
        private bool _inWaiting = false;
        private bool _runCompleted = false;
        private bool _totalStarted = false;
        private long? _totalFinalMs = null;
        private bool _kicked = false;
        private bool _recapShown = false;
        private bool _sessionFinished = false;
        // Mode server lokal: soal datang satu per satu dari PC host
        // tanpa kunci; _sequence hanya dipakai mode SQLite lama.
        private readonly bool _serverMode;
        private int _totalQuestions;
        private int _answeredCount;
        private bool _hostOffline;
        private string _statusBeforeOffline;
        public PlayerGameForm() : this(null, null) { }
        public PlayerGameForm(Quiz quiz, Player player)
        {
            _quizId = quiz != null ? quiz.QuizId : 0;
            _playerId = player != null ? player.PlayerId : 0;
            _nickname = player != null ? player.Nickname : "";
            _serverMode = LanClient.IsServerMode && LanClient.HasSession;
            _totalQuestions = quiz != null ? quiz.QuestionCount : 0;
            InitializeComponent();
            // Polling ke server lokal ringan (satu request kecil),
            // jadi boleh lebih rapat daripada polling file share.
            if (_serverMode) _pollTimer.Interval = 200;
            Text = "Player: " + _nickname + " — " + (quiz != null ? quiz.Title : "");
            _btnOptions = new Button[] { _btnOptionA, _btnOptionB, _btnOptionC, _btnOptionD };
            UiTheme.Primary(_btnNext);
            UiTheme.Apply(this);
            Spotlights.Attach(this);
            ApplyStageLayout();
            _layoutReady = true;
            LayoutPlayArea();
        }

        private void ApplyStageLayout()
        {
            _pnlFeedback.FillColor = UiTheme.PanelAlt;

            _feedbackCoin = new CoinIcon { Size = new Size(30, 30) };
            _pnlFeedback.Controls.Add(_feedbackCoin);

            _pnlFeedback.Visible = false;
            Control rtbWrap = _rtbQuestion.Parent;
            if (rtbWrap != null && rtbWrap != _pnlQuestion)
            {
                rtbWrap.Controls.Remove(_rtbQuestion);
                rtbWrap.Parent?.Controls.Remove(rtbWrap);
                _pnlQuestion.Controls.Add(_rtbQuestion);
            }
            _pnlQuestion.Padding = new Padding(20, 16, 20, 16);
            _rtbQuestion.Dock = DockStyle.None;
            _rtbQuestion.BorderStyle = BorderStyle.None;
            _rtbQuestion.ReadOnly = true;
            _rtbQuestion.BackColor = UiTheme.Surface;
            _rtbQuestion.ForeColor = UiTheme.Ink;
            _pnlQuestion.Resize += (s, e) =>
            {
                if (_currentQuestion != null) SetQuestionText(_currentQuestion.QuestionText);
            };
            _progress.SegmentCount = 60;
            _pnlEnd.Visible = false;
            if (_gridBoard.Columns.Count >= 3)
            {
                _gridBoard.Columns[0].HeaderText = "PLAYER";
                _gridBoard.Columns[1].HeaderText = "SKOR";
                _gridBoard.Columns[2].HeaderText = "BENAR";
            }
            _lblStatus.Font = UiTheme.BodyFont(11F);
            _lblStatus.ForeColor = UiTheme.Muted;
            _lblPerQuestionTime.ForeColor = UiTheme.Muted;
            _lblQuestionInfo.Font = UiTheme.DisplayFont(12F);
            _lblQuestionInfo.ForeColor = UiTheme.CyanDeep;
            _lblTotalTime.Font = UiTheme.DisplayFont(14F);
            _lblBoard.Font = UiTheme.DisplayFont(11F);
            _lblBoard.ForeColor = UiTheme.CyanDeep;
            _btnNext.Font = UiTheme.DisplayFont(12F);
            foreach (var b in _btnOptions)
            {
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderColor = UiTheme.Ink;
                b.FlatAppearance.BorderSize = 2;
            }
            _segProgress = new SegmentedProgress
            {
                FilledColor = UiTheme.CyanDeep,
                CurrentColor = UiTheme.PrimaryColor,
                SegmentCount = 1,
                FilledCount = 0,
                CurrentIndex = -1
            };
            Controls.Add(_segProgress);

            _pnlBoardWrap = new BorderedPanel { FillColor = UiTheme.Surface };
            Controls.Add(_pnlBoardWrap);
            _pnlBoardWrap.Controls.Add(_gridBoard);
            _gridBoard.BorderStyle = BorderStyle.None;

            _gridBoard.Dock = DockStyle.None;
            _pnlBoardWrap.Controls.Add(_lblBoard);
            _lblBoard.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblBoard.Location = new Point(12, 8);

            _gridBoard.ShowCellToolTips = false;
            _gridBoard.EditMode = DataGridViewEditMode.EditProgrammatically;
        }

        private void PlayerGameForm_Load(object sender, EventArgs e)
        {
            if (DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            LayoutPlayArea();
            Poll();
            _pollTimer.Start();
            _uiTimer.Start();
        }

        private void PlayerGameForm_Resize(object sender, EventArgs e)
        {
            LayoutPlayArea();
        }

        private void PlayerGameForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            _pollTimer.Stop();
            _uiTimer.Stop();
        }

        private void pollTimer_Tick(object sender, EventArgs e)
        {
            Poll();
        }

        private void uiTimer_Tick(object sender, EventArgs e)
        {
            UiTick();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_kicked || _runCompleted || _sessionFinished)
            {
                Close();
                return;
            }

            NextClicked();
        }

        private void LayoutPlayArea()
        {
            if (!_layoutReady) return;
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0) return;
            int W = ClientSize.Width;
            int H = ClientSize.Height;
            const int M = 48;
            int rightW = Math.Max(300, W / 4);
            int rightX = W - M - rightW;
            int leftX = M;
            int leftW = rightX - 40 - leftX;

            int infoW = TextRenderer.MeasureText(
            _lblQuestionInfo.Text, _lblQuestionInfo.Font).Width + 16;
            infoW = Math.Max(120, Math.Min(infoW, leftW - 180));

            _lblQuestionInfo.BackColor = Color.Transparent;
            _lblQuestionInfo.AutoSize = false;
            _lblQuestionInfo.AutoEllipsis = true;
            _lblQuestionInfo.Size = new Size(infoW, 28);
            _lblQuestionInfo.Location = new Point(leftX, 26);

            _segProgress.Location = new Point(leftX + infoW, 36);
            _segProgress.Size = new Size(Math.Max(80, leftW - infoW), 18);

            _lblTotalTime.AutoSize = false;
            _lblTotalTime.Size = new Size(150, 34);
            _lblTotalTime.TextAlign = ContentAlignment.MiddleLeft;
            _lblTotalTime.Location = new Point(rightX, 20);

            _lblStatus.Visible = true;
            _lblStatus.AutoSize = false;
            _lblStatus.AutoEllipsis = true;
            _lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            _lblStatus.Size = new Size(Math.Max(80, rightW - 160), 24);
            _lblStatus.Location = new Point(rightX + 160, 30);

            int questionTop = 84;
            int questionH = (int)(H * 0.23);
            _pnlQuestion.Location = new Point(leftX, questionTop);
            _pnlQuestion.Size = new Size(leftW, questionH);
            _rtbQuestion.Dock = DockStyle.None;
            _rtbQuestion.Location = new Point(20, 16);
            _rtbQuestion.Size = new Size(leftW - 40, Math.Max(40, questionH - 64));
            if (_currentQuestion != null) SetQuestionText(_currentQuestion.QuestionText);
            if (_lblPerQuestionTime.Parent != _pnlQuestion) _pnlQuestion.Controls.Add(_lblPerQuestionTime);
            _lblPerQuestionTime.BackColor = Color.Transparent;
            _lblPerQuestionTime.Location = new Point(22, questionH - 34);
            _lblPerQuestionTime.Visible = false;
            _progress.Location = new Point(leftX, questionTop + questionH + 12);
            _progress.Size = new Size(leftW, 14);

            int optGap = 18;
            int optH = (int)(H * 0.125);
            int optionsTop = questionTop + questionH + 34;
            int optW = (leftW - optGap) / 2;
            for (int i = 0; i < 4; i++)
            {
                if (_btnOptions[i] == null) continue;
                _btnOptions[i].Location = new Point(leftX + (i % 2) * (optW + optGap),
                    optionsTop + (i / 2) * (optH + optGap));
                _btnOptions[i].Size = new Size(optW, optH);
            }

            int feedbackH = 84;
            int feedbackY = optionsTop + 2 * optH + optGap + 22;
            if (_pnlFeedback.Visible)
            {
                _pnlFeedback.Location = new Point(leftX, feedbackY);
                _pnlFeedback.Size = new Size(leftW, feedbackH);
                if (_feedbackCoin != null)
                    _feedbackCoin.Location = new Point(18, (feedbackH - 30) / 2);
                _lblFeedback.Location = new Point(60, 10);
                _lblFeedback.Size = new Size(leftW - 72, feedbackH - 20);
            }

            int boardH = feedbackY - questionTop;
            _pnlBoardWrap.Location = new Point(rightX, questionTop);
            _pnlBoardWrap.Size = new Size(rightW, boardH);
            _lblBoard.Location = new Point(16, 12);
            _gridBoard.Location = new Point(12, 48);
            _gridBoard.Size = new Size(rightW - 24, boardH - 60);
            _pnlDivider.Visible = false;

            _pnlEnd.Visible = _recapShown;
            if (_recapShown)
            {
                _pnlEnd.Location = new Point(rightX, feedbackY);
                _pnlEnd.Size = new Size(rightW, 130);
                _lblRecap.Size = new Size(rightW - 20, 114);
            }

            _btnNext.Location = new Point(rightX, feedbackY + (_recapShown ? 142 : 10));
            _btnNext.Size = new Size(rightW, 64);

            FitQuestionFont();
            FitOptionFonts();
        }

        private void FitQuestionFont()
        {
            if (_currentQuestion == null || _rtbQuestion == null) return;
            string text = _rtbQuestion.Text;
            if (string.IsNullOrEmpty(text)) return;
            int availW = Math.Max(50, _pnlQuestion.ClientSize.Width - 24);
            int availH = Math.Max(30, _pnlQuestion.ClientSize.Height - 20);
            float[] sizes = { 20f, 18f, 16f, 15f, 14f, 13f, 12f, 11f, 10f, 9f };
            float chosen = 9f;
            foreach (float sz in sizes)
            {

                var f = UiTheme.BodyFont(sz);
                var measured = TextRenderer.MeasureText(text, f, new Size(availW, int.MaxValue),
                    TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);
                if (measured.Height <= availH && measured.Width <= availW) { chosen = sz; break; }
            }

            _rtbQuestion.Font = UiTheme.BodyFont(chosen);
            if (_currentQuestion != null) SetQuestionText(_currentQuestion.QuestionText);
        }

        private void FitOptionFonts()
        {
            foreach (var btn in _btnOptions)
            {
                if (btn == null || string.IsNullOrEmpty(btn.Text)) continue;
                float chosen = 10f;
                for (float sz = 12f; sz >= 10f; sz -= 1f)
                {
                    var f = UiTheme.BodyFont(sz);
                    var measured = TextRenderer.MeasureText(btn.Text, f,
                        new Size(Math.Max(40, btn.Width - 24), int.MaxValue),
                        TextFormatFlags.WordBreak);
                    if (measured.Height <= btn.Height - 12) { chosen = sz; break; }
                    chosen = sz;
                }
                btn.Font = UiTheme.BodyFont(chosen);
            }
        }

        private static string FormatDuration(long ms)
        {
            var ts = TimeSpan.FromMilliseconds(ms);
            return string.Format("{0:D2}:{1:D2}", (int)ts.TotalMinutes, ts.Seconds);
        }

        private void Poll()
        {
            try
            {
                Quiz quiz;
                bool playerExists;
                if (_serverMode)
                {
                    // Satu request state menggantikan dua query polling
                    // lama; quiz null = dihapus host, player null = kick.
                    try
                    {
                        var state = LanClient.GetState();
                        if (_pollTimer.Interval != 200) _pollTimer.Interval = 200;
                        if (_hostOffline)
                        {
                            _hostOffline = false;
                            _lblStatus.Text = _statusBeforeOffline;
                        }
                        quiz = state.Quiz;
                        playerExists = state.Player != null;
                        if (state.QuestionCount > 0) _totalQuestions = state.QuestionCount;
                    }
                    catch (LanException ex) when (ex.Code == "token_invalid")
                    {
                        ShowSessionInvalid();
                        return;
                    }
                    catch (LanException ex)
                    {
                        // Host mati/lambat: beri tahu player dan
                        // perlambat polling supaya UI tidak tersendat
                        // menunggu timeout tiap 200 ms.
                        ErrorLog.Write("PlayerGameForm.Poll.Server", ex);
                        if (!_hostOffline)
                        {
                            _statusBeforeOffline = _lblStatus.Text;
                            _hostOffline = true;
                        }
                        _lblStatus.Text = "Tidak tersambung ke host, mencoba lagi...";
                        _pollTimer.Interval = 1500;
                        return;
                    }
                }
                else
                {
                    quiz = DatabaseService.GetQuizById(_quizId);
                    playerExists = quiz == null
                        || DatabaseService.GetPlayerById(_playerId) != null;
                }
                if (quiz == null)
                {
                    _kicked = true;
                    _inWaiting = false;
                    _pollTimer.Stop();
                    _uiTimer.Stop();
                    _totalWatch.Stop();
                    LockOptions();
                    ShowExitButton();
                    _lblStatus.Text = "Quiz tidak ditemukan lagi.";
                    SetFeedbackVisible(true);
                    _lblFeedback.ForeColor = UiTheme.Curtain;
                    _lblFeedback.Text = "Quiz ini sudah dihapus oleh host.";
                    return;
                }

                if (!_kicked && !playerExists)
                {
                    _kicked = true;
                    _inWaiting = false;
                    _pollTimer.Stop();
                    _uiTimer.Stop();
                    _totalWatch.Stop();
                    LockOptions();
                    ShowExitButton();
                    _lblStatus.Text = "Kamu telah dikeluarkan oleh host.";
                    SetFeedbackVisible(true);
                    _lblFeedback.ForeColor = UiTheme.Curtain;
                    _lblFeedback.Text = "Host mengeluarkanmu dari quiz ini. Hubungi host bila ini keliru.";
                    return;
                }
                if (_kicked) return;

                if (quiz.Status == "Lobby")
                {

                    _lblStatus.Text = "Di lobby sebagai " + _nickname;
                    if (!_inWaiting) ShowWaiting();
                }
                else if (quiz.Status == "Live")
                {
                    if (_inWaiting)
                    {

                        _inWaiting = false;
                        if (!_runCompleted)
                        {
                            if (_currentQuestion != null) RestoreRunView();
                            else if (!_runStarted) StartRun();
                        }
                    }
                    else if (!_runStarted) StartRun();
                    if (_runCompleted)
                        _lblStatus.Text = "Kamu sudah selesai — menunggu host mengakhiri sesi...";
                }
                else if (quiz.Status == "Finished")
                {
                    if (_inWaiting)
                    {

                        _inWaiting = false;
                        if (!_runStarted)
                            _rtbQuestion.Text = "Sesi quiz sudah berakhir. Hasil akhir ada di rekap di kolom kanan.";
                    }
                    _lblStatus.Text = "Quiz selesai!";
                    if (_totalStarted && !_totalFinalMs.HasValue && _runCompleted)
                        _totalFinalMs = _totalWatch.ElapsedMilliseconds;
                    _totalWatch.Stop();
                    LockOptions();
                    _sessionFinished = true;
                    ShowExitButton();
                    if (!_recapShown) ShowRecap();
                    _pollTimer.Stop();
                    _uiTimer.Stop();
                }
            }
            catch (Exception ex) { ErrorLog.Write("PlayerGameForm.Poll", ex); }
        }

        // Token tidak dikenal server: server host restart, host logout,
        // atau nickname ini gabung lagi dari PC lain (token lama dicabut).
        private void ShowSessionInvalid()
        {
            if (_kicked) return;
            _kicked = true;
            _inWaiting = false;
            _pollTimer.Stop();
            _uiTimer.Stop();
            _totalWatch.Stop();
            LockOptions();
            ShowExitButton();
            _lblStatus.Text = "Sesi player tidak berlaku lagi.";
            SetFeedbackVisible(true);
            _lblFeedback.ForeColor = UiTheme.Curtain;
            _lblFeedback.Text = "Server host tidak mengenali sesi ini (host restart/logout, " +
                "atau nickname ini gabung dari PC lain). Kembali ke menu lalu gabung ulang " +
                "memakai kode lobby.";
        }

        private bool HasMoreQuestions()
        {
            if (_serverMode) return _answeredCount < _totalQuestions;
            return FindNextUnanswered(_currentIdx + 1) >= 0;
        }


        private void SetFeedbackVisible(bool visible)
        {
            if (_pnlFeedback.Visible == visible) return;
            _pnlFeedback.Visible = visible;
            LayoutPlayArea();
        }

        private void ShowWaiting()
        {
            _inWaiting = true;
            _lblQuestionInfo.Text = "Menunggu host memulai sesi";
            _rtbQuestion.Font = UiTheme.BodyFont(15f, FontStyle.Bold);
            _rtbQuestion.Text = "Menunggu host memulai sesi...\n\n" +
                "Kamu sudah masuk lobby sebagai " + _nickname + ".\n" +
                "Soal akan muncul otomatis begitu host menekan tombol Mulai Quiz — tidak perlu memuat ulang.";
            foreach (var b in _btnOptions) if (b != null) b.Visible = false;
            _btnNext.Visible = false;
            _lblPerQuestionTime.Text = "";
            _progress.Fraction = 0f;
            if (_segProgress != null)
            {
                int total = _serverMode
                ? _totalQuestions
                : DatabaseService.GetQuestions(_quizId).Count;
                _segProgress.SegmentCount = Math.Max(1, total);
                _segProgress.FilledCount = 0;
                _segProgress.CurrentIndex = -1;
            }
            if (!_totalFinalMs.HasValue) _lblTotalTime.Text = "00:00";
            SetFeedbackVisible(false);
            LayoutPlayArea();
        }

        private void RestoreRunView()
        {
            if (_currentQuestion == null) { StartRun(); return; }
            if (!_answeredCurrent) { DisplayQuestion(_currentQuestion, _currentIdx); return; }
            foreach (var b in _btnOptions) if (b != null) b.Visible = true;
            SetFeedbackVisible(true);
            _btnNext.Text = HasMoreQuestions() ? "Soal Berikutnya" : "Selesai";
            _btnNext.Visible = true;
            LayoutPlayArea();
        }

        private void RefreshBoard()
        {
            _gridBoard.Rows.Clear();
            var rows = _serverMode
            ? LanClient.GetLeaderboard()
            : DatabaseService.GetLeaderboard(_quizId);
            foreach (var row in rows)
                _gridBoard.Rows.Add(row.Nickname, row.TotalScore, row.CorrectCount + "/" + row.AnsweredCount);

            _gridBoard.CurrentCell = null;
            _gridBoard.ClearSelection();
        }


        private void StartRun()
        {
            if (_serverMode)
            {
                // Soal diminta satu per satu ke server; cap waktu
                // sajian dicatat server saat soal ini dikirim.
                var next = LanClient.GetNextQuestion();
                _totalQuestions = next.Total;
                _answeredCount = next.AnsweredCount;
                if (next.Total == 0)
                {
                    _lblStatus.Text = "Quiz belum punya soal.";
                    return;
                }
                _runStarted = true;
                if (next.Question == null)
                {
                    CompleteRun(false);
                    return;
                }
                DisplayQuestion(next.Question, next.Index);
                return;
            }

            var questions = DatabaseService.GetQuestions(_quizId);
            if (questions.Count == 0)
            {
                _lblStatus.Text = "Quiz belum punya soal.";
                return;
            }
            _sequence = QuestionShuffler.Shuffle(questions, _quizId, _playerId);
            _answeredIds = new HashSet<int>(DatabaseService.GetAnsweredQuestionIds(_playerId));
            _totalQuestions = _sequence.Count;
            _answeredCount = _answeredIds.Count;
            _runStarted = true;

            int idx = FindNextUnanswered(0);
            if (idx < 0)
            {

                CompleteRun(false);
                return;
            }
            DisplayQuestion(_sequence[idx], idx);
        }

        private int FindNextUnanswered(int fromIdx)
        {
            if (_sequence == null) return -1;
            for (int i = Math.Max(0, fromIdx); i < _sequence.Count; i++)
                if (!_answeredIds.Contains(_sequence[i].QuestionId)) return i;
            for (int i = 0; i < Math.Min(fromIdx, _sequence.Count); i++)
                if (!_answeredIds.Contains(_sequence[i].QuestionId)) return i;
            return -1;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct PARAFORMAT
        {
            public int cbSize;
            public uint dwMask;
            public short wNumbering;
            public short wEffects;
            public int dxStartIndent;
            public int dxRightIndent;
            public int dxOffset;
            public short wAlignment;
            public short cTabCount;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
            public int[] rgxTabs;
        }

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, ref PARAFORMAT lParam);


        private void SetQuestionText(string raw)
        {
            _rtbQuestion.Clear();
            if (string.IsNullOrEmpty(raw)) return;
            Font baseFont = _rtbQuestion.Font;
            string[] parts = raw.Split(new[] { "**" }, StringSplitOptions.None);
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i].Length == 0) continue;
                _rtbQuestion.SelectionFont = i % 2 == 1
                    ? UiTheme.BodyFont(baseFont.Size, FontStyle.Bold)
                    : baseFont;
                _rtbQuestion.AppendText(parts[i]);
            }
            _rtbQuestion.SelectAll();
            _rtbQuestion.RightMargin = 0;
            var pf = new PARAFORMAT();
            pf.rgxTabs = new int[32];
            pf.cbSize = Marshal.SizeOf(pf);
            pf.dwMask = 0x00000008; // PFM_ALIGNMENT
            pf.wAlignment = 4;      // PFA_JUSTIFY
            SendMessage(_rtbQuestion.Handle, 0x0447, (IntPtr)4, ref pf); // EM_SETPARAFORMAT, SCF_ALL
        }

        private void DisplayQuestion(Question q, int idx)
        {
            
            _currentIdx = idx;
            _currentQuestion = q;
            _answeredCurrent = false;

            _lblQuestionInfo.Text = "SOAL " + (idx + 1) + "/" + _totalQuestions;
            _lblStatus.Text = q.Points.ToString("N0") + " poin • " + q.TimeLimitSec + " dtk";
            SetQuestionText(q.QuestionText);
            string[] opts = { q.OptionA, q.OptionB, q.OptionC, q.OptionD };
            string[] letters = { "A", "B", "C", "D" };
            for (int i = 0; i < 4; i++)
            {
                _btnOptions[i].Text = letters[i] + ". " + (opts[i] ?? "").Replace("**", "");

                _btnOptions[i].BackColor = UiTheme.AnswerColors[i];
                _btnOptions[i].Tag = letters[i];
                _btnOptions[i].FlatAppearance.MouseOverBackColor = UiTheme.AnswerColors[i];
                _btnOptions[i].FlatAppearance.MouseDownBackColor = UiTheme.AnswerColors[i];
                _btnOptions[i].ForeColor = Color.White;
                _btnOptions[i].Enabled = true;

                _btnOptions[i].Visible = true;
            }
            _lblFeedback.Text = "";

            SetFeedbackVisible(false);
            _btnNext.Visible = false;
            FitQuestionFont();
            FitOptionFonts();

            _progress.Fraction = 1f;
            if (_segProgress != null && _totalQuestions > 0)
            {
                _segProgress.SegmentCount = _totalQuestions;
                _segProgress.FilledCount = _answeredCount;
                _segProgress.CurrentIndex = idx;
            }
            _lblPerQuestionTime.Text = "Waktu soal ini: 0 dtk (batas " + q.TimeLimitSec + " dtk)";
            _lblPerQuestionTime.ForeColor = UiTheme.Ink;

            _questionWatch.Restart();

            if (!_totalStarted)
            {
                _totalWatch.Start();
                _totalStarted = true;
            }

            LayoutPlayArea();
        }

        private void UiTick()
        {
            if (_totalStarted && !_runCompleted)
                _lblTotalTime.Text = FormatDuration(_totalWatch.ElapsedMilliseconds);
            else if (_totalFinalMs.HasValue)
                _lblTotalTime.Text = FormatDuration(_totalFinalMs.Value);

            if (_inWaiting) return;
            if (_currentQuestion == null || _answeredCurrent || _runCompleted || _kicked) return;
            long elapsed = _questionWatch.ElapsedMilliseconds;
            int limitMs = _currentQuestion.TimeLimitSec * 1000;
            int remaining = (int)Math.Max(0, limitMs - elapsed);
            _progress.Fraction = limitMs > 0 ? remaining / (float)limitMs : 0f;

            long sec = elapsed / 1000;
            if (elapsed > limitMs)
            {
                _lblPerQuestionTime.Text = "Waktu soal ini: " + sec + " dtk (lewat batas " + _currentQuestion.TimeLimitSec + " dtk)";
                _lblPerQuestionTime.ForeColor = UiTheme.Curtain;
            }
            else
            {
                _lblPerQuestionTime.Text = "Waktu soal ini: " + sec + " dtk (batas " + _currentQuestion.TimeLimitSec + " dtk)";
                _lblPerQuestionTime.ForeColor = UiTheme.Ink;
            }
        }

        private void OptionClicked(object sender, EventArgs e)
        {
            if (_answeredCurrent || _currentQuestion == null || _runCompleted || _kicked || _sessionFinished) return;
            var btn = (Button)sender;
            string selected = btn.Tag.ToString();
            _answeredCurrent = true;
            _questionWatch.Stop();
            int elapsed = (int)Math.Min(_questionWatch.ElapsedMilliseconds, int.MaxValue);
            LockOptions();

            try
            {
                AnswerResult result;
                string explanation;
                int responseMs;
                if (_serverMode)
                {
                    // Skor/streak dihitung server dari cap waktu soal
                    // disajikan; kunci dan penjelasan baru datang di
                    // respons ini, sesudah menjawab.
                    var submitted = LanClient.SubmitAnswer(_currentQuestion.QuestionId, selected);
                    result = submitted.Result;
                    explanation = submitted.Explanation;
                    responseMs = submitted.ResponseMs;
                }
                else
                {
                    var me = DatabaseService.GetPlayerById(_playerId);
                    if (me == null) { Poll(); return; }
                    result = DatabaseService.SubmitAnswer(me, _currentQuestion, selected, elapsed);
                    explanation = _currentQuestion.Explanation;
                    responseMs = elapsed;
                }
                _answeredIds.Add(_currentQuestion.QuestionId);
                _answeredCount++;

                int correctIdx = "ABCD".IndexOf(result.CorrectOption[0]);
                int selectedIdx = "ABCD".IndexOf(selected[0]);
                for (int i = 0; i < _btnOptions.Length; i++)
                {
                    if (i == correctIdx)
                    {
                        _btnOptions[i].BackColor = UiTheme.Success;
                        _btnOptions[i].ForeColor = Color.White;
                    }
                    else
                    {
                        _btnOptions[i].BackColor =
                            ControlPaint.Dark(UiTheme.AnswerColors[i], 0.55f);
                        _btnOptions[i].ForeColor = Color.FromArgb(200, 200, 200);
                    }
                    _btnOptions[i].FlatAppearance.MouseOverBackColor = _btnOptions[i].BackColor;
                    _btnOptions[i].FlatAppearance.MouseDownBackColor = _btnOptions[i].BackColor;
                }
                if (!result.IsCorrect && selectedIdx >= 0)
                    _btnOptions[selectedIdx].BackColor = UiTheme.Curtain;

                if (result.IsCorrect)
                {
                    _lblFeedback.ForeColor = UiTheme.Success;
                    _lblFeedback.Text = "BENAR! +" + result.PointsEarned + " poin" +
                        (result.CurrentStreak >= 3 ? "  (streak " + result.CurrentStreak + (responseMs <= _currentQuestion.TimeLimitSec * 1000 ? " — termasuk bonus streak!)" : ")") : "") +
                            "\n" + (string.IsNullOrEmpty(explanation) ? "" : "Penjelasan: " + explanation);
                }
                else
                {
                    _lblFeedback.ForeColor = UiTheme.Curtain;
                    _lblFeedback.Text = "Salah. Jawaban benar: " + result.CorrectOption +
                        "\n" + (string.IsNullOrEmpty(explanation) ? "" : "Penjelasan: " + explanation);
                }

                _btnNext.Text = HasMoreQuestions() ? "Soal Berikutnya" : "Selesai";
                _btnNext.Visible = true;
            }
            catch (Exception ex)
            {
                // Kick / quiz dihapus / token dicabut: biar Poll yang
                // menampilkan keadaan akhirnya.
                if (ex is LanException lanEx
                    && (lanEx.Code == "kicked" || lanEx.Code == "quiz_gone"
                        || lanEx.Code == "token_invalid"))
                {
                    Poll();
                    return;
                }
                bool alreadySaved = false;
                if (_serverMode)
                {
                    alreadySaved = ex is LanException savedEx
                        && savedEx.Code == "already_answered";
                }
                else
                {
                    try
                    {
                        alreadySaved = DatabaseService
                            .GetAnsweredQuestionIds(_playerId)
                            .Contains(_currentQuestion.QuestionId);
                    }
                    catch
                    {
                        // Database masih bermasalah; perlakukan sebagai belum tersimpan.
                    }
                }

                _lblFeedback.ForeColor = UiTheme.Curtain;

                if (alreadySaved)
                {
                    if (_answeredIds.Add(_currentQuestion.QuestionId))
                        _answeredCount++;
                    _lblFeedback.Text = "Jawaban sudah tersimpan. Lanjut ke soal berikutnya.";
                    _btnNext.Text = HasMoreQuestions()
                        ? "Soal Berikutnya"
                        : "Selesai";
                    _btnNext.Visible = true;
                }
                else
                {
                    _answeredCurrent = false;
                    foreach (var b in _btnOptions) b.TabStop = true;
                    _questionWatch.Start();
                    _lblFeedback.Text = "Gagal mengirim jawaban: " + ex.Message +
                        "\nKlik lagi jawabanmu untuk mencoba ulang.";
                }
            }

            SetFeedbackVisible(true);
        }

        private void NextClicked()
        {
            _btnNext.Visible = false;
            // Leaderboard hanya refresh di sini, sama seperti aturan
            // lama (AUD-027), di kedua mode.
            try
            {
                RefreshBoard();
            }
            catch (Exception ex) { ErrorLog.Write("PlayerGameForm.RefreshBoard", ex); }
            if (_serverMode)
            {
                try
                {
                    var next = LanClient.GetNextQuestion();
                    _totalQuestions = next.Total;
                    _answeredCount = next.AnsweredCount;
                    if (next.Question != null) DisplayQuestion(next.Question, next.Index);
                    else CompleteRun(true);
                }
                catch (LanException ex) when (ex.Code == "kicked"
                    || ex.Code == "quiz_gone" || ex.Code == "token_invalid")
                {
                    Poll();
                }
                catch (Exception ex)
                {
                    ErrorLog.Write("PlayerGameForm.NextClicked", ex);
                    _lblFeedback.ForeColor = UiTheme.Curtain;
                    _lblFeedback.Text = "Gagal memuat soal berikutnya: " + ex.Message +
                        "\nKlik Soal Berikutnya untuk mencoba lagi.";
                    _btnNext.Text = "Soal Berikutnya";
                    _btnNext.Visible = true;
                    SetFeedbackVisible(true);
                }
                return;
            }
            int idx = FindNextUnanswered(_currentIdx + 1);
            if (idx >= 0) DisplayQuestion(_sequence[idx], idx);
            else CompleteRun(true);
        }

        private void CompleteRun(bool recordTime)
        {
            _runCompleted = true;
            if(_segProgress != null && _totalQuestions > 0)
            {
                _segProgress.FilledCount = _totalQuestions;
                _segProgress.CurrentIndex = -1;
            }
            if (recordTime && _totalStarted)
            {
                _totalWatch.Stop();
                _totalFinalMs = _totalWatch.ElapsedMilliseconds;
            }
            LockOptions();
            ShowExitButton();
            _lblStatus.Text = "Kamu sudah menyelesaikan semua soal!";

            SetFeedbackVisible(true);

            Player me;
            List<LeaderboardRow> board;
            if (_serverMode)
            {
                me = LanClient.GetState().Player;
                board = LanClient.GetLeaderboard();
            }
            else
            {
                me = DatabaseService.GetPlayerById(_playerId);
                board = DatabaseService.GetLeaderboard(_quizId);
            }
            LeaderboardRow mine = null;
            foreach (var row in board) if (row.Nickname == _nickname) { mine = row; break; }

            _lblFeedback.ForeColor = UiTheme.CyanDeep;
            _lblFeedback.Text = "SELESAI!\n" +
                "Waktu total pengerjaan: " + (_totalFinalMs.HasValue ? FormatDuration(_totalFinalMs.Value) : "--:--") + "\n" +
                "Skor sementara: " + (me != null ? me.TotalScore : 0) + " poin\n" +
                "Jawaban benar: " + (mine != null ? mine.CorrectCount : 0) + " dari " + (mine != null ? mine.AnsweredCount : 0) + " soal\n" +
                "Menunggu host mengakhiri sesi untuk hasil akhir...";
        }

        private void ShowExitButton()
        {
            _btnNext.Text = "Kembali ke Menu";
            _btnNext.Visible = true;
            _btnNext.BringToFront();
        }

        private void LockOptions()
        {
            // Tetap Enabled supaya teks tidak digambar samar;
            // klik ulang sudah dijaga _answeredCurrent di OptionClicked.
            foreach (var b in _btnOptions) b.TabStop = false;
        }

        private void ShowRecap()
        {
            _recapShown = true;
            List<LeaderboardRow> board;
            Player player;
            if (_serverMode)
            {
                board = LanClient.GetLeaderboard();
                player = LanClient.GetState().Player;
            }
            else
            {
                board = DatabaseService.GetLeaderboard(_quizId);
                player = DatabaseService.GetPlayerById(_playerId);
            }
            int rank = -1;
            LeaderboardRow me = null;
            for (int i = 0; i < board.Count; i++)
            {
                if (board[i].Nickname == _nickname) { rank = i + 1; me = board[i]; break; }
            }

            if (me == null || player == null) return;
            double acc = me.AnsweredCount > 0 ? Math.Round(me.CorrectCount * 100.0 / me.AnsweredCount, 1) : 0;
            _lblRecap.Text = "REKAP PRIBADI\n" +
                "Peringkat: " + rank + " dari " + board.Count + "\n" +
                "Skor akhir: " + player.TotalScore + "\n" +
                "Benar: " + me.CorrectCount + " dari " + me.AnsweredCount + " soal (akurasi " + acc + "%)\n" +
                "Streak terbaik: " + player.BestStreak + "\n" +
                "Total waktu pengerjaan: " + (_totalFinalMs.HasValue ? FormatDuration(_totalFinalMs.Value) : "--:--");
            LayoutPlayArea();
        }
    }
}
