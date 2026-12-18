namespace Brainrot.Forms
{
    partial class AiSettingsForm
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
            _grpSqlite = new Brainrot.Services.BorderedPanel();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AiSettingsForm));
            _lblPreset = new Label();
            _cmbPreset = new ComboBox();
            _lblBaseUrl = new Label();
            _txtBaseUrl = new TextBox();
            _lblApiKey = new Label();
            _txtApiKey = new TextBox();
            _lblModel = new Label();
            _txtModel = new TextBox();
            _btnTest = new Button();
            _lblResult = new Label();
            _lblDbTitle = new Label();
            _lblDbPath = new Label();
            _txtDbPath = new TextBox();
            _btnTestDb = new Button();
            _lblDbTestStatus = new Label();
            _lblNote = new Label();
            SuspendLayout();
            // 
            // _lblPreset
            // 
            _lblPreset.AutoSize = true;
            _lblPreset.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblPreset.Location = new Point(12, 9);
            _lblPreset.Name = "_lblPreset";
            _lblPreset.Size = new Size(108, 22);
            _lblPreset.TabIndex = 0;
            _lblPreset.Text = "Preset Provider:";
            // 
            // _cmbPreset
            // 
            _cmbPreset.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _cmbPreset.FormattingEnabled = true;
            _cmbPreset.Location = new Point(160, 6);
            _cmbPreset.Name = "_cmbPreset";
            _cmbPreset.Size = new Size(452, 30);
            _cmbPreset.TabIndex = 1;
            _cmbPreset.SelectedIndexChanged += cmbPreset_SelectedIndexChanged;
            // 
            // _lblBaseUrl
            // 
            _lblBaseUrl.AutoSize = true;
            _lblBaseUrl.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblBaseUrl.Location = new Point(12, 61);
            _lblBaseUrl.Name = "_lblBaseUrl";
            _lblBaseUrl.Size = new Size(71, 22);
            _lblBaseUrl.TabIndex = 2;
            _lblBaseUrl.Text = "Base URL:";
            // 
            // _txtBaseUrl
            // 
            _txtBaseUrl.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _txtBaseUrl.Location = new Point(160, 61);
            _txtBaseUrl.Name = "_txtBaseUrl";
            _txtBaseUrl.Size = new Size(452, 24);
            _txtBaseUrl.TabIndex = 3;
            // 
            // _lblApiKey
            // 
            _lblApiKey.AutoSize = true;
            _lblApiKey.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblApiKey.Location = new Point(12, 115);
            _lblApiKey.Name = "_lblApiKey";
            _lblApiKey.Size = new Size(59, 22);
            _lblApiKey.TabIndex = 4;
            _lblApiKey.Text = "API Key:";
            // 
            // _txtApiKey
            // 
            _txtApiKey.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _txtApiKey.Location = new Point(160, 115);
            _txtApiKey.Name = "_txtApiKey";
            _txtApiKey.Size = new Size(452, 24);
            _txtApiKey.TabIndex = 5;
            // 
            // _lblModel
            // 
            _lblModel.AutoSize = true;
            _lblModel.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblModel.Location = new Point(12, 169);
            _lblModel.Name = "_lblModel";
            _lblModel.Size = new Size(54, 22);
            _lblModel.TabIndex = 6;
            _lblModel.Text = "Model:";
            // 
            // _txtModel
            // 
            _txtModel.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _txtModel.Location = new Point(160, 169);
            _txtModel.Name = "_txtModel";
            _txtModel.Size = new Size(452, 24);
            _txtModel.TabIndex = 7;
            // 
            // _btnTest
            // 
            _btnTest.BackColor = Color.FromArgb(255, 210, 63);
            _btnTest.Location = new Point(160, 216);
            _btnTest.Name = "_btnTest";
            _btnTest.Size = new Size(191, 49);
            _btnTest.TabIndex = 8;
            _btnTest.Text = "Test Koneksi AI";
            _btnTest.UseVisualStyleBackColor = false;
            _btnTest.Click += btnTest_Click;
            // 
            // _lblResult
            // 
            _lblResult.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblResult.Location = new Point(357, 216);
            _lblResult.Name = "_lblResult";
            _lblResult.Size = new Size(255, 62);
            _lblResult.TabIndex = 9;
            // 
            // _lblDbTitle
            // 
            _lblDbTitle.AutoSize = true;
            _lblDbTitle.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblDbTitle.Location = new Point(12, 327);
            _lblDbTitle.Name = "_lblDbTitle";
            _lblDbTitle.Size = new Size(74, 22);
            _lblDbTitle.TabIndex = 10;
            _lblDbTitle.Text = "Database:";
            // 
            // _lblDbPath
            // 
            _lblDbPath.AutoSize = true;
            _lblDbPath.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblDbPath.Location = new Point(15, 25);
            _lblDbPath.Name = "_lblDbPath";
            _lblDbPath.Size = new Size(64, 22);
            _lblDbPath.TabIndex = 11;
            _lblDbPath.Text = "IP Host / Path File:";
            // 
            // _txtDbPath
            // 
            _txtDbPath.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _txtDbPath.Location = new Point(85, 25);
            _txtDbPath.Name = "_txtDbPath";
            _txtDbPath.Size = new Size(341, 24);
            _txtDbPath.TabIndex = 12;
            // 
            // _btnTestDb
            // 
            _btnTestDb.BackColor = Color.FromArgb(255, 210, 63);
            _btnTestDb.Location = new Point(432, 16);
            _btnTestDb.Name = "_btnTestDb";
            _btnTestDb.Size = new Size(168, 45);
            _btnTestDb.TabIndex = 13;
            _btnTestDb.Text = "Test Koneksi";
            _btnTestDb.UseVisualStyleBackColor = false;
            _btnTestDb.Click += btnTestDb_Click;
            // 
            // _lblDbTestStatus
            // 
            _lblDbTestStatus.AutoSize = true;
            _lblDbTestStatus.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblDbTestStatus.Location = new Point(15, 78);
            _lblDbTestStatus.Name = "_lblDbTestStatus";
            _lblDbTestStatus.Size = new Size(0, 22);
            _lblDbTestStatus.TabIndex = 14;
            //
            // _grpSqlite
            // 
            _grpSqlite.Controls.Add(_lblDbPath);
            _grpSqlite.Controls.Add(_txtDbPath);
            _grpSqlite.Controls.Add(_btnTestDb);
            _grpSqlite.Controls.Add(_lblDbTestStatus);
            _grpSqlite.Location = new Point(12, 345);
            _grpSqlite.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _grpSqlite.Name = "_grpSqlite";
            _grpSqlite.Size = new Size(600, 130);
            _grpSqlite.TabIndex = 11;
            _grpSqlite.TabStop = false;
            _grpSqlite.Text = "SQLite — File Lokal / LAN";
            // 
            // _lblNote
            // 
            _lblNote.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblNote.Location = new Point(12, 528);
            _lblNote.Name = "_lblNote";
            _lblNote.Size = new Size(600, 79);
            _lblNote.TabIndex = 15;
            _lblNote.Text = resources.GetString("_lblNote.Text");
            // 
            // AiSettingsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(624, 922);
            Controls.Add(_lblNote);
            Controls.Add(_grpSqlite);
            Controls.Add(_lblDbTitle);
            Controls.Add(_lblResult);
            Controls.Add(_btnTest);
            Controls.Add(_txtModel);
            Controls.Add(_lblModel);
            Controls.Add(_txtApiKey);
            Controls.Add(_lblApiKey);
            Controls.Add(_txtBaseUrl);
            Controls.Add(_lblBaseUrl);
            Controls.Add(_cmbPreset);
            Controls.Add(_lblPreset);
            Name = "AiSettingsForm";
            Text = "AiSettingsForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label _lblPreset;
        private ComboBox _cmbPreset;
        private Label _lblBaseUrl;
        private TextBox _txtBaseUrl;
        private Label _lblApiKey;
        private TextBox _txtApiKey;
        private Label _lblModel;
        private TextBox _txtModel;
        private Button _btnTest;
        private Label _lblResult;
        private Label _lblDbTitle;
        private Label _lblDbPath;
        private TextBox _txtDbPath;
        private Button _btnTestDb;
        private Label _lblDbTestStatus;
        private Label _lblNote;
        private Brainrot.Services.BorderedPanel _grpSqlite;
    }
}