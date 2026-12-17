
namespace Brainrot.Forms
{
    partial class PlayerGameForm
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
            _lblStatus = new Label();
            _lblQuestionInfo = new Label();
            _lblTotalTime = new Label();
            _lblPerQuestionTime = new Label();
            _rtbQuestion = new RichTextBox();
            _btnOptionB = new Button();
            _btnOptionA = new Button();
            _btnOptionC = new Button();
            _btnOptionD = new Button();
            _lblFeedback = new Label();
            _btnNext = new Button();
            _pnlDivider = new Panel();
            _lblBoard = new Label();
            _gridBoard = new DataGridView();
            _colBoardPlayer = new DataGridViewTextBoxColumn();
            _colBoardSkor = new DataGridViewTextBoxColumn();
            _colBoardBenar = new DataGridViewTextBoxColumn();
            _lblRecap = new Label();
            _pollTimer = new System.Windows.Forms.Timer(components);
            _uiTimer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)_gridBoard).BeginInit();
            _progress = new Brainrot.Services.SegmentedProgress();
            _pnlQuestion = new Brainrot.Services.BorderedPanel();
            _pnlFeedback = new Brainrot.Services.BorderedPanel();
            _pnlEnd = new Brainrot.Services.BorderedPanel();
            SuspendLayout();
            //
            // _progress
            // 
            _progress.Location = new Point(15, 92);
            _progress.Name = "_progress";
            _progress.Size = new Size(560, 16);
            _progress.TabIndex = 5;
            // 
            // _pnlQuestion
            // 
            _pnlQuestion.BackColor = Color.White;
            _pnlQuestion.Controls.Add(_rtbQuestion);
            _pnlQuestion.Location = new Point(15, 118);
            _pnlQuestion.Name = "_pnlQuestion";
            _pnlQuestion.Padding = new Padding(10, 8, 10, 8);
            _pnlQuestion.Size = new Size(560, 84);
            _pnlQuestion.TabIndex = 6;
            // 
            // _pnlFeedback
            // 
            _pnlFeedback.BackColor = Color.White;
            _pnlFeedback.Controls.Add(_lblFeedback);
            _pnlFeedback.Location = new Point(15, 376);
            _pnlFeedback.Name = "_pnlFeedback";
            _pnlFeedback.Size = new Size(560, 110);
            _pnlFeedback.TabIndex = 11;
            // 
            // _pnlEnd
            // 
            _pnlEnd.BackColor = Color.White;
            _pnlEnd.Controls.Add(_lblRecap);
            _pnlEnd.Location = new Point(625, 360);
            _pnlEnd.Name = "_pnlEnd";
            _pnlEnd.Size = new Size(330, 130);
            _pnlEnd.TabIndex = 17;
            // 
            // _lblStatus
            // 
            _lblStatus.AutoSize = true;
            _lblStatus.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblStatus.Location = new Point(12, 9);
            _lblStatus.Name = "_lblStatus";
            _lblStatus.Size = new Size(171, 22);
            _lblStatus.TabIndex = 0;
            _lblStatus.Text = "Menunggu host memulai...";
            // 
            // _lblQuestionInfo
            // 
            _lblQuestionInfo.AutoSize = true;
            _lblQuestionInfo.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblQuestionInfo.Location = new Point(12, 40);
            _lblQuestionInfo.Name = "_lblQuestionInfo";
            _lblQuestionInfo.Size = new Size(0, 22);
            _lblQuestionInfo.TabIndex = 1;
            // 
            // _lblTotalTime
            // 
            _lblTotalTime.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblTotalTime.Location = new Point(751, 9);
            _lblTotalTime.Name = "_lblTotalTime";
            _lblTotalTime.Size = new Size(201, 22);
            _lblTotalTime.TabIndex = 2;
            _lblTotalTime.Text = "Total waktu: 00:00";
            _lblTotalTime.TextAlign = ContentAlignment.TopRight;
            // 
            // _lblPerQuestionTime
            // 
            _lblPerQuestionTime.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblPerQuestionTime.Location = new Point(12, 62);
            _lblPerQuestionTime.Name = "_lblPerQuestionTime";
            _lblPerQuestionTime.Size = new Size(636, 22);
            _lblPerQuestionTime.TabIndex = 3;
            // 
            // _rtbQuestion
            // 
            _rtbQuestion.Location = new Point(10, 8);
            _rtbQuestion.Dock = DockStyle.Fill;
            _rtbQuestion.Name = "_rtbQuestion";
            _rtbQuestion.Size = new Size(636, 171);
            _rtbQuestion.TabIndex = 4;
            _rtbQuestion.Text = "";
            // 
            // _btnOptionB
            // 
            _btnOptionB.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _btnOptionB.Location = new Point(330, 315);
            _btnOptionB.Name = "_btnOptionB";
            _btnOptionB.Size = new Size(318, 52);
            _btnOptionB.TabIndex = 5;
            _btnOptionB.UseVisualStyleBackColor = true;
            _btnOptionB.Click += OptionClicked;
            // 
            // _btnOptionA
            // 
            _btnOptionA.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _btnOptionA.Location = new Point(12, 315);
            _btnOptionA.Name = "_btnOptionA";
            _btnOptionA.Size = new Size(318, 52);
            _btnOptionA.TabIndex = 6;
            _btnOptionA.UseVisualStyleBackColor = true;
            _btnOptionA.Click += OptionClicked;
            // 
            // _btnOptionC
            // 
            _btnOptionC.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _btnOptionC.Location = new Point(12, 373);
            _btnOptionC.Name = "_btnOptionC";
            _btnOptionC.Size = new Size(318, 52);
            _btnOptionC.TabIndex = 7;
            _btnOptionC.UseVisualStyleBackColor = true;
            _btnOptionC.Click += OptionClicked;
            // 
            // _btnOptionD
            // 
            _btnOptionD.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _btnOptionD.Location = new Point(330, 373);
            _btnOptionD.Name = "_btnOptionD";
            _btnOptionD.Size = new Size(318, 52);
            _btnOptionD.TabIndex = 8;
            _btnOptionD.UseVisualStyleBackColor = true;
            _btnOptionD.Click += OptionClicked;
            // 
            // _lblFeedback
            // 
            _lblFeedback.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblFeedback.Location = new Point(10, 8);
            _lblFeedback.Name = "_lblFeedback";
            _lblFeedback.Size = new Size(636, 78);
            _lblFeedback.TabIndex = 9;
            _lblFeedback.Text = "Menunggu host memulai...";
            // 
            // _btnNext
            // 
            _btnNext.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _btnNext.Location = new Point(726, 546);
            _btnNext.Name = "_btnNext";
            _btnNext.Size = new Size(226, 43);
            _btnNext.TabIndex = 10;
            _btnNext.Text = "Soal Berikutnya";
            _btnNext.UseVisualStyleBackColor = true;
            _btnNext.Click += btnNext_Click;
            // 
            // _pnlDivider
            // 
            _pnlDivider.Location = new Point(654, 62);
            _pnlDivider.Name = "_pnlDivider";
            _pnlDivider.Size = new Size(1, 527);
            _pnlDivider.TabIndex = 11;
            // 
            // _lblBoard
            // 
            _lblBoard.AutoSize = true;
            _lblBoard.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblBoard.Location = new Point(661, 62);
            _lblBoard.Name = "_lblBoard";
            _lblBoard.Size = new Size(118, 22);
            _lblBoard.TabIndex = 12;
            _lblBoard.Text = "Leaderboard Live";
            // 
            // _gridBoard
            // 
            _gridBoard.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            _gridBoard.Columns.AddRange(new DataGridViewColumn[] { _colBoardPlayer, _colBoardSkor, _colBoardBenar });
            _gridBoard.Location = new Point(661, 87);
            _gridBoard.Name = "_gridBoard";
            _gridBoard.Size = new Size(291, 280);
            _gridBoard.TabIndex = 13;
            // 
            // _colBoardPlayer
            // 
            _colBoardPlayer.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _colBoardPlayer.HeaderText = "Player";
            _colBoardPlayer.Name = "_colBoardPlayer";
            // 
            // _colBoardSkor
            // 
            _colBoardSkor.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _colBoardSkor.HeaderText = "Skor";
            _colBoardSkor.Name = "_colBoardSkor";
            // 
            // _colBoardBenar
            // 
            _colBoardBenar.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _colBoardBenar.HeaderText = "Benar";
            _colBoardBenar.Name = "_colBoardBenar";
            // 
            // _lblRecap
            // 
            _lblRecap.Font = new Font("Plus Jakarta Sans", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblRecap.Location = new Point(10, 8);
            _lblRecap.Name = "_lblRecap";
            _lblRecap.Size = new Size(291, 108);
            _lblRecap.TabIndex = 14;
            // 
            // _pollTimer
            // 
            _pollTimer.Interval = 800;
            _pollTimer.Tick += pollTimer_Tick;
            // 
            // _uiTimer
            // 
            _uiTimer.Interval = 200;
            _uiTimer.Tick += uiTimer_Tick;
            // 
            // PlayerGameForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(964, 601);
            Controls.Add(_pnlEnd);
            Controls.Add(_pnlFeedback);
            Controls.Add(_pnlQuestion);
            Controls.Add(_progress);

            Controls.Add(_gridBoard);
            Controls.Add(_lblBoard);
            Controls.Add(_pnlDivider);
            Controls.Add(_btnNext);

            Controls.Add(_btnOptionD);
            Controls.Add(_btnOptionC);
            Controls.Add(_btnOptionA);
            Controls.Add(_btnOptionB);

            Controls.Add(_lblTotalTime);
            Controls.Add(_lblQuestionInfo);
            Controls.Add(_lblPerQuestionTime);
            Controls.Add(_lblStatus);
            Name = "PlayerGameForm";
            Text = "PlayerGameForm";
            FormClosed += PlayerGameForm_FormClosed;
            Load += PlayerGameForm_Load;
            Resize += PlayerGameForm_Resize;
            ((System.ComponentModel.ISupportInitialize)_gridBoard).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label _lblStatus;
        private Label _lblQuestionInfo;
        private Label _lblTotalTime;
        private Label _lblPerQuestionTime;
        private RichTextBox _rtbQuestion;
        private Button _btnOptionB;
        private Button _btnOptionA;
        private Button _btnOptionC;
        private Button _btnOptionD;
        private Label _lblFeedback;
        private Button _btnNext;
        private Panel _pnlDivider;
        private Label _lblBoard;
        private DataGridView _gridBoard;
        private DataGridViewTextBoxColumn _colBoardPlayer;
        private DataGridViewTextBoxColumn _colBoardSkor;
        private DataGridViewTextBoxColumn _colBoardBenar;
        private Label _lblRecap;
        private System.Windows.Forms.Timer _pollTimer;
        private System.Windows.Forms.Timer _uiTimer;
        private Brainrot.Services.SegmentedProgress _progress;
        private Brainrot.Services.BorderedPanel _pnlQuestion;
        private Brainrot.Services.BorderedPanel _pnlFeedback;
        private Brainrot.Services.BorderedPanel _pnlEnd;
    }
}