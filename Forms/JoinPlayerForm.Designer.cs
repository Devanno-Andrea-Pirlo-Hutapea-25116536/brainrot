namespace Brainrot.Forms
{
    partial class JoinPlayerForm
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
            _lblNickname = new Label();
            _lblCode = new Label();
            _btnJoin = new Button();
            _txtNickname = new TextBox();
            _txtCode = new TextBox();
            _lblTitle = new Label();
            _panelContent.SuspendLayout();
            SuspendLayout();
            // 
            // _panelContent
            // 
            _panelContent.Controls.Add(_lblNickname);
            _panelContent.Controls.Add(_lblCode);
            _panelContent.Controls.Add(_btnJoin);
            _panelContent.Controls.Add(_txtNickname);
            _panelContent.Controls.Add(_txtCode);
            _panelContent.Controls.Add(_lblTitle);
            _panelContent.Location = new Point(0, 0);
            _panelContent.Name = "_panelContent";
            _panelContent.Size = new Size(444, 300);
            _panelContent.TabIndex = 0;
            // 
            // _lblNickname
            // 
            _lblNickname.AutoSize = true;
            _lblNickname.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblNickname.Location = new Point(75, 164);
            _lblNickname.Name = "_lblNickname";
            _lblNickname.Size = new Size(76, 22);
            _lblNickname.TabIndex = 5;
            _lblNickname.Text = "Nickname:";
            // 
            // _lblCode
            // 
            _lblCode.AutoSize = true;
            _lblCode.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblCode.Location = new Point(75, 108);
            _lblCode.Name = "_lblCode";
            _lblCode.Size = new Size(92, 22);
            _lblCode.TabIndex = 4;
            _lblCode.Text = "Kode Lobby:";
            // 
            // _btnJoin
            // 
            _btnJoin.Font = new Font("Bungee", 11.9999981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _btnJoin.Location = new Point(75, 233);
            _btnJoin.Name = "_btnJoin";
            _btnJoin.Size = new Size(295, 55);
            _btnJoin.TabIndex = 3;
            _btnJoin.Text = "GABUNG";
            _btnJoin.UseVisualStyleBackColor = true;
            _btnJoin.Click += btnJoin_Click;
            // 
            // _txtNickname
            // 
            _txtNickname.Font = new Font("Plus Jakarta Sans", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _txtNickname.Location = new Point(75, 189);
            _txtNickname.Name = "_txtNickname";
            _txtNickname.Size = new Size(295, 28);
            _txtNickname.TabIndex = 2;
            // 
            // _txtCode
            // 
            _txtCode.Font = new Font("Plus Jakarta Sans", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _txtCode.Location = new Point(75, 133);
            _txtCode.Name = "_txtCode";
            _txtCode.Size = new Size(295, 28);
            _txtCode.TabIndex = 1;
            // 
            // _lblTitle
            // 
            _lblTitle.Font = new Font("Bungee", 11.9999981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblTitle.Location = new Point(12, 9);
            _lblTitle.Name = "_lblTitle";
            _lblTitle.Size = new Size(420, 52);
            _lblTitle.TabIndex = 0;
            _lblTitle.Text = "GABUNG QUIZ";
            _lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // JoinPlayerForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(444, 300);
            Controls.Add(_panelContent);
            Name = "JoinPlayerForm";
            Text = "JoinPlayerForm";
            _panelContent.ResumeLayout(false);
            _panelContent.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel _panelContent;
        private Label _lblTitle;
        private TextBox _txtCode;
        private TextBox _txtNickname;
        private Button _btnJoin;
        private Label _lblNickname;
        private Label _lblCode;
    }
}