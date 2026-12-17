namespace Brainrot.Forms
{
    partial class GameHostForm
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
            components = new System.ComponentModel.Container();
            _lblTitle = new Label();
            _lblInfo = new Label();
            _lblProgress = new Label();
            _gridProgress = new DataGridView();
            _lblBoard = new Label();
            _gridBoard = new DataGridView();
            _colBPlayer = new DataGridViewTextBoxColumn();
            _colBSkor = new DataGridViewTextBoxColumn();
            _colBBenar = new DataGridViewTextBoxColumn();
            _lblDist = new Label();
            _cmbQuestion = new ComboBox();
            _gridDist = new DataGridView();
            _colDOpsi = new DataGridViewTextBoxColumn();
            _colDJumlah = new DataGridViewTextBoxColumn();
            _colDPersen = new DataGridViewTextBoxColumn();
            _pnlPodium = new Panel();
            _lblPodium = new Label();
            _timer = new System.Windows.Forms.Timer(components);
            _colPPlayer = new DataGridViewTextBoxColumn();
            _colPProgres = new DataGridViewTextBoxColumn();
            _colPSkor = new DataGridViewTextBoxColumn();
            _colPStatus = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)_gridProgress).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_gridBoard).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_gridDist).BeginInit();
            _pnlPodium.SuspendLayout();
            SuspendLayout();
            // 
            // _lblTitle
            // 
            _lblTitle.AutoSize = true;
            _lblTitle.Font = new Font("Bungee", 11.9999981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblTitle.Location = new Point(13, 9);
            _lblTitle.Margin = new Padding(4, 0, 4, 0);
            _lblTitle.Name = "_lblTitle";
            _lblTitle.Size = new Size(101, 41);
            _lblTitle.TabIndex = 0;
            _lblTitle.Text = "Monitor";
            // 
            // _lblInfo
            // 
            _lblInfo.AutoSize = true;
            _lblInfo.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblInfo.Location = new Point(13, 50);
            _lblInfo.Name = "_lblInfo";
            _lblInfo.Size = new Size(0, 22);
            _lblInfo.TabIndex = 1;
            // 
            // _lblProgress
            // 
            _lblProgress.AutoSize = true;
            _lblProgress.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblProgress.Location = new Point(13, 83);
            _lblProgress.Name = "_lblProgress";
            _lblProgress.Size = new Size(105, 22);
            _lblProgress.TabIndex = 2;
            _lblProgress.Text = "Progress Player";
            // 
            // _gridProgress
            // 
            _gridProgress.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            _gridProgress.Columns.AddRange(new DataGridViewColumn[] { _colPPlayer, _colPProgres, _colPSkor, _colPStatus });
            _gridProgress.Location = new Point(13, 108);
            _gridProgress.Name = "_gridProgress";
            _gridProgress.Size = new Size(550, 280);
            _gridProgress.TabIndex = 3;
            // 
            // _lblBoard
            // 
            _lblBoard.AutoSize = true;
            _lblBoard.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblBoard.Location = new Point(569, 83);
            _lblBoard.Name = "_lblBoard";
            _lblBoard.Size = new Size(118, 22);
            _lblBoard.TabIndex = 4;
            _lblBoard.Text = "Leaderboard Live";
            // 
            // _gridBoard
            // 
            _gridBoard.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            _gridBoard.Columns.AddRange(new DataGridViewColumn[] { _colBPlayer, _colBSkor, _colBBenar });
            _gridBoard.Location = new Point(569, 108);
            _gridBoard.Name = "_gridBoard";
            _gridBoard.Size = new Size(383, 280);
            _gridBoard.TabIndex = 5;
            // 
            // _colBPlayer
            // 
            _colBPlayer.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _colBPlayer.HeaderText = "Player";
            _colBPlayer.Name = "_colBPlayer";
            // 
            // _colBSkor
            // 
            _colBSkor.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _colBSkor.HeaderText = "Skor";
            _colBSkor.Name = "_colBSkor";
            // 
            // _colBBenar
            // 
            _colBBenar.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _colBBenar.HeaderText = "Benar";
            _colBBenar.Name = "_colBBenar";
            // 
            // _lblDist
            // 
            _lblDist.AutoSize = true;
            _lblDist.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblDist.Location = new Point(13, 391);
            _lblDist.Name = "_lblDist";
            _lblDist.Size = new Size(259, 22);
            _lblDist.TabIndex = 6;
            _lblDist.Text = "Distribusi jawaban per soal (untuk diskusi)";
            // 
            // _cmbQuestion
            // 
            _cmbQuestion.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _cmbQuestion.FormattingEnabled = true;
            _cmbQuestion.Location = new Point(13, 416);
            _cmbQuestion.Name = "_cmbQuestion";
            _cmbQuestion.Size = new Size(279, 30);
            _cmbQuestion.TabIndex = 7;
            _cmbQuestion.SelectedIndexChanged += cmbQuestion_SelectedIndexChanged;
            // 
            // _gridDist
            // 
            _gridDist.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            _gridDist.Columns.AddRange(new DataGridViewColumn[] { _colDOpsi, _colDJumlah, _colDPersen });
            _gridDist.Location = new Point(298, 416);
            _gridDist.Name = "_gridDist";
            _gridDist.Size = new Size(265, 173);
            _gridDist.TabIndex = 8;
            // 
            // _colDOpsi
            // 
            _colDOpsi.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _colDOpsi.HeaderText = "Opsi";
            _colDOpsi.Name = "_colDOpsi";
            // 
            // _colDJumlah
            // 
            _colDJumlah.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _colDJumlah.HeaderText = "Jumlah";
            _colDJumlah.Name = "_colDJumlah";
            // 
            // _colDPersen
            // 
            _colDPersen.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _colDPersen.HeaderText = "%";
            _colDPersen.Name = "_colDPersen";
            // 
            // _pnlPodium
            // 
            _pnlPodium.Controls.Add(_lblPodium);
            _pnlPodium.Location = new Point(569, 416);
            _pnlPodium.Name = "_pnlPodium";
            _pnlPodium.Size = new Size(383, 173);
            _pnlPodium.TabIndex = 9;
            // 
            // _lblPodium
            // 
            _lblPodium.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblPodium.Location = new Point(3, 8);
            _lblPodium.Name = "_lblPodium";
            _lblPodium.Size = new Size(377, 105);
            _lblPodium.TabIndex = 10;
            // 
            // _timer
            // 
            _timer.Interval = 1000;
            _timer.Tick += _timer_Tick;
            // 
            // _colPPlayer
            // 
            _colPPlayer.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _colPPlayer.HeaderText = "Player";
            _colPPlayer.Name = "_colPPlayer";
            // 
            // _colPProgres
            // 
            _colPProgres.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _colPProgres.HeaderText = "Progres";
            _colPProgres.Name = "_colPProgres";
            // 
            // _colPSkor
            // 
            _colPSkor.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _colPSkor.HeaderText = "Skor";
            _colPSkor.Name = "_colPSkor";
            // 
            // _colPStatus
            // 
            _colPStatus.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _colPStatus.HeaderText = "Status";
            _colPStatus.Name = "_colPStatus";
            // 
            // GameHostForm
            // 
            AutoScaleDimensions = new SizeF(9F, 33F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(964, 601);
            Controls.Add(_pnlPodium);
            Controls.Add(_gridDist);
            Controls.Add(_cmbQuestion);
            Controls.Add(_lblDist);
            Controls.Add(_gridBoard);
            Controls.Add(_lblBoard);
            Controls.Add(_gridProgress);
            Controls.Add(_lblProgress);
            Controls.Add(_lblInfo);
            Controls.Add(_lblTitle);
            Font = new Font("Bungee", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 7, 4, 7);
            Name = "GameHostForm";
            Text = "GameHostForm";
            FormClosed += GameHostForm_FormClosed;
            Load += GameHostForm_Load;
            ((System.ComponentModel.ISupportInitialize)_gridProgress).EndInit();
            ((System.ComponentModel.ISupportInitialize)_gridBoard).EndInit();
            ((System.ComponentModel.ISupportInitialize)_gridDist).EndInit();
            _pnlPodium.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label _lblTitle;
        private Label _lblInfo;
        private Label _lblProgress;
        private DataGridView _gridProgress;
        private Label _lblBoard;
        private DataGridView _gridBoard;
        private DataGridViewTextBoxColumn _colBPlayer;
        private DataGridViewTextBoxColumn _colBSkor;
        private DataGridViewTextBoxColumn _colBBenar;
        private Label _lblDist;
        private ComboBox _cmbQuestion;
        private DataGridView _gridDist;
        private DataGridViewTextBoxColumn _colDOpsi;
        private DataGridViewTextBoxColumn _colDJumlah;
        private DataGridViewTextBoxColumn _colDPersen;
        private Panel _pnlPodium;
        private Label _lblPodium;
        private System.Windows.Forms.Timer _timer;
        private DataGridViewTextBoxColumn _colPPlayer;
        private DataGridViewTextBoxColumn _colPProgres;
        private DataGridViewTextBoxColumn _colPSkor;
        private DataGridViewTextBoxColumn _colPStatus;
    }
}