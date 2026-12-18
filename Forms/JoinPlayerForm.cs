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
    public partial class JoinPlayerForm : Form
    {
        public JoinPlayerForm()
        {
            InitializeComponent();
            WindowState = FormWindowState.Maximized;
            UiTheme.Primary(_btnJoin);
            UiTheme.Apply(this);
            ApplyStageLayout();
            _txtCode.KeyDown += JoinField_KeyDown;
            _txtNickname.KeyDown += JoinField_KeyDown;
            StageLayout.HookRelayout(this, LayoutStage);
            Load += JoinPlayerForm_Load;
            LayoutStage();
        }

        private void ApplyStageLayout()
        {
            _panelContent = StageLayout.ReplacePanel(_panelContent, UiTheme.Surface, UiTheme.Ink, 2);
            ReplaceField(ref _txtCode);
            ReplaceField(ref _txtNickname);

            _lblTitle.Font = UiTheme.DisplayFont(17F);
            _lblTitle.ForeColor = UiTheme.GoldText;
            _lblTitle.BackColor = Color.Transparent;
            _lblTitle.AutoSize = false;
            _lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            _lblCode.Font = UiTheme.BodyFont(11F, FontStyle.Bold);
            _lblCode.ForeColor = UiTheme.Muted;
            _lblCode.BackColor = Color.Transparent;
            _lblCode.AutoSize = false;

            _txtCode.Font = UiTheme.BodyFont(14F, FontStyle.Bold);
            _txtCode.MaxLength = 6;
            _txtCode.CharacterCasing = CharacterCasing.Upper;

            _lblNickname.Font = UiTheme.BodyFont(11F, FontStyle.Bold);
            _lblNickname.ForeColor = UiTheme.Muted;
            _lblNickname.BackColor = Color.Transparent;
            _lblNickname.AutoSize = false;

            _txtNickname.Font = UiTheme.BodyFont(12F);
            _txtNickname.MaxLength = 30;

            _btnJoin.Font = UiTheme.DisplayFont(13F);
        }

        private void LayoutStage()
        {
            if (DesignMode || ClientSize.Width <= 0 || ClientSize.Height <= 0) return;
            if (_panelContent == null) return;
            float f = UiScale.FactorOf(this);

            int panelW = StageLayout.S(520, f);
            int colW = StageLayout.S(380, f);
            int colX = (panelW - colW) / 2;
            int inputH = StageLayout.S(54, f);

            int y = StageLayout.S(36, f);
            _lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblTitle.Location = new Point(StageLayout.S(12, f), y);
            _lblTitle.Size = new Size(panelW - StageLayout.S(24, f),
                (int)Math.Ceiling(_lblTitle.Font.Height * 1.4));
            y = _lblTitle.Bottom + StageLayout.S(28, f);

            _lblCode.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblCode.Location = new Point(colX, y);
            _lblCode.Size = new Size(colW, _lblCode.Font.Height + StageLayout.S(4, f));
            y = _lblCode.Bottom + StageLayout.S(6, f);

            PlaceInput(_txtCode, new Rectangle(colX, y, colW, inputH));
            y += inputH + StageLayout.S(24, f);

            _lblNickname.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _lblNickname.Location = new Point(colX, y);
            _lblNickname.Size = new Size(colW, _lblNickname.Font.Height + StageLayout.S(4, f));
            y = _lblNickname.Bottom + StageLayout.S(6, f);

            PlaceInput(_txtNickname, new Rectangle(colX, y, colW, inputH));
            y += inputH + StageLayout.S(32, f);

            _btnJoin.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _btnJoin.Location = new Point(colX, y);
            _btnJoin.Size = new Size(colW, StageLayout.S(56, f));
            y = _btnJoin.Bottom + StageLayout.S(44, f);

            _panelContent.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _panelContent.Size = new Size(panelW, y);
            CenterContentPanel();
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
                    int innerH = tb.Font.Height + 10;
                    tb.Bounds = new Rectangle(12, (bounds.Height - innerH) / 2,
                        bounds.Width - 24, innerH);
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
            _panelContent.Controls.Add(pill);
            txt = new TextBox
            {
                Text = text,
                BorderStyle = BorderStyle.None,
                BackColor = UiTheme.PanelAlt,
                ForeColor = UiTheme.Ink,
                Font = UiTheme.BodyFont(12F),
                Multiline = true,
                WordWrap = false
            };
            pill.Controls.Add(txt);
        }

        private void btnJoin_Click(object sender, EventArgs e)
        {
            Join();
        }

        private void JoinField_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.Handled = true;
            e.SuppressKeyPress = true;
            Join();
        }

        private void Join()
        {
            string code = UiTheme.SingleLine(_txtCode.Text).ToUpperInvariant();
            string nickname = UiTheme.SingleLine(_txtNickname.Text);
            if (code.Length != 6)
            {
                MessageBox.Show("Kode lobby harus 6 karakter.", "Join", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (nickname.Length == 0)
            {
                MessageBox.Show("Nickname wajib diisi.", "Join", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Isi IP host di Pengaturan = mode server lokal: gabung
            // lewat server PC host, file database tidak dibuka sama
            // sekali dari PC player.
            if (LanClient.IsServerMode)
            {
                JoinViaServer(code, nickname);
                return;
            }
            try
            {
                var quiz = DatabaseService.GetQuizByLobbyCode(code);
                if (quiz == null)
                {
                    MessageBox.Show("Kode lobby tidak ditemukan. Periksa lagi kode dari host.",
                        "Join", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (quiz.Status == "Draft")
                {
                    MessageBox.Show("Quiz ditemukan, tapi lobby-nya belum dibuka host.", "Join",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (quiz.Status == "Finished")
                {
                    MessageBox.Show("Quiz ini sudah selesai.", "Join", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var player = DatabaseService.GetPlayerByNickname(quiz.QuizId, nickname);
                if (player != null)
                {
                    if (MessageBox.Show(
                        "Nickname '" + player.Nickname + "' sudah ada di quiz ini.\n\n" +
                        "Lanjutkan sebagai player itu dengan skor dan jawaban sebelumnya?",
                        "Gabung Kembali",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question) != DialogResult.Yes)
                        return;
                }
                else
                {
                    player = DatabaseService.JoinPlayer(quiz.QuizId, nickname);
                }
                if (player == null)
                {
                    MessageBox.Show("Gagal bergabung: data player tidak terbentuk. Coba lagi.",
                        "Join", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (ShellForm.Current == null)
                {
                    MessageBox.Show("Gagal bergabung: jendela utama tidak aktif. Buka ulang aplikasi.",
                        "Join", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    ShellForm.Current.Navigate(new PlayerGameForm(quiz, player));
                }
                catch (Exception navEx)
                {
                    ErrorLog.Write("Join.Navigate", navEx);
                    ShowJoinError(navEx);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Write("Join", ex);
                ShowJoinError(ex);
            }
        }

        private void JoinViaServer(string code, string nickname)
        {
            try
            {
                Quiz quiz;
                Player player;
                try
                {
                    (quiz, player) = LanClient.Join(code, nickname, false);
                }
                catch (LanException ex) when (ex.Code == "nickname_exists")
                {
                    // Sama seperti mode lama: tanya dulu sebelum
                    // melanjutkan player lama dengan skor sebelumnya.
                    if (MessageBox.Show(
                        "Nickname '" + nickname + "' sudah ada di quiz ini.\n\n" +
                        "Lanjutkan sebagai player itu dengan skor dan jawaban sebelumnya?",
                        "Gabung Kembali",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question) != DialogResult.Yes)
                        return;
                    (quiz, player) = LanClient.Join(code, nickname, true);
                }
                if (quiz == null || player == null)
                {
                    MessageBox.Show("Gagal bergabung: data player tidak terbentuk. Coba lagi.",
                        "Join", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (ShellForm.Current == null)
                {
                    MessageBox.Show("Gagal bergabung: jendela utama tidak aktif. Buka ulang aplikasi.",
                        "Join", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                try
                {
                    ShellForm.Current.Navigate(new PlayerGameForm(quiz, player));
                }
                catch (Exception navEx)
                {
                    ErrorLog.Write("Join.Navigate", navEx);
                    ShowJoinError(navEx);
                }
            }
            catch (LanException ex)
            {
                ErrorLog.Write("Join.Server", ex);
                MessageBoxIcon icon = ex.Code == "lobby_not_open"
                    ? MessageBoxIcon.Information
                    : MessageBoxIcon.Warning;
                string message = ex.Message;
                if (ex.Code == "timeout" || ex.Code == "connect_failed" || ex.Code == "io_error")
                {
                    message += "\n\nPeriksa: aplikasi Brainrot di PC host sudah login sebagai Host, " +
                        "IP benar, satu jaringan/hotspot yang sama, dan firewall host mengizinkan " +
                        "Brainrot (Private). Di PC host, profil jaringan hotspot harus Private " +
                        "(Settings > Network & internet > Wi-Fi > nama jaringan > Network profile type), " +
                        "atau izinkan Brainrot di Public lewat Windows Defender Firewall > Allow an app.";
                }
                MessageBox.Show(message, "Join", MessageBoxButtons.OK, icon);
            }
            catch (Exception ex)
            {
                ErrorLog.Write("Join.Server", ex);
                ShowJoinError(ex);
            }
        }


        private static void ShowJoinError(Exception ex)
        {
            if (ex is InvalidOperationException)
            {
                MessageBox.Show(ex.Message, "Join", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (ex is NullReferenceException)
            {
                MessageBox.Show("Gagal bergabung: data quiz atau player tidak lengkap. " +
                    "Pastikan lobby masih dibuka host, lalu coba lagi.",
                    "Join", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Gagal bergabung (" + ex.GetType().Name + "). " +
                    "Coba lagi; bila berlanjut, sampaikan nama error ini.",
                    "Join", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void JoinPlayerForm_Load(object sender, EventArgs e)
        {
            CenterContentPanel();
        }

        internal void CenterContentPanel()
        {
            int x = Math.Max(0, (ClientSize.Width - _panelContent.Width) / 2);
            int y = Math.Max(0, (ClientSize.Height - _panelContent.Height) / 2);
            _panelContent.Location = new Point(x, y);
        }
    }
}
