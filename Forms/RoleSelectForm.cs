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
    public partial class RoleSelectForm : Form
    {
        private double _appliedFactor = 1.0;
        public RoleSelectForm()
        {
            InitializeComponent();
            WindowState = FormWindowState.Maximized;
            AutoScroll = true;
            UiTheme.Primary(_btnHost);
            UiTheme.Primary(_btnPlayer);
            UiTheme.Apply(this);
            Spotlights.Attach(this);
            ApplyStageLayout();
            Resize += RoleSelectForm_Resize;
            Load += RoleSelectForm_Load;
        }

        private void ApplyStageLayout()
        {
            _panelContent.BackColor = Color.Transparent;
            _panelContent.Size = new Size(800, 480);

            _lblTitle.Text = "Brainrot";
            _lblTitle.Font = UiTheme.DisplayFont(25F);
            _lblTitle.ForeColor = UiTheme.GoldText;
            _lblTitle.AutoSize = false;
            _lblTitle.BackColor = Color.Transparent;
            _lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            _lblTitle.Location = new Point(200, 6);
            _lblTitle.Size = new Size(400, (int)Math.Ceiling(_lblTitle.Font.Height * 1.4));
            var hdrStar = new PixelStar { Size = new Size(44, 44), Location = new Point(150, 14) };
            _panelContent.Controls.Add(hdrStar);
            var hdrCoin = new CoinIcon { Size = new Size(44, 44), Location = new Point(606, 14) };
            _panelContent.Controls.Add(hdrCoin);
            hdrStar.BringToFront();
            hdrCoin.BringToFront();
            StageLayout.Marquee(_panelContent, 310, 76, 180, 10);

            _lblQuestion.Font = UiTheme.DisplayFont(13F);
            _lblQuestion.ForeColor = UiTheme.CyanDeep;
            _lblQuestion.AutoSize = false;
            _lblQuestion.BackColor = Color.Transparent;
            _lblQuestion.TextAlign = ContentAlignment.MiddleCenter;
            _lblQuestion.Location = new Point(140, 126);
            _lblQuestion.Size = new Size(520, (int)Math.Ceiling(_lblQuestion.Font.Height * 1.4));

            var hostCard = new BorderedPanel
            {
                Location = new Point(28, 176),
                Size = new Size(360, 264),
                FillColor = UiTheme.Surface
            };

            var playerCard = new BorderedPanel
            {
                Location = new Point(412, 176),
                Size = new Size(360, 264),
                FillColor = UiTheme.Surface
            };

            _panelContent.Controls.Add(hostCard);
            _panelContent.Controls.Add(playerCard);
            AddRoleCardContents(hostCard, "HOST", _btnHost, _lblHostDesc, true);
            AddRoleCardContents(playerCard, "PLAYER", _btnPlayer, _lblPlayerDesc, false);
            _btnHost.FlatAppearance.BorderSize = 2;
            _btnPlayer.FlatAppearance.BorderColor = UiTheme.Ink;
            _btnPlayer.FlatAppearance.BorderSize = 2;
        }

        private static void AddRoleCardContents(BorderedPanel card, string role, Button button, Label desc, bool host)
        {
            var lblRole = new Label
            {
                Text = role,
                Font = UiTheme.DisplayFont(11F),
                ForeColor = UiTheme.Muted,
                BackColor = Color.Transparent,
                AutoEllipsis = false,
                Location = new Point(6, 8),
                TextAlign = ContentAlignment.MiddleCenter
            };
            lblRole.Size = new Size(348, (int)Math.Ceiling(lblRole.Font.Height * 1.4));
            card.Controls.Add(lblRole);
            Control icon = host
                ? (Control)new PixelStar { Size = new Size(40, 40) }
                : new CoinIcon { Size = new Size(40, 40) };
            icon.Location = new Point((360 - 40) / 2, 52);
            card.Controls.Add(icon);
            card.Controls.Add(button);
            button.Text = role;
            button.Font = UiTheme.DisplayFont(13F);
            button.Location = new Point(90, 108);
            button.Size = new Size(180, 56);
            card.Controls.Add(desc);
            desc.AutoSize = false;
            desc.Text = host ? "Buat quiz, buka lobby, pantau sesi" : "Gabung lobby & main quiz";
            desc.Font = UiTheme.BodyFont(10.5F);
            desc.ForeColor = UiTheme.Muted;
            desc.BackColor = Color.Transparent;
            desc.TextAlign = ContentAlignment.MiddleCenter;
            desc.Location = new Point(20, 184);
            desc.Size = new Size(320, 48);
        }

        private void _btnHost_Click(object sender, EventArgs e)
        {
            ShellForm.Current.Navigate(new LoginHostForm());
        }

        private void _btnPlayer_Click(object sender, EventArgs e)
        {
            ShellForm.Current.SetRole(AppRole.Player);
            ShellForm.Current.NavigateRoot(new JoinPlayerForm());
        }

        private void RoleSelectForm_Load(object sender, EventArgs e)
        {
            if (DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            CenterContentPanel();
        }

        private void RoleSelectForm_Resize(object sender, EventArgs e)
        {
            CenterContentPanel();
        }

        internal void CenterContentPanel()
        {
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0) return;

            // Panel desain 800x480 di stage 1050x800. Di fullscreen panel
            // diskalakan proporsional (font ikut) supaya komposisi tetap
            // penuh dan rapi, bukan kecil di tengah layar kosong.
            double f = Math.Min(ClientSize.Width / 1050.0, ClientSize.Height / 800.0);
            f = Math.Max(0.75, Math.Min(1.55, f));
            double ratio = f / _appliedFactor;
            if (Math.Abs(ratio - 1.0) > 0.01)
            {
                _panelContent.Scale(new SizeF((float)ratio, (float)ratio));
                _appliedFactor = f;
            }

            int x = Math.Max(0, (ClientSize.Width - _panelContent.Width) / 2);
            int y = Math.Max(0, (ClientSize.Height - _panelContent.Height) / 2);
            _panelContent.Location = new Point(x, y);
            AutoScrollMinSize = _panelContent.Size;
        }
    }
}

