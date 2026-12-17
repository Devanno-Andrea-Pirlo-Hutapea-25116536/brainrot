namespace Brainrot.Forms
{
    partial class QuestionEditForm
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
            _lblType = new Label();
            _cmbType = new ComboBox();
            _lblSource = new Label();
            _lblQuestion = new Label();
            _rtbText = new RichTextBox();
            _lblOptions = new Label();
            _lblHint = new Label();
            _lblOptA = new Label();
            _txtA = new TextBox();
            _txtB = new TextBox();
            _txtC = new TextBox();
            _txtD = new TextBox();
            _lblOptB = new Label();
            _lblOptC = new Label();
            _lblOptD = new Label();
            _lblKey = new Label();
            _rbA = new RadioButton();
            _rbB = new RadioButton();
            _rbD = new RadioButton();
            _rbC = new RadioButton();
            _lblExplanation = new Label();
            _rtbExplanation = new RichTextBox();
            _lblDifficulty = new Label();
            _numDifficulty = new NumericUpDown();
            _lblTime = new Label();
            _numTime = new NumericUpDown();
            _lblPoints = new Label();
            _numPoints = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)_numDifficulty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_numTime).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_numPoints).BeginInit();
            SuspendLayout();
            // 
            // _lblType
            // 
            _lblType.AutoSize = true;
            _lblType.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblType.Location = new Point(22, 21);
            _lblType.Name = "_lblType";
            _lblType.Size = new Size(64, 20);
            _lblType.TabIndex = 0;
            _lblType.Text = "Tipe Soal:";
            // 
            // _cmbType
            // 
            _cmbType.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _cmbType.FormattingEnabled = true;
            _cmbType.Location = new Point(92, 18);
            _cmbType.Name = "_cmbType";
            _cmbType.Size = new Size(158, 28);
            _cmbType.TabIndex = 1;
            // 
            // _lblSource
            // 
            _lblSource.AutoSize = true;
            _lblSource.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblSource.Location = new Point(270, 21);
            _lblSource.Name = "_lblSource";
            _lblSource.Size = new Size(100, 20);
            _lblSource.TabIndex = 2;
            _lblSource.Text = "Sumber: Manual";
            // 
            // _lblQuestion
            // 
            _lblQuestion.AutoSize = true;
            _lblQuestion.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblQuestion.Location = new Point(22, 59);
            _lblQuestion.Name = "_lblQuestion";
            _lblQuestion.Size = new Size(79, 20);
            _lblQuestion.TabIndex = 3;
            _lblQuestion.Text = "Pertanyaan: ";
            // 
            // _rtbText
            // 
            _rtbText.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _rtbText.Location = new Point(22, 82);
            _rtbText.Name = "_rtbText";
            _rtbText.Size = new Size(640, 105);
            _rtbText.TabIndex = 4;
            _rtbText.Text = "";
            // 
            // _lblOptions
            // 
            _lblOptions.AutoSize = true;
            _lblOptions.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblOptions.Location = new Point(24, 199);
            _lblOptions.Name = "_lblOptions";
            _lblOptions.Size = new Size(93, 20);
            _lblOptions.TabIndex = 5;
            _lblOptions.Text = "Opsi Jawaban:";
            // 
            // _lblHint
            // 
            _lblHint.AutoSize = true;
            _lblHint.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblHint.Location = new Point(215, 199);
            _lblHint.Name = "_lblHint";
            _lblHint.Size = new Size(281, 20);
            _lblHint.TabIndex = 6;
            _lblHint.Text = "Untuk FillBlank, tandai bagian kosong dengan _____.";
            // 
            // _lblOptA
            // 
            _lblOptA.AutoSize = true;
            _lblOptA.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblOptA.Location = new Point(22, 234);
            _lblOptA.Name = "_lblOptA";
            _lblOptA.Size = new Size(51, 20);
            _lblOptA.TabIndex = 7;
            _lblOptA.Text = "Opsi A:";
            // 
            // _txtA
            // 
            _txtA.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _txtA.Location = new Point(79, 234);
            _txtA.Name = "_txtA";
            _txtA.Size = new Size(583, 23);
            _txtA.TabIndex = 8;
            // 
            // _txtB
            // 
            _txtB.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _txtB.Location = new Point(79, 274);
            _txtB.Name = "_txtB";
            _txtB.Size = new Size(583, 23);
            _txtB.TabIndex = 10;
            // 
            // _txtC
            // 
            _txtC.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _txtC.Location = new Point(79, 314);
            _txtC.Name = "_txtC";
            _txtC.Size = new Size(583, 23);
            _txtC.TabIndex = 12;
            // 
            // _txtD
            // 
            _txtD.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _txtD.Location = new Point(79, 354);
            _txtD.Name = "_txtD";
            _txtD.Size = new Size(583, 23);
            _txtD.TabIndex = 14;
            // 
            // _lblOptB
            // 
            _lblOptB.AutoSize = true;
            _lblOptB.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblOptB.Location = new Point(22, 274);
            _lblOptB.Name = "_lblOptB";
            _lblOptB.Size = new Size(50, 20);
            _lblOptB.TabIndex = 15;
            _lblOptB.Text = "Opsi B:";
            // 
            // _lblOptC
            // 
            _lblOptC.AutoSize = true;
            _lblOptC.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblOptC.Location = new Point(22, 314);
            _lblOptC.Name = "_lblOptC";
            _lblOptC.Size = new Size(52, 20);
            _lblOptC.TabIndex = 16;
            _lblOptC.Text = "Opsi C:";
            // 
            // _lblOptD
            // 
            _lblOptD.AutoSize = true;
            _lblOptD.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblOptD.Location = new Point(22, 354);
            _lblOptD.Name = "_lblOptD";
            _lblOptD.Size = new Size(52, 20);
            _lblOptD.TabIndex = 17;
            _lblOptD.Text = "Opsi D:";
            // 
            // _lblKey
            // 
            _lblKey.AutoSize = true;
            _lblKey.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblKey.Location = new Point(22, 393);
            _lblKey.Name = "_lblKey";
            _lblKey.Size = new Size(97, 20);
            _lblKey.TabIndex = 18;
            _lblKey.Text = "Kunci Jawaban:";
            // 
            // _rbA
            // 
            _rbA.AutoSize = true;
            _rbA.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _rbA.Location = new Point(125, 393);
            _rbA.Name = "_rbA";
            _rbA.Size = new Size(35, 24);
            _rbA.TabIndex = 19;
            _rbA.TabStop = true;
            _rbA.Text = "A";
            _rbA.UseVisualStyleBackColor = true;
            // 
            // _rbB
            // 
            _rbB.AutoSize = true;
            _rbB.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _rbB.Location = new Point(166, 393);
            _rbB.Name = "_rbB";
            _rbB.Size = new Size(35, 24);
            _rbB.TabIndex = 20;
            _rbB.TabStop = true;
            _rbB.Text = "B";
            _rbB.UseVisualStyleBackColor = true;
            // 
            // _rbD
            // 
            _rbD.AutoSize = true;
            _rbD.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _rbD.Location = new Point(248, 393);
            _rbD.Name = "_rbD";
            _rbD.Size = new Size(36, 24);
            _rbD.TabIndex = 22;
            _rbD.TabStop = true;
            _rbD.Text = "D";
            _rbD.UseVisualStyleBackColor = true;
            // 
            // _rbC
            // 
            _rbC.AutoSize = true;
            _rbC.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _rbC.Location = new Point(207, 393);
            _rbC.Name = "_rbC";
            _rbC.Size = new Size(36, 24);
            _rbC.TabIndex = 21;
            _rbC.TabStop = true;
            _rbC.Text = "C";
            _rbC.UseVisualStyleBackColor = true;
            // 
            // _lblExplanation
            // 
            _lblExplanation.AutoSize = true;
            _lblExplanation.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblExplanation.Location = new Point(24, 417);
            _lblExplanation.Name = "_lblExplanation";
            _lblExplanation.Size = new Size(74, 20);
            _lblExplanation.TabIndex = 23;
            _lblExplanation.Text = "Penjelasan:";
            // 
            // _rtbExplanation
            // 
            _rtbExplanation.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _rtbExplanation.Location = new Point(24, 440);
            _rtbExplanation.Name = "_rtbExplanation";
            _rtbExplanation.Size = new Size(638, 96);
            _rtbExplanation.TabIndex = 24;
            _rtbExplanation.Text = "";
            // 
            // _lblDifficulty
            // 
            _lblDifficulty.AutoSize = true;
            _lblDifficulty.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblDifficulty.Location = new Point(24, 552);
            _lblDifficulty.Name = "_lblDifficulty";
            _lblDifficulty.Size = new Size(65, 20);
            _lblDifficulty.TabIndex = 25;
            _lblDifficulty.Text = "Kesulitan:";
            // 
            // _numDifficulty
            // 
            _numDifficulty.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _numDifficulty.Location = new Point(95, 552);
            _numDifficulty.Name = "_numDifficulty";
            _numDifficulty.Size = new Size(120, 23);
            _numDifficulty.TabIndex = 26;
            // 
            // _lblTime
            // 
            _lblTime.AutoSize = true;
            _lblTime.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblTime.Location = new Point(232, 552);
            _lblTime.Name = "_lblTime";
            _lblTime.Size = new Size(80, 20);
            _lblTime.TabIndex = 27;
            _lblTime.Text = "Waktu (dtk):";
            // 
            // _numTime
            // 
            _numTime.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _numTime.Location = new Point(318, 552);
            _numTime.Name = "_numTime";
            _numTime.Size = new Size(120, 23);
            _numTime.TabIndex = 28;
            // 
            // _lblPoints
            // 
            _lblPoints.AutoSize = true;
            _lblPoints.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblPoints.Location = new Point(464, 552);
            _lblPoints.Name = "_lblPoints";
            _lblPoints.Size = new Size(38, 20);
            _lblPoints.TabIndex = 29;
            _lblPoints.Text = "Poin:";
            // 
            // _numPoints
            // 
            _numPoints.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _numPoints.Location = new Point(508, 552);
            _numPoints.Name = "_numPoints";
            _numPoints.Size = new Size(120, 23);
            _numPoints.TabIndex = 30;
            // 
            // QuestionEditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 601);
            Controls.Add(_numPoints);
            Controls.Add(_lblPoints);
            Controls.Add(_numTime);
            Controls.Add(_lblTime);
            Controls.Add(_numDifficulty);
            Controls.Add(_lblDifficulty);
            Controls.Add(_rtbExplanation);
            Controls.Add(_lblExplanation);
            Controls.Add(_rbD);
            Controls.Add(_rbC);
            Controls.Add(_rbB);
            Controls.Add(_rbA);
            Controls.Add(_lblKey);
            Controls.Add(_lblOptD);
            Controls.Add(_lblOptC);
            Controls.Add(_lblOptB);
            Controls.Add(_txtD);
            Controls.Add(_txtC);
            Controls.Add(_txtB);
            Controls.Add(_txtA);
            Controls.Add(_lblOptA);
            Controls.Add(_lblHint);
            Controls.Add(_lblOptions);
            Controls.Add(_rtbText);
            Controls.Add(_lblQuestion);
            Controls.Add(_lblSource);
            Controls.Add(_cmbType);
            Controls.Add(_lblType);
            Name = "QuestionEditForm";
            Text = "QuestionEditForm";
            ((System.ComponentModel.ISupportInitialize)_numDifficulty).EndInit();
            ((System.ComponentModel.ISupportInitialize)_numTime).EndInit();
            ((System.ComponentModel.ISupportInitialize)_numPoints).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label _lblType;
        private ComboBox _cmbType;
        private Label _lblSource;
        private Label _lblQuestion;
        private RichTextBox _rtbText;
        private Label _lblOptions;
        private Label _lblHint;
        private Label _lblOptA;
        private TextBox _txtA;
        private TextBox _txtB;
        private TextBox _txtC;
        private TextBox _txtD;
        private Label _lblOptB;
        private Label _lblOptC;
        private Label _lblOptD;
        private Label _lblKey;
        private RadioButton _rbA;
        private RadioButton _rbB;
        private RadioButton _rbD;
        private RadioButton _rbC;
        private Label _lblExplanation;
        private RichTextBox _rtbExplanation;
        private Label _lblDifficulty;
        private NumericUpDown _numDifficulty;
        private Label _lblTime;
        private NumericUpDown _numTime;
        private Label _lblPoints;
        private NumericUpDown _numPoints;
    }
}