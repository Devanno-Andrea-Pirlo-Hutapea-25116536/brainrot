namespace Brainrot.Forms
{
    partial class HostDashboardForm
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
            _lblTitle = new Label();
            _grid = new DataGridView();
            _colId = new DataGridViewTextBoxColumn();
            _colTitle = new DataGridViewTextBoxColumn();
            _colHost = new DataGridViewTextBoxColumn();
            _colSubject = new DataGridViewTextBoxColumn();
            _colLobbyCode = new DataGridViewTextBoxColumn();
            _colStatus = new DataGridViewTextBoxColumn();
            _colQuestionCount = new DataGridViewTextBoxColumn();
            _colCreatedAt = new DataGridViewTextBoxColumn();
            _lblHint = new Label();
            ((System.ComponentModel.ISupportInitialize)_grid).BeginInit();
            SuspendLayout();
            // 
            // _lblTitle
            // 
            _lblTitle.AutoSize = true;
            _lblTitle.Font = new Font("Bungee", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblTitle.Location = new Point(0, 0);
            _lblTitle.Name = "_lblTitle";
            _lblTitle.Size = new Size(174, 54);
            _lblTitle.TabIndex = 0;
            _lblTitle.Text = "Daftar Quiz";
            // 
            // _grid
            // 
            _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            _grid.Columns.AddRange(new DataGridViewColumn[] { _colId, _colTitle, _colHost, _colSubject, _colLobbyCode, _colStatus, _colQuestionCount, _colCreatedAt });
            _grid.Location = new Point(20, 45);
            _grid.Name = "_grid";
            _grid.Size = new Size(860, 397);
            _grid.TabIndex = 1;
            // 
            // _colId
            // 
            _colId.HeaderText = "Id";
            _colId.Name = "_colId";
            _colId.Width = 40;
            // 
            // _colTitle
            // 
            _colTitle.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _colTitle.HeaderText = "Judul";
            _colTitle.Name = "_colTitle";
            // 
            // _colHost
            // 
            _colHost.HeaderText = "Host";
            _colHost.Name = "_colHost";
            _colHost.Width = 140;
            // 
            // _colSubject
            // 
            _colSubject.HeaderText = "Subjek";
            _colSubject.Name = "_colSubject";
            _colSubject.Width = 180;
            // 
            // _colLobbyCode
            // 
            _colLobbyCode.HeaderText = "Kode Lobby";
            _colLobbyCode.Name = "_colLobbyCode";
            _colLobbyCode.Width = 110;
            // 
            // _colStatus
            // 
            _colStatus.HeaderText = "Status";
            _colStatus.Name = "_colStatus";
            // 
            // _colQuestionCount
            // 
            _colQuestionCount.HeaderText = "Jumlah Soal";
            _colQuestionCount.Name = "_colQuestionCount";
            _colQuestionCount.Width = 95;
            // 
            // _colCreatedAt
            // 
            _colCreatedAt.HeaderText = "Dibuat";
            _colCreatedAt.Name = "_colCreatedAt";
            _colCreatedAt.Width = 170;
            // 
            // _lblHint
            // 
            _lblHint.AutoSize = true;
            _lblHint.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblHint.Location = new Point(20, 445);
            _lblHint.Name = "_lblHint";
            _lblHint.Size = new Size(298, 20);
            _lblHint.TabIndex = 2;
            _lblHint.Text = "Pilih satu baris quiz, lalu gunakan tombol di sidebar. Klik dua kali untuk mengedit quiz.";
            // 
            // HostDashboardForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 561);
            Controls.Add(_lblHint);
            Controls.Add(_grid);
            Controls.Add(_lblTitle);
            Name = "HostDashboardForm";
            Text = "HostDashboardForm";
            Load += HostDashboardForm_Load;
            ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label _lblTitle;
        private DataGridView _grid;
        private DataGridViewTextBoxColumn _colId;
        private DataGridViewTextBoxColumn _colTitle;
        private DataGridViewTextBoxColumn _colHost;
        private DataGridViewTextBoxColumn _colSubject;
        private DataGridViewTextBoxColumn _colLobbyCode;
        private DataGridViewTextBoxColumn _colStatus;
        private DataGridViewTextBoxColumn _colQuestionCount;
        private DataGridViewTextBoxColumn _colCreatedAt;
        private Label _lblHint;
    }
}