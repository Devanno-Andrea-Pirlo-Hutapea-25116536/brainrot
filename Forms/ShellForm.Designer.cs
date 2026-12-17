namespace Brainrot.Forms
{
    partial class ShellForm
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
            _sidebar = new Panel();
            _btnNavExit = new Button();
            _btnBack = new Button();
            _pnlActions = new Panel();
            _btnNavSettings = new Button();
            _lblAppTitle = new Label();
            _panelContent = new Panel();
            _sidebar.SuspendLayout();
            SuspendLayout();
            // 
            // _sidebar
            // 
            _sidebar.Controls.Add(_btnNavExit);
            _sidebar.Controls.Add(_btnBack);
            _sidebar.Controls.Add(_pnlActions);
            _sidebar.Controls.Add(_btnNavSettings);
            _sidebar.Controls.Add(_lblAppTitle);
            _sidebar.Dock = DockStyle.Left;
            _sidebar.Location = new Point(0, 0);
            _sidebar.Name = "_sidebar";
            _sidebar.Size = new Size(230, 650);
            _sidebar.TabIndex = 0;
            // 
            // _btnNavExit
            // 
            _btnNavExit.Font = new Font("Bungee", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _btnNavExit.Location = new Point(12, 592);
            _btnNavExit.Name = "_btnNavExit";
            _btnNavExit.Size = new Size(202, 53);
            _btnNavExit.TabIndex = 3;
            _btnNavExit.Text = "← Keluar";
            _btnNavExit.UseVisualStyleBackColor = true;
            _btnNavExit.Click += btnNavExit_Click;
            // 
            // _btnBack
            // 
            _btnBack.Font = new Font("Bungee", 11.9999981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _btnBack.Location = new Point(12, 12);
            _btnBack.Name = "_btnBack";
            _btnBack.Size = new Size(186, 46);
            _btnBack.TabIndex = 5;
            _btnBack.Text = "← Kembali";
            _btnBack.UseVisualStyleBackColor = true;
            _btnBack.Click += btnBack_Click;
            // 
            // _pnlActions
            // 
            _pnlActions.Location = new Point(0, 127);
            _pnlActions.Name = "_pnlActions";
            _pnlActions.Size = new Size(230, 400);
            _pnlActions.TabIndex = 2;
            // 
            // _btnNavSettings
            // 
            _btnNavSettings.Font = new Font("Bungee", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _btnNavSettings.Location = new Point(12, 533);
            _btnNavSettings.Name = "_btnNavSettings";
            _btnNavSettings.Size = new Size(202, 53);
            _btnNavSettings.TabIndex = 1;
            _btnNavSettings.Text = "PENGATURAN";
            _btnNavSettings.UseVisualStyleBackColor = true;
            _btnNavSettings.Click += btnNavSettings_Click;
            // 
            // _lblAppTitle
            // 
            _lblAppTitle.AutoSize = true;
            _lblAppTitle.Font = new Font("Bungee", 11.9999981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblAppTitle.ForeColor = Color.FromArgb(143, 106, 0);
            _lblAppTitle.Location = new Point(12, 61);
            _lblAppTitle.Name = "_lblAppTitle";
            _lblAppTitle.Size = new Size(111, 41);
            _lblAppTitle.TabIndex = 0;
            _lblAppTitle.Text = "BRAINROT";
            // 
            // _panelContent
            // 
            _panelContent.Dock = DockStyle.Fill;
            _panelContent.Location = new Point(230, 0);
            _panelContent.Name = "_panelContent";
            _panelContent.Size = new Size(854, 650);
            _panelContent.TabIndex = 4;
            // 
            // ShellForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 800);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimumSize = new Size(1024, 680);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            Controls.Add(_panelContent);
            Controls.Add(_sidebar);
            Name = "ShellForm";
            Text = "Brainrot";
            FormClosing += ShellForm_FormClosing;
            Load += ShellForm_Load;
            _sidebar.ResumeLayout(false);
            _sidebar.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel _sidebar;
        private Button _btnBack;
        private Label _lblAppTitle;
        private Button _btnNavSettings;
        private Panel _pnlActions;
        private Button _btnNavExit;
        private Panel _panelContent;
    }
}