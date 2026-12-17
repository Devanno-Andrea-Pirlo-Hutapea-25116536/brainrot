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
    public partial class QuestionEditForm : Form, ISidebarActionsProvider
    {
        private readonly int _quizId;
        private readonly int _orderNo;
        private readonly Question _existing;
        private BorderedPanel _keyPanel;
        private Label _title;
        private MarqueeStrip _marquee;

        public QuestionEditForm() : this(0, 0, null) { }
        public QuestionEditForm(int quizId, int orderNo) : this(quizId, orderNo, null) { }

        public QuestionEditForm(int quizId, int orderNo, Question existing)
        {
            _quizId = quizId;
            _orderNo = orderNo;
            _existing = existing;
            InitializeComponent();
            WindowState = FormWindowState.Maximized;
            AutoScroll = true;
            Text = existing == null ? "Tambah Soal" : "Edit Soal #" + existing.OrderNo;
            _cmbType.Items.Clear();
            _cmbType.Items.AddRange(new object[] { "MultipleChoice", "FillBlank" });
            _cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            _numDifficulty.Minimum = 1;
            _numDifficulty.Maximum = 3;
            _numDifficulty.Value = 2;
            _numTime.Minimum = 5;
            _numTime.Maximum = 120;
            _numTime.Value = Question.DefaultTimeLimitSec;
            _numPoints.Minimum = 100;
            _numPoints.Maximum = 10000;
            _numPoints.Value = Question.DefaultPoints;
            PopulateFromExisting();
            UiTheme.Apply(this);
            ApplyStageLayout();
            StageLayout.HookRelayout(this, LayoutStage);
            LayoutStage();
        }

        private void ApplyStageLayout()
        {
            _title = StageLayout.ScreenTitle(this, Text, 20, 10);
            _marquee = StageLayout.Marquee(this, 22, 42, 150, 9);

            ReplaceRich(ref _rtbText);
            ReplaceField(ref _txtA);
            ReplaceField(ref _txtB);
            ReplaceField(ref _txtC);
            ReplaceField(ref _txtD);
            ReplaceRich(ref _rtbExplanation);

            _lblType.Location = new Point(20, 64);
            _cmbType.Location = new Point(150, 62);
            _cmbType.BackColor = UiTheme.PanelAlt;
            _lblSource.Location = new Point(390, 64);

            _lblQuestion.Location = new Point(20, 104);
            _rtbText.Location = new Point(20, 126);
            _rtbText.Size = new Size(644, 76);
            _rtbText.BackColor = UiTheme.PanelAlt;

            _lblOptions.Location = new Point(20, 214);
            _lblOptA.Location = new Point(20, 240);
            _txtA.Location = new Point(20, 262);
            _txtA.Size = new Size(312, 27);
            _txtA.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _txtA.BackColor = UiTheme.PanelAlt;
            _lblOptB.Location = new Point(352, 240);
            _lblOptB.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _txtB.Location = new Point(352, 262);
            _txtB.Size = new Size(312, 27);
            _txtB.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _txtB.BackColor = UiTheme.PanelAlt;
            _lblOptC.Location = new Point(20, 300);
            _txtC.Location = new Point(20, 322);
            _txtC.Size = new Size(312, 27);
            _txtC.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _txtC.BackColor = UiTheme.PanelAlt;
            _lblOptD.Location = new Point(352, 300);
            _lblOptD.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _txtD.Location = new Point(352, 322);
            _txtD.Size = new Size(312, 27);
            _txtD.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _txtD.BackColor = UiTheme.PanelAlt;

            var keyPanel = new BorderedPanel
            {
                Location = new Point(20, 362),
                Size = new Size(388, 54),
                FillColor = UiTheme.PanelAlt
            };
            _keyPanel = keyPanel;
            Controls.Add(keyPanel);
            keyPanel.Controls.Add(_lblKey);
            _lblKey.Location = new Point(12, 17);
            keyPanel.Controls.Add(_rbA);
            _rbA.Location = new Point(124, 16);
            keyPanel.Controls.Add(_rbB);
            _rbB.Location = new Point(184, 16);
            keyPanel.Controls.Add(_rbC);
            _rbC.Location = new Point(244, 16);
            keyPanel.Controls.Add(_rbD);
            _rbD.Location = new Point(304, 16);

            _lblHint.AutoSize = false;
            _lblHint.Location = new Point(424, 366);
            _lblHint.Size = new Size(240, 48);
            _lblHint.ForeColor = UiTheme.Muted;

            _lblExplanation.Location = new Point(20, 430);
            _rtbExplanation.Location = new Point(20, 452);
            _rtbExplanation.Size = new Size(644, 87);
            _rtbExplanation.BackColor = UiTheme.PanelAlt;

            _numDifficulty.BackColor = UiTheme.PanelAlt;
            _numTime.BackColor = UiTheme.PanelAlt;
            _numPoints.BackColor = UiTheme.PanelAlt;
        }

        private void LayoutStage()
        {
            if (DesignMode || ClientSize.Width <= 0 || ClientSize.Height <= 0) return;
            if (_keyPanel == null) return;
            float f = UiScale.FactorOf(this);
            int W = ClientSize.Width;
            int H = Math.Max(ClientSize.Height, StageLayout.S(720, f));
            AutoScrollMinSize = new Size(0, H);
            int m = StageLayout.S(20, f);
            int fullW = W - 2 * m;
            int gap = StageLayout.S(20, f);
            int colW = (fullW - gap) / 2;
            int colB = m + colW + gap;
            int inputH = StageLayout.S(44, f);

            if (_title != null)
            {
                _title.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                _title.AutoSize = false;
                int titleW = TextRenderer.MeasureText(_title.Text, _title.Font,
                    new Size(int.MaxValue, int.MaxValue),
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPadding).Width;
                _title.Location = new Point(m, StageLayout.S(10, f));
                _title.Size = new Size(titleW + StageLayout.S(28, f),
                    (int)Math.Ceiling(_title.Font.Height * 1.4));
                if (_marquee != null)
                {
                    _marquee.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                    _marquee.Location = new Point(m + 2, _title.Bottom + StageLayout.S(4, f));
                    _marquee.BringToFront();
                }
            }

            _lblType.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblType.Location = new Point(m, StageLayout.S(84, f));
            _cmbType.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _cmbType.Location = new Point(m, StageLayout.S(108, f));
            _cmbType.Size = new Size(StageLayout.S(320, f), inputH);
            _cmbType.BringToFront();
            _lblSource.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblSource.Location = new Point(m + StageLayout.S(344, f), StageLayout.S(120, f));

            _lblQuestion.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblQuestion.Location = new Point(m, StageLayout.S(168, f));
            PlaceInput(_rtbText, new Rectangle(m, StageLayout.S(192, f), fullW, StageLayout.S(96, f)));

            _lblOptions.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblOptions.Location = new Point(m, StageLayout.S(304, f));
            _lblOptA.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblOptA.Location = new Point(m, StageLayout.S(328, f));
            PlaceInput(_txtA, new Rectangle(m, StageLayout.S(352, f), colW, inputH));
            _lblOptB.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblOptB.Location = new Point(colB, StageLayout.S(328, f));
            PlaceInput(_txtB, new Rectangle(colB, StageLayout.S(352, f), colW, inputH));
            _lblOptC.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblOptC.Location = new Point(m, StageLayout.S(412, f));
            PlaceInput(_txtC, new Rectangle(m, StageLayout.S(436, f), colW, inputH));
            _lblOptD.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblOptD.Location = new Point(colB, StageLayout.S(412, f));
            PlaceInput(_txtD, new Rectangle(colB, StageLayout.S(436, f), colW, inputH));

            _keyPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _keyPanel.Location = new Point(m, StageLayout.S(500, f));
            _keyPanel.Size = new Size(colW, StageLayout.S(64, f));
            _lblKey.Location = new Point(StageLayout.S(16, f), StageLayout.S(8, f));
            int rbStep = Math.Min(StageLayout.S(80, f),
                Math.Max(StageLayout.S(64, f), (colW - StageLayout.S(32, f)) / 4));
            int rbX = colW >= StageLayout.S(440, f) ? StageLayout.S(120, f) : StageLayout.S(16, f);
            _rbA.Location = new Point(rbX, StageLayout.S(32, f));
            _rbB.Location = new Point(rbX + rbStep, StageLayout.S(32, f));
            _rbC.Location = new Point(rbX + 2 * rbStep, StageLayout.S(32, f));
            _rbD.Location = new Point(rbX + 3 * rbStep, StageLayout.S(32, f));

            int hintX = _keyPanel.Right + StageLayout.S(16, f);
            _lblHint.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblHint.Visible = hintX + StageLayout.S(220, f) <= W - m;
            _lblHint.Location = new Point(hintX, StageLayout.S(500, f));
            _lblHint.Size = new Size(StageLayout.S(220, f), StageLayout.S(48, f));

            int diffX = Math.Min(colB + StageLayout.S(260, f), W - m  - StageLayout.S(180, f));
            _lblDifficulty.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblDifficulty.Location = new Point(diffX, StageLayout.S(500, f));
            _numDifficulty.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _numDifficulty.Location = new Point(diffX, StageLayout.S(524, f));
            _numDifficulty.Size = new Size(StageLayout.S(180, f), inputH);
            _numDifficulty.BringToFront();

            int explW = Math.Min(colW + StageLayout.S(120, f),
                Math.Max(StageLayout.S(240, f), fullW - StageLayout.S(400, f)));
            _lblExplanation.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblExplanation.Location = new Point(m, StageLayout.S(580, f));
            PlaceInput(_rtbExplanation, new Rectangle(m, StageLayout.S(604, f), explW, StageLayout.S(96, f)));

            int numX = m + explW + StageLayout.S(20, f);
            _lblTime.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblTime.Location = new Point(numX, StageLayout.S(604, f));
            _numTime.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _numTime.Location = new Point(numX, StageLayout.S(628, f));
            _numTime.Size = new Size(StageLayout.S(180, f), inputH);
            _numTime.BringToFront();
            _lblPoints.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblPoints.Location = new Point(numX + StageLayout.S(200, f), StageLayout.S(604, f));
            _numPoints.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _numPoints.Location = new Point(numX + StageLayout.S(200, f), StageLayout.S(628, f));
            _numPoints.Size = new Size(StageLayout.S(180, f), inputH);
            _numPoints.BringToFront();
            _numPoints.BringToFront();
        }

        private void PlaceInput(TextBoxBase tb, Rectangle bounds)
        {
            Control wrap = tb.Parent;
            InputWrap.SuspendSync = true;
            try
            {
                if (wrap is BorderedPanel)
                {
                    wrap.Bounds = bounds;
                    wrap.BringToFront();
                    if (tb is RichTextBox)
                        tb.Bounds = new Rectangle(12, 8, bounds.Width - 24, bounds.Height - 16);
                    else
                        tb.Bounds = new Rectangle(12, 10, bounds.Width - 24, bounds.Height - 20);
                }
                else
                {
                    tb.Bounds = bounds;
                }
            }
            finally { InputWrap.SuspendSync = false; }
        }

        private void ReplaceField(ref TextBox txt)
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
                Multiline = true,
                WordWrap = false
            };
            pill.Controls.Add(txt);
        }

        private void ReplaceRich(ref RichTextBox rtb)
        {
            string text = rtb.Text;
            Control oldWrap = rtb.Parent;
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
            rtb = new RichTextBox
            {
                Text = text,
                BorderStyle = BorderStyle.None,
                BackColor = UiTheme.PanelAlt,
                ForeColor = UiTheme.Ink,
                Font = UiTheme.BodyFont(11F)
            };
            pill.Controls.Add(rtb);
        }

        public IReadOnlyList<SidebarAction> GetSidebarActions()
        {
            return new List<SidebarAction>
            {
                new SidebarAction("Simpan Soal", () => btnSave_Click(this, EventArgs.Empty), SidebarActionKind.Primary),
                new SidebarAction("Batal", () => btnCancel_Click(this, EventArgs.Empty)),
            };
        }

        private void PopulateFromExisting()
        {
            _lblSource.Text = "Sumber: " + (_existing != null ? _existing.Source : "Manual");
            if (_existing == null)
            {
                _cmbType.SelectedItem = "MultipleChoice";
                return;
            }
            _cmbType.SelectedItem = _existing.QuestionType;
            _rtbText.Text = _existing.QuestionText ?? "";
            _txtA.Text = _existing.OptionA ?? "";
            _txtB.Text = _existing.OptionB ?? "";
            _txtC.Text = _existing.OptionC ?? "";
            _txtD.Text = _existing.OptionD ?? "";
            string correct = _existing.CorrectOption ?? "A";
            _rbA.Checked = correct == "A";
            _rbB.Checked = correct == "B";
            _rbC.Checked = correct == "C";
            _rbD.Checked = correct == "D";
            _rtbExplanation.Text = _existing.Explanation ?? "";
            SetNum(_numDifficulty, _existing.Difficulty);
            SetNum(_numTime, _existing.TimeLimitSec);
            SetNum(_numPoints, _existing.Points);
        }

        private static void SetNum(NumericUpDown n, int value)
        {
            n.Value = Math.Min(n.Maximum, Math.Max(n.Minimum, value));
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Save();
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(_rtbText.Text) ||
                string.IsNullOrWhiteSpace(_txtA.Text) || string.IsNullOrWhiteSpace(_txtB.Text) ||
                string.IsNullOrWhiteSpace(_txtC.Text) || string.IsNullOrWhiteSpace(_txtD.Text))
            {
                MessageBox.Show("Teks soal dan keempat opsi wajib diisi.", "Validasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string correct = _rbB.Checked ? "B" : _rbC.Checked ? "C" : _rbD.Checked ? "D" : "A";
            try
            {
                var q = _existing ?? new Question { QuizId = _quizId, OrderNo = _orderNo, Source = "Manual" };
                q.QuestionText = _rtbText.Text.Trim();
                q.QuestionType = _cmbType.SelectedItem.ToString();
                q.OptionA = UiTheme.SingleLine(_txtA.Text);
                q.OptionB = UiTheme.SingleLine(_txtB.Text);
                q.OptionC = UiTheme.SingleLine(_txtC.Text);
                q.OptionD = UiTheme.SingleLine(_txtD.Text);
                if (!_rbA.Checked && !_rbB.Checked && !_rbC.Checked && !_rbD.Checked)
                {
                    MessageBox.Show("Pilih kunci jawaban A, B, C, atau D dulu.", "Validasi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                q.CorrectOption = correct;
                q.Explanation = string.IsNullOrWhiteSpace(_rtbExplanation.Text) ? null : _rtbExplanation.Text.Trim();
                q.Difficulty = (int)_numDifficulty.Value;
                q.TimeLimitSec = (int)_numTime.Value;
                q.Points = (int)_numPoints.Value;

                if (_existing == null) DatabaseService.AddQuestion(q);
                else DatabaseService.UpdateQuestion(q);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan soal: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
