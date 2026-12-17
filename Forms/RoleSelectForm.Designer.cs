namespace Brainrot.Forms
{
    partial class RoleSelectForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            _panelContent = new Panel();
            _lblPlayerDesc = new Label();
            _lblHostDesc = new Label();
            _btnPlayer = new Button();
            _btnHost = new Button();
            _lblQuestion = new Label();
            _lblTitle = new Label();
            _panelContent.SuspendLayout();
            SuspendLayout();
            // 
            // _panelContent
            // 
            _panelContent.Controls.Add(_lblPlayerDesc);
            _panelContent.Controls.Add(_lblHostDesc);
            _panelContent.Controls.Add(_btnPlayer);
            _panelContent.Controls.Add(_btnHost);
            _panelContent.Controls.Add(_lblQuestion);
            _panelContent.Controls.Add(_lblTitle);
            _panelContent.Location = new Point(0, 0);
            _panelContent.Name = "_panelContent";
            _panelContent.Size = new Size(560, 360);
            _panelContent.TabIndex = 0;
            // 
            // _lblPlayerDesc
            // 
            _lblPlayerDesc.AutoSize = true;
            _lblPlayerDesc.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblPlayerDesc.Location = new Point(343, 233);
            _lblPlayerDesc.Name = "_lblPlayerDesc";
            _lblPlayerDesc.Size = new Size(153, 20);
            _lblPlayerDesc.TabIndex = 5;
            _lblPlayerDesc.Text = "Gabung Lobby & Main Quiz";
            // 
            // _lblHostDesc
            // 
            _lblHostDesc.AutoSize = true;
            _lblHostDesc.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblHostDesc.Location = new Point(72, 233);
            _lblHostDesc.Name = "_lblHostDesc";
            _lblHostDesc.Size = new Size(136, 20);
            _lblHostDesc.TabIndex = 4;
            _lblHostDesc.Text = "Buat Quiz, Buka Lobby";
            // 
            // _btnPlayer
            // 
            _btnPlayer.BackColor = Color.FromArgb(255, 210, 63);
            _btnPlayer.FlatAppearance.BorderColor = Color.Black;
            _btnPlayer.FlatAppearance.BorderSize = 2;
            _btnPlayer.FlatStyle = FlatStyle.Flat;
            _btnPlayer.Font = new Font("Bungee", 11.9999981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _btnPlayer.Location = new Point(291, 138);
            _btnPlayer.Name = "_btnPlayer";
            _btnPlayer.Size = new Size(257, 145);
            _btnPlayer.TabIndex = 3;
            _btnPlayer.Text = "Player";
            _btnPlayer.UseVisualStyleBackColor = false;
            _btnPlayer.Click += _btnPlayer_Click;
            // 
            // _btnHost
            // 
            _btnHost.BackColor = Color.FromArgb(255, 210, 63);
            _btnHost.FlatAppearance.BorderColor = Color.Black;
            _btnHost.FlatAppearance.BorderSize = 2;
            _btnHost.FlatStyle = FlatStyle.Flat;
            _btnHost.Font = new Font("Bungee", 11.9999981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _btnHost.Location = new Point(12, 138);
            _btnHost.Name = "_btnHost";
            _btnHost.Size = new Size(257, 145);
            _btnHost.TabIndex = 2;
            _btnHost.Text = "Host";
            _btnHost.UseVisualStyleBackColor = false;
            _btnHost.Click += _btnHost_Click;
            // 
            // _lblQuestion
            // 
            _lblQuestion.AutoSize = true;
            _lblQuestion.Font = new Font("Bungee", 8.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblQuestion.ForeColor = Color.FromArgb(14, 124, 153);
            _lblQuestion.Location = new Point(218, 76);
            _lblQuestion.Name = "_lblQuestion";
            _lblQuestion.Size = new Size(125, 31);
            _lblQuestion.TabIndex = 1;
            _lblQuestion.Text = "Masuk Sebagai:";
            // 
            // _lblTitle
            // 
            _lblTitle.AutoSize = true;
            _lblTitle.Font = new Font("Bungee", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblTitle.ForeColor = Color.FromArgb(143, 106, 0);
            _lblTitle.Location = new Point(216, 40);
            _lblTitle.Name = "_lblTitle";
            _lblTitle.Size = new Size(129, 49);
            _lblTitle.TabIndex = 0;
            _lblTitle.Text = "BRAINROT";
            // 
            // RoleSelectForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(560, 360);
            Controls.Add(_panelContent);
            Name = "RoleSelectForm";
            Text = "RoleSelectForm";
            
            _panelContent.ResumeLayout(false);
            _panelContent.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel _panelContent;
        private Label _lblTitle;
        private Label _lblQuestion;
        private Button _btnHost;
        private Button _btnPlayer;
        private Label _lblHostDesc;
        private Label _lblPlayerDesc;
    }
}