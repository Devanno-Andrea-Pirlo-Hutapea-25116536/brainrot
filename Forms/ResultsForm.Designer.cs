namespace Brainrot.Forms
{
    partial class ResultsForm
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
            _lblStats = new Label();
            _lblPodiumTitle = new Label();
            _pnlPodium = new Panel();
            _lblPodium = new Label();
            _lblBoard = new Label();
            _gridBoard = new DataGridView();
            _colRank = new DataGridViewTextBoxColumn();
            _colPlayer = new DataGridViewTextBoxColumn();
            _colSkor = new DataGridViewTextBoxColumn();
            _colBenar = new DataGridViewTextBoxColumn();
            _colStreak = new DataGridViewTextBoxColumn();
            _colAvg = new DataGridViewTextBoxColumn();
            _lblHardest = new Label();
            _gridHardest = new DataGridView();
            _colHSoal = new DataGridViewTextBoxColumn();
            _colHSalah = new DataGridViewTextBoxColumn();
            _colHPersen = new DataGridViewTextBoxColumn();
            _lblDist = new Label();
            _cmbQuestion = new ComboBox();
            _gridDist = new DataGridView();
            _colDOpsi = new DataGridViewTextBoxColumn();
            _colDJumlah = new DataGridViewTextBoxColumn();
            _colDPersen = new DataGridViewTextBoxColumn();
            _lblCorrectInfo = new Label();
            _pnlPodium.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_gridBoard).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_gridHardest).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_gridDist).BeginInit();
            SuspendLayout();
            // 
            // _lblStats
            // 
            _lblStats.AutoSize = true;
            _lblStats.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblStats.Location = new Point(12, 9);
            _lblStats.Name = "_lblStats";
            _lblStats.Size = new Size(64, 22);
            _lblStats.TabIndex = 0;
            _lblStats.Text = "Statistik:";
            // 
            // _lblPodiumTitle
            // 
            _lblPodiumTitle.AutoSize = true;
            _lblPodiumTitle.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblPodiumTitle.Location = new Point(12, 51);
            _lblPodiumTitle.Name = "_lblPodiumTitle";
            _lblPodiumTitle.Size = new Size(66, 22);
            _lblPodiumTitle.TabIndex = 1;
            _lblPodiumTitle.Text = "PODIUM:";
            // 
            // _pnlPodium
            // 
            _pnlPodium.Controls.Add(_lblPodium);
            _pnlPodium.Location = new Point(12, 76);
            _pnlPodium.Name = "_pnlPodium";
            _pnlPodium.Size = new Size(880, 113);
            _pnlPodium.TabIndex = 2;
            // 
            // _lblPodium
            // 
            _lblPodium.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblPodium.Location = new Point(3, 0);
            _lblPodium.Name = "_lblPodium";
            _lblPodium.Size = new Size(874, 113);
            _lblPodium.TabIndex = 3;
            // 
            // _lblBoard
            // 
            _lblBoard.AutoSize = true;
            _lblBoard.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblBoard.Location = new Point(12, 207);
            _lblBoard.Name = "_lblBoard";
            _lblBoard.Size = new Size(121, 22);
            _lblBoard.TabIndex = 3;
            _lblBoard.Text = "Leaderboard Final";
            // 
            // _gridBoard
            // 
            _gridBoard.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            _gridBoard.Columns.AddRange(new DataGridViewColumn[] { _colRank, _colPlayer, _colSkor, _colBenar, _colStreak, _colAvg });
            _gridBoard.Location = new Point(12, 232);
            _gridBoard.Name = "_gridBoard";
            _gridBoard.Size = new Size(499, 244);
            _gridBoard.TabIndex = 4;
            // 
            // _colRank
            // 
            _colRank.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _colRank.HeaderText = "#";
            _colRank.Name = "_colRank";
            // 
            // _colPlayer
            // 
            _colPlayer.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _colPlayer.HeaderText = "Player";
            _colPlayer.Name = "_colPlayer";
            // 
            // _colSkor
            // 
            _colSkor.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _colSkor.HeaderText = "Skor";
            _colSkor.Name = "_colSkor";
            // 
            // _colBenar
            // 
            _colBenar.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _colBenar.HeaderText = "Benar";
            _colBenar.Name = "_colBenar";
            // 
            // _colStreak
            // 
            _colStreak.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _colStreak.HeaderText = "Streak Terbaik";
            _colStreak.Name = "_colStreak";
            // 
            // _colAvg
            // 
            _colAvg.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _colAvg.HeaderText = "Rata2 Waktu";
            _colAvg.Name = "_colAvg";
            // 
            // _lblHardest
            // 
            _lblHardest.AutoSize = true;
            _lblHardest.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblHardest.Location = new Point(517, 207);
            _lblHardest.Name = "_lblHardest";
            _lblHardest.Size = new Size(82, 22);
            _lblHardest.TabIndex = 5;
            _lblHardest.Text = "Soal Tersulit";
            // 
            // _gridHardest
            // 
            _gridHardest.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            _gridHardest.Columns.AddRange(new DataGridViewColumn[] { _colHSoal, _colHSalah, _colHPersen });
            _gridHardest.Location = new Point(517, 232);
            _gridHardest.Name = "_gridHardest";
            _gridHardest.Size = new Size(375, 244);
            _gridHardest.TabIndex = 6;
            // 
            // _colHSoal
            // 
            _colHSoal.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _colHSoal.HeaderText = "Soal";
            _colHSoal.Name = "_colHSoal";
            // 
            // _colHSalah
            // 
            _colHSalah.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _colHSalah.HeaderText = "Salah";
            _colHSalah.Name = "_colHSalah";
            // 
            // _colHPersen
            // 
            _colHPersen.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _colHPersen.HeaderText = "% Salah";
            _colHPersen.Name = "_colHPersen";
            // 
            // _lblDist
            // 
            _lblDist.AutoSize = true;
            _lblDist.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblDist.Location = new Point(12, 479);
            _lblDist.Name = "_lblDist";
            _lblDist.Size = new Size(174, 22);
            _lblDist.TabIndex = 7;
            _lblDist.Text = "Distribusi Jawaban per Soal";
            // 
            // _cmbQuestion
            // 
            _cmbQuestion.FormattingEnabled = true;
            _cmbQuestion.Location = new Point(15, 504);
            _cmbQuestion.Name = "_cmbQuestion";
            _cmbQuestion.Size = new Size(258, 23);
            _cmbQuestion.TabIndex = 8;
            _cmbQuestion.SelectedIndexChanged += cmbQuestion_SelectedIndexChanged;
            // 
            // _gridDist
            // 
            _gridDist.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            _gridDist.Columns.AddRange(new DataGridViewColumn[] { _colDOpsi, _colDJumlah, _colDPersen });
            _gridDist.Location = new Point(15, 533);
            _gridDist.Name = "_gridDist";
            _gridDist.Size = new Size(496, 96);
            _gridDist.TabIndex = 9;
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
            // _lblCorrectInfo
            // 
            _lblCorrectInfo.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblCorrectInfo.Location = new Point(517, 479);
            _lblCorrectInfo.Name = "_lblCorrectInfo";
            _lblCorrectInfo.Size = new Size(375, 153);
            _lblCorrectInfo.TabIndex = 10;
            // 
            // ResultsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(904, 641);
            Controls.Add(_lblCorrectInfo);
            Controls.Add(_gridDist);
            Controls.Add(_cmbQuestion);
            Controls.Add(_lblDist);
            Controls.Add(_gridHardest);
            Controls.Add(_lblHardest);
            Controls.Add(_gridBoard);
            Controls.Add(_lblBoard);
            Controls.Add(_pnlPodium);
            Controls.Add(_lblPodiumTitle);
            Controls.Add(_lblStats);
            Name = "ResultsForm";
            Text = "ResultsForm";
            Load += ResultsForm_Load;
            _pnlPodium.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)_gridBoard).EndInit();
            ((System.ComponentModel.ISupportInitialize)_gridHardest).EndInit();
            ((System.ComponentModel.ISupportInitialize)_gridDist).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label _lblStats;
        private Label _lblPodiumTitle;
        private Panel _pnlPodium;
        private Label _lblPodium;
        private Label _lblBoard;
        private DataGridView _gridBoard;
        private DataGridViewTextBoxColumn _colRank;
        private DataGridViewTextBoxColumn _colPlayer;
        private DataGridViewTextBoxColumn _colSkor;
        private DataGridViewTextBoxColumn _colBenar;
        private DataGridViewTextBoxColumn _colStreak;
        private DataGridViewTextBoxColumn _colAvg;
        private Label _lblHardest;
        private DataGridView _gridHardest;
        private DataGridViewTextBoxColumn _colHSoal;
        private DataGridViewTextBoxColumn _colHSalah;
        private DataGridViewTextBoxColumn _colHPersen;
        private Label _lblDist;
        private ComboBox _cmbQuestion;
        private DataGridView _gridDist;
        private DataGridViewTextBoxColumn _colDOpsi;
        private DataGridViewTextBoxColumn _colDJumlah;
        private DataGridViewTextBoxColumn _colDPersen;
        private Label _lblCorrectInfo;
    }
}