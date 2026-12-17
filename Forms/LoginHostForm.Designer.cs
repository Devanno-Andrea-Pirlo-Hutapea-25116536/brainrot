namespace Brainrot.Forms
{
    partial class LoginHostForm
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
            _lblError = new Label();
            _btnLogin = new Button();
            _txtPassword = new TextBox();
            _txtUsername = new TextBox();
            _lblCardTitle = new Label();
            _lblTitle = new Label();
            _panelContent.SuspendLayout();
            SuspendLayout();
            // 
            // _panelContent
            // 
            _panelContent.Controls.Add(_lblError);
            _panelContent.Controls.Add(_btnLogin);
            _panelContent.Controls.Add(_txtPassword);
            _panelContent.Controls.Add(_txtUsername);
            _panelContent.Controls.Add(_lblCardTitle);
            _panelContent.Controls.Add(_lblTitle);
            _panelContent.Location = new Point(0, 0);
            _panelContent.Name = "_panelContent";
            _panelContent.Size = new Size(560, 360);
            _panelContent.TabIndex = 0;
            // 
            // _lblError
            // 
            _lblError.AutoSize = true;
            _lblError.Location = new Point(148, 239);
            _lblError.Name = "_lblError";
            _lblError.Size = new Size(0, 15);
            _lblError.TabIndex = 6;
            // 
            // _btnLogin
            // 
            _btnLogin.BackColor = Color.White;
            _btnLogin.Location = new Point(338, 276);
            _btnLogin.Name = "_btnLogin";
            _btnLogin.Size = new Size(75, 23);
            _btnLogin.TabIndex = 5;
            _btnLogin.Text = "Login →";
            _btnLogin.UseVisualStyleBackColor = false;
            _btnLogin.Click += _btnLogin_Click;
            // 
            // _txtPassword
            // 
            _txtPassword.Location = new Point(148, 197);
            _txtPassword.Name = "_txtPassword";
            _txtPassword.PasswordChar = '.';
            _txtPassword.PlaceholderText = "password";
            _txtPassword.Size = new Size(265, 23);
            _txtPassword.TabIndex = 4;
            // 
            // _txtUsername
            // 
            _txtUsername.Location = new Point(148, 159);
            _txtUsername.Name = "_txtUsername";
            _txtUsername.PlaceholderText = "username";
            _txtUsername.Size = new Size(265, 23);
            _txtUsername.TabIndex = 3;
            // 
            // _lblCardTitle
            // 
            _lblCardTitle.AutoSize = true;
            _lblCardTitle.Font = new Font("Bungee", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblCardTitle.Location = new Point(250, 104);
            _lblCardTitle.Name = "_lblCardTitle";
            _lblCardTitle.Size = new Size(61, 33);
            _lblCardTitle.TabIndex = 2;
            _lblCardTitle.Text = "LOGIN";
            // 
            // _lblTitle
            // 
            _lblTitle.AutoSize = true;
            _lblTitle.Font = new Font("Bungee", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblTitle.ForeColor = Color.FromArgb(143, 106, 0);
            _lblTitle.Location = new Point(220, 40);
            _lblTitle.Name = "_lblTitle";
            _lblTitle.Size = new Size(129, 49);
            _lblTitle.TabIndex = 1;
            _lblTitle.Text = "BRAINROT";
            // 
            // LoginHostForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(560, 360);
            Controls.Add(_panelContent);
            Name = "LoginHostForm";
            Text = "LoginHostForm";
            Load += LoginHostForm_Load;
            _panelContent.ResumeLayout(false);
            _panelContent.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel _panelContent;
        private Label _lblTitle;
        private Label _lblCardTitle;
        private TextBox _txtUsername;
        private Button _btnLogin;
        private TextBox _txtPassword;
        private Label _lblError;
    }
}