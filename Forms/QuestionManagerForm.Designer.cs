namespace Brainrot.Forms
{
    partial class QuestionManagerForm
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
            _grid = new DataGridView();
            _colId = new DataGridViewTextBoxColumn();
            _colOrderNo = new DataGridViewTextBoxColumn();
            _colType = new DataGridViewTextBoxColumn();
            _colSource = new DataGridViewTextBoxColumn();
            _colText = new DataGridViewTextBoxColumn();
            _colCorrect = new DataGridViewTextBoxColumn();
            _colDifficulty = new DataGridViewTextBoxColumn();
            _colTime = new DataGridViewTextBoxColumn();
            _colPoints = new DataGridViewTextBoxColumn();
            _quickPanel = new Panel();
            _btnApplyAll = new Button();
            _btnApplySelected = new Button();
            _lblQPUnit = new Label();
            _numQuickPoints = new NumericUpDown();
            _lblQP = new Label();
            _lblQTUnit = new Label();
            _numQuickTime = new NumericUpDown();
            _lblQT = new Label();
            _lblQuickStatus = new Label();
            _lblQuickTitle = new Label();
            _pnlAi = new Panel();
            _lblInfo = new Label();
            _btnGenerate = new Button();
            _cmbAiDifficulty = new ComboBox();
            _lblAiDiff = new Label();
            _numAiCount = new NumericUpDown();
            _lblAiCount = new Label();
            _lblAiTitle = new Label();
            _lblMaterialSource = new Label();
            ((System.ComponentModel.ISupportInitialize)_grid).BeginInit();
            _quickPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_numQuickPoints).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_numQuickTime).BeginInit();
            _pnlAi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_numAiCount).BeginInit();
            SuspendLayout();
            // 
            // _grid
            // 
            _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            _grid.Columns.AddRange(new DataGridViewColumn[] { _colId, _colOrderNo, _colType, _colSource, _colText, _colCorrect, _colDifficulty, _colTime, _colPoints });
            _grid.Location = new Point(12, 12);
            _grid.Name = "_grid";
            _grid.Size = new Size(880, 216);
            _grid.TabIndex = 0;
            _grid.CellEndEdit += Grid_CellEndEdit;
            _grid.SelectionChanged += Grid_SelectionChanged;
            // 
            // _colId
            // 
            _colId.HeaderText = "Id";
            _colId.Name = "_colId";
            // 
            // _colOrderNo
            // 
            _colOrderNo.HeaderText = "No";
            _colOrderNo.Name = "_colOrderNo";
            // 
            // _colType
            // 
            _colType.HeaderText = "Tipe";
            _colType.Name = "_colType";
            // 
            // _colSource
            // 
            _colSource.HeaderText = "Sumber";
            _colSource.Name = "_colSource";
            // 
            // _colText
            // 
            _colText.HeaderText = "Soal";
            _colText.Name = "_colText";
            // 
            // _colCorrect
            // 
            _colCorrect.HeaderText = "Kunci";
            _colCorrect.Name = "_colCorrect";
            // 
            // _colDifficulty
            // 
            _colDifficulty.HeaderText = "Level";
            _colDifficulty.Name = "_colDifficulty";
            // 
            // _colTime
            // 
            _colTime.HeaderText = "Waktu";
            _colTime.Name = "_colTime";
            // 
            // _colPoints
            // 
            _colPoints.HeaderText = "Poin";
            _colPoints.Name = "_colPoints";
            // 
            // _quickPanel
            // 
            _quickPanel.Controls.Add(_btnApplyAll);
            _quickPanel.Controls.Add(_btnApplySelected);
            _quickPanel.Controls.Add(_lblQPUnit);
            _quickPanel.Controls.Add(_numQuickPoints);
            _quickPanel.Controls.Add(_lblQP);
            _quickPanel.Controls.Add(_lblQTUnit);
            _quickPanel.Controls.Add(_numQuickTime);
            _quickPanel.Controls.Add(_lblQT);
            _quickPanel.Controls.Add(_lblQuickStatus);
            _quickPanel.Controls.Add(_lblQuickTitle);
            _quickPanel.Location = new Point(12, 244);
            _quickPanel.Name = "_quickPanel";
            _quickPanel.Size = new Size(880, 100);
            _quickPanel.TabIndex = 1;
            // 
            // _btnApplyAll
            // 
            _btnApplyAll.BackColor = Color.FromArgb(255, 210, 63);
            _btnApplyAll.Location = new Point(663, 39);
            _btnApplyAll.Name = "_btnApplyAll";
            _btnApplyAll.Size = new Size(197, 41);
            _btnApplyAll.TabIndex = 9;
            _btnApplyAll.Text = "Terapkan ke Semua Soal";
            _btnApplyAll.UseVisualStyleBackColor = false;
            _btnApplyAll.Click += btnApplyAll_Click;
            // 
            // _btnApplySelected
            // 
            _btnApplySelected.BackColor = Color.FromArgb(255, 210, 63);
            _btnApplySelected.Location = new Point(460, 39);
            _btnApplySelected.Name = "_btnApplySelected";
            _btnApplySelected.Size = new Size(197, 41);
            _btnApplySelected.TabIndex = 8;
            _btnApplySelected.Text = "Terapkan ke Soal Terpilih";
            _btnApplySelected.UseVisualStyleBackColor = false;
            _btnApplySelected.Click += btnApplySelected_Click;
            // 
            // _lblQPUnit
            // 
            _lblQPUnit.AutoSize = true;
            _lblQPUnit.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            _lblQPUnit.Location = new Point(401, 48);
            _lblQPUnit.Name = "_lblQPUnit";
            _lblQPUnit.Size = new Size(35, 20);
            _lblQPUnit.TabIndex = 7;
            _lblQPUnit.Text = "poin";
            // 
            // _numQuickPoints
            // 
            _numQuickPoints.Location = new Point(275, 45);
            _numQuickPoints.Name = "_numQuickPoints";
            _numQuickPoints.Size = new Size(120, 23);
            _numQuickPoints.TabIndex = 6;
            // 
            // _lblQP
            // 
            _lblQP.AutoSize = true;
            _lblQP.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            _lblQP.Location = new Point(234, 48);
            _lblQP.Name = "_lblQP";
            _lblQP.Size = new Size(40, 20);
            _lblQP.TabIndex = 5;
            _lblQP.Text = "Poin:";
            // 
            // _lblQTUnit
            // 
            _lblQTUnit.AutoSize = true;
            _lblQTUnit.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            _lblQTUnit.Location = new Point(182, 48);
            _lblQTUnit.Name = "_lblQTUnit";
            _lblQTUnit.Size = new Size(29, 20);
            _lblQTUnit.TabIndex = 4;
            _lblQTUnit.Text = "dtk";
            _lblQTUnit.Click += _lblQTUnit_Click;
            // 
            // _numQuickTime
            // 
            _numQuickTime.Location = new Point(56, 45);
            _numQuickTime.Name = "_numQuickTime";
            _numQuickTime.Size = new Size(120, 23);
            _numQuickTime.TabIndex = 3;
            // 
            // _lblQT
            // 
            _lblQT.AutoSize = true;
            _lblQT.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            _lblQT.Location = new Point(3, 48);
            _lblQT.Name = "_lblQT";
            _lblQT.Size = new Size(47, 20);
            _lblQT.TabIndex = 2;
            _lblQT.Text = "Waktu";
            // 
            // _lblQuickStatus
            // 
            _lblQuickStatus.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            _lblQuickStatus.Location = new Point(150, 11);
            _lblQuickStatus.Name = "_lblQuickStatus";
            _lblQuickStatus.Size = new Size(727, 22);
            _lblQuickStatus.TabIndex = 1;
            // 
            // _lblQuickTitle
            // 
            _lblQuickTitle.AutoSize = true;
            _lblQuickTitle.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            _lblQuickTitle.Location = new Point(3, 11);
            _lblQuickTitle.Name = "_lblQuickTitle";
            _lblQuickTitle.Size = new Size(141, 22);
            _lblQuickTitle.TabIndex = 0;
            _lblQuickTitle.Text = "Atur Waktu dan Poin:";
            // 
            // _pnlAi
            // 
            _pnlAi.Controls.Add(_lblInfo);
            _pnlAi.Controls.Add(_btnGenerate);
            _pnlAi.Controls.Add(_cmbAiDifficulty);
            _pnlAi.Controls.Add(_lblAiDiff);
            _pnlAi.Controls.Add(_numAiCount);
            _pnlAi.Controls.Add(_lblAiCount);
            _pnlAi.Controls.Add(_lblAiTitle);
            _pnlAi.Location = new Point(12, 360);
            _pnlAi.Name = "_pnlAi";
            _pnlAi.Size = new Size(880, 152);
            _pnlAi.TabIndex = 10;
            // 
            // _lblInfo
            // 
            _lblInfo.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            _lblInfo.Location = new Point(234, 97);
            _lblInfo.Name = "_lblInfo";
            _lblInfo.Size = new Size(643, 41);
            _lblInfo.TabIndex = 10;
            // 
            // _btnGenerate
            // 
            _btnGenerate.BackColor = Color.FromArgb(255, 210, 63);
            _btnGenerate.Location = new Point(3, 97);
            _btnGenerate.Name = "_btnGenerate";
            _btnGenerate.Size = new Size(197, 41);
            _btnGenerate.TabIndex = 10;
            _btnGenerate.Text = "Generate dari Materi (AI)";
            _btnGenerate.UseVisualStyleBackColor = false;
            _btnGenerate.Click += btnGenerate_Click;
            // 
            // _cmbAiDifficulty
            // 
            _cmbAiDifficulty.FormattingEnabled = true;
            _cmbAiDifficulty.Location = new Point(307, 59);
            _cmbAiDifficulty.Name = "_cmbAiDifficulty";
            _cmbAiDifficulty.Size = new Size(121, 23);
            _cmbAiDifficulty.TabIndex = 12;
            // 
            // _lblAiDiff
            // 
            _lblAiDiff.AutoSize = true;
            _lblAiDiff.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            _lblAiDiff.Location = new Point(234, 57);
            _lblAiDiff.Name = "_lblAiDiff";
            _lblAiDiff.Size = new Size(67, 20);
            _lblAiDiff.TabIndex = 11;
            _lblAiDiff.Text = "Kesulitan:";
            // 
            // _numAiCount
            // 
            _numAiCount.Location = new Point(91, 59);
            _numAiCount.Name = "_numAiCount";
            _numAiCount.Size = new Size(120, 23);
            _numAiCount.TabIndex = 10;
            // 
            // _lblAiCount
            // 
            _lblAiCount.AutoSize = true;
            _lblAiCount.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            _lblAiCount.Location = new Point(3, 57);
            _lblAiCount.Name = "_lblAiCount";
            _lblAiCount.Size = new Size(82, 20);
            _lblAiCount.TabIndex = 10;
            _lblAiCount.Text = "Jumlah Soal:";
            // 
            // _lblAiTitle
            // 
            _lblAiTitle.AutoSize = true;
            _lblAiTitle.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            _lblAiTitle.Location = new Point(3, 13);
            _lblAiTitle.Name = "_lblAiTitle";
            _lblAiTitle.Size = new Size(195, 22);
            _lblAiTitle.TabIndex = 10;
            _lblAiTitle.Text = "Generate Soal dari Materi (AI)";
            // 
            // _lblMaterialSource
            // 
            _lblMaterialSource.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Bold, GraphicsUnit.Point, 0);
            _lblMaterialSource.Location = new Point(15, 527);
            _lblMaterialSource.Name = "_lblMaterialSource";
            _lblMaterialSource.Size = new Size(82, 41);
            _lblMaterialSource.TabIndex = 13;
            // 
            // QuestionManagerForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(904, 701);
            Controls.Add(_lblMaterialSource);
            Controls.Add(_pnlAi);
            Controls.Add(_quickPanel);
            Controls.Add(_grid);
            Name = "QuestionManagerForm";
            Text = "QuestionManagerForm";
            Load += QuestionManagerForm_Load;
            ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
            _quickPanel.ResumeLayout(false);
            _quickPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)_numQuickPoints).EndInit();
            ((System.ComponentModel.ISupportInitialize)_numQuickTime).EndInit();
            _pnlAi.ResumeLayout(false);
            _pnlAi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)_numAiCount).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView _grid;
        private DataGridViewTextBoxColumn _colId;
        private DataGridViewTextBoxColumn _colOrderNo;
        private DataGridViewTextBoxColumn _colType;
        private DataGridViewTextBoxColumn _colSource;
        private DataGridViewTextBoxColumn _colText;
        private DataGridViewTextBoxColumn _colCorrect;
        private DataGridViewTextBoxColumn _colDifficulty;
        private DataGridViewTextBoxColumn _colTime;
        private DataGridViewTextBoxColumn _colPoints;
        private Panel _quickPanel;
        private Label _lblQuickTitle;
        private Label _lblQuickStatus;
        private Label _lblQT;
        private NumericUpDown _numQuickTime;
        private Label _lblQTUnit;
        private Label _lblQP;
        private NumericUpDown _numQuickPoints;
        private Label _lblQPUnit;
        private Button _btnApplySelected;
        private Button _btnApplyAll;
        private Panel _pnlAi;
        private Label _lblAiTitle;
        private Label _lblAiCount;
        private NumericUpDown _numAiCount;
        private Label _lblAiDiff;
        private ComboBox _cmbAiDifficulty;
        private Button _btnGenerate;
        private Label _lblInfo;
        private Label _lblMaterialSource;
    }
}