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
    public partial class QuizEditorForm : Form, ISidebarActionsProvider
    {
        private Quiz _quiz;
        private BorderedPanel _materialPanel;
        private Label _title;
        private MarqueeStrip _marquee;
        public QuizEditorForm() : this(null) { }
        public QuizEditorForm(Quiz quiz)
        {
            _quiz = quiz;
            InitializeComponent();
            WindowState = FormWindowState.Maximized;
            Text = quiz == null ? "Buat Quiz Baru" : "Edit Quiz";
            PopulateFormQuiz();
            UiTheme.Apply(this);
            ApplyStageLayout();
            StageLayout.HookRelayout(this, LayoutStage);
            LayoutStage();
        }

        private void ApplyStageLayout()
        {
            _title = StageLayout.ScreenTitle(this, Text, 20, 12);
            _marquee = StageLayout.Marquee(this, 22, 46, 150, 9);
            ReplaceField(ref _txtHost);
            ReplaceField(ref _txtTitle);
            ReplaceField(ref _txtSubject);
            ReplaceMaterial();

            _lblHost.Location = new Point(20, 72);
            _txtHost.Location = new Point(20, 96);
            _txtHost.Size = new Size(320, 27);
            _txtHost.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _txtHost.BackColor = UiTheme.PanelAlt;

            _lblTitle.Location = new Point(364, 72);
            _txtTitle.Location = new Point(364, 96);
            _txtTitle.Size = new Size(328, 27);
            _txtTitle.BackColor = UiTheme.PanelAlt;

            _lblSubject.Location = new Point(20, 134);
            _txtSubject.Location = new Point(20, 158);
            _txtSubject.Size = new Size(320, 27);
            _txtSubject.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _txtSubject.BackColor = UiTheme.PanelAlt;

            var materialPanel = new BorderedPanel
            {
                Location = new Point(20, 204),
                Size = new Size(664, 214),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                FillColor = UiTheme.Surface
            };
            _materialPanel = materialPanel;
            Controls.Add(materialPanel);
            materialPanel.Controls.Add(_lblMaterialTitle);
            _lblMaterialTitle.Location = new Point(16, 10);
            _lblMaterialTitle.ForeColor = UiTheme.CyanDeep;
            materialPanel.Controls.Add(_btnUpload);
            UiTheme.Accent(_btnUpload);
            _btnUpload.Location = new Point(16, 40);
            _btnUpload.FlatAppearance.BorderColor = UiTheme.Ink;
            _btnUpload.FlatAppearance.BorderSize = 2;
            materialPanel.Controls.Add(_lblMaterialInfo);
            _lblMaterialInfo.Location = new Point(328, 48);
            _lblMaterialInfo.ForeColor = UiTheme.Success;
            materialPanel.Controls.Add(_rtbMaterial.Parent);
            _rtbMaterial.Location = new Point(16, 88);
            _rtbMaterial.Size = new Size(632, 112);
            _rtbMaterial.BackColor = UiTheme.PanelAlt;

            _lblNote.ForeColor = UiTheme.Muted;
        }

        private void LayoutStage()
        {
            if (DesignMode || ClientSize.Width <= 0 || ClientSize.Height <= 0) return;
            if (_materialPanel == null) return;
            float f = UiScale.FactorOf(this);
            int W = ClientSize.Width, H = ClientSize.Height;
            int m = StageLayout.S(20, f);

            if (_title != null)
            {
                _title.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                _title.AutoSize = false;
                int titleW = TextRenderer.MeasureText(_title.Text, _title.Font,
                    new Size(int.MaxValue, int.MaxValue), TextFormatFlags.SingleLine | TextFormatFlags.NoPadding).Width;
                _title.Location = new Point(m, StageLayout.S(16, f));
                _title.Size = new Size(titleW + StageLayout.S(28, f),
                    (int)Math.Ceiling(_title.Font.Height * 1.4));
                if (_marquee != null)
                {
                    _marquee.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                    _marquee.Location = new Point(m + 2, _title.Bottom + StageLayout.S(4, f));
                    _marquee.BringToFront();
                }
            }

            int gap = StageLayout.S(24, f);
            int colW = (W - 2 * m - gap) / 2;

            colW = Math.Max(140, Math.Min(StageLayout.S(640, f), colW));
            int colB = m + colW + gap;
            int inputH = StageLayout.S(44, f);

            _lblHost.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblHost.Location = new Point(m, StageLayout.S(84, f));
            PlaceInput(_txtHost, new Rectangle(m, StageLayout.S(108, f), colW, inputH));
            _lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblTitle.Location = new Point(colB, StageLayout.S(84, f));
            PlaceInput(_txtTitle, new Rectangle(colB, StageLayout.S(108, f), colW, inputH));
            _lblSubject.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblSubject.Location = new Point(m, StageLayout.S(164, f));
            PlaceInput(_txtSubject, new Rectangle(m, StageLayout.S(188, f), colW, inputH));

            int panelTop = StageLayout.S(248, f);
            int noteReserve = StageLayout.S(40, f);
            _materialPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _materialPanel.Location = new Point(m, panelTop);

            _materialPanel.Size = new Size(W - 2 * m, Math.Max(StageLayout.S(90, f), H - panelTop - noteReserve));
            _btnUpload.Bounds = new Rectangle(StageLayout.S(16, f), StageLayout.S(40, f),
                StageLayout.S(420, f), StageLayout.S(48, f));
            _lblMaterialInfo.Location = new Point(StageLayout.S(448, f), StageLayout.S(56, f));
            PlaceInput(_rtbMaterial, new Rectangle(StageLayout.S(16, f), StageLayout.S(104, f),
                Math.Max(100, _materialPanel.ClientSize.Width - StageLayout.S(32, f)),
                Math.Max(40, _materialPanel.ClientSize.Height - StageLayout.S(104, f) - StageLayout.S(16, f))));

            _lblNote.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblNote.Location = new Point(m, _materialPanel.Bottom + StageLayout.S(8, f));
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

        private void ReplaceMaterial()
        {
            string text = _rtbMaterial.Text;
            Control oldWrap = _rtbMaterial.Parent;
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
            _rtbMaterial = new RichTextBox
            {
                Text = text,
                BorderStyle = BorderStyle.None,
                BackColor = UiTheme.PanelAlt,
                ForeColor = UiTheme.Ink,
                Font = UiTheme.BodyFont(11F)
            };
            pill.Controls.Add(_rtbMaterial);
        }

        public IReadOnlyList<SidebarAction> GetSidebarActions()
        {
            return new List<SidebarAction>
            {
                new SidebarAction("Simpan Quiz", () => btnSave_Click(this, EventArgs.Empty), SidebarActionKind.Primary),
                new SidebarAction("Batal", () => btnCancel_Click(this, EventArgs.Empty))
            };
        }

        private void PopulateFormQuiz()
        {
            var quiz = _quiz;
            _txtHost.Text = quiz != null ? (quiz.HostName ?? "") : "";
            _txtTitle.Text = quiz != null ? (quiz.Title ?? "") : "";
            _txtSubject.Text = quiz != null ? (quiz.Subject ?? "") : "";

            _lblMaterialInfo.Text = quiz != null && quiz.MaterialText != null
                ? (quiz.MaterialTitle ?? "Materi tersimpan") + " | " + quiz.MaterialText.Length + " karakter"
                : "Belum ada materi. Upload file atau tempel teks langsung di bawah.";
            _lblMaterialInfo.Tag = quiz != null ? quiz.MaterialTitle : null;
            _rtbMaterial.Text = quiz != null ? (quiz.MaterialText ?? "") : "";
        }

        private async void _btnUpload_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Filter = "Materi (*.txt;*.pdf;*.docx;*.pptx)|*.txt;*.pdf;*.docx;*.pptx|Dokumen PowerPoint (*.pptx)|*.pptx|Semua file (*.*)|*.*";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                string path = dlg.FileName;
                _btnUpload.Enabled = false;
                Cursor = Cursors.WaitCursor;
                _lblMaterialInfo.Text = "Membaca file materi...";
                try
                {
                    string text = await Task.Run(() => MaterialExtractor.Extract(path));
                    _rtbMaterial.Text = text;
                    _lblMaterialInfo.Text = "File: " + Path.GetFileName(path) + " | " + text.Length + " karakter";
                    _lblMaterialInfo.Tag = Path.GetFileName(path);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Upload Materi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                finally
                {
                    _btnUpload.Enabled = true;
                    Cursor = Cursors.Default;
                }
            }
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
            if (string.IsNullOrWhiteSpace(_txtTitle.Text))
            {
                MessageBox.Show("Judul quiz wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(_txtHost.Text))
            {
                MessageBox.Show("Nama host wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                string materialText = _rtbMaterial.Text;
                if (_quiz == null)
                {
                    var q = new Quiz
                    {
                        HostName = UiTheme.SingleLine(_txtHost.Text),
                        Title = UiTheme.SingleLine(_txtTitle.Text),
                        Subject = UiTheme.SingleLine(_txtSubject.Text),
                        MaterialTitle = _lblMaterialInfo.Tag as string,
                        MaterialText = string.IsNullOrWhiteSpace(materialText) ? null : materialText
                    };
                    DatabaseService.CreateQuiz(q);
                    MessageBox.Show("Quiz dibuat dengan kode lobby: " + q.LobbyCode, "Sukses",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _quiz.HostName = UiTheme.SingleLine(_txtHost.Text);
                    _quiz.Title = UiTheme.SingleLine(_txtTitle.Text);
                    _quiz.Subject = UiTheme.SingleLine(_txtSubject.Text);
                    _quiz.MaterialTitle = _lblMaterialInfo.Tag as string ?? _quiz.MaterialTitle;
                    _quiz.MaterialText = string.IsNullOrWhiteSpace(materialText) ? null : materialText;
                    DatabaseService.UpdateQuiz(_quiz);
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
