namespace Brainrot.Forms
{
    partial class QuizEditorForm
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
            _lblHost = new Label();
            _lblTitle = new Label();
            _txtHost = new TextBox();
            _txtTitle = new TextBox();
            _lblSubject = new Label();
            _txtSubject = new TextBox();
            _lblMaterialTitle = new Label();
            _btnUpload = new Button();
            _lblMaterialInfo = new Label();
            _rtbMaterial = new RichTextBox();
            _lblNote = new Label();
            SuspendLayout();
            // 
            // _lblHost
            // 
            _lblHost.AutoSize = true;
            _lblHost.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblHost.Location = new Point(12, 32);
            _lblHost.Name = "_lblHost";
            _lblHost.Size = new Size(76, 20);
            _lblHost.TabIndex = 0;
            _lblHost.Text = "Nama Host:";
            // 
            // _lblTitle
            // 
            _lblTitle.AutoSize = true;
            _lblTitle.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblTitle.Location = new Point(12, 68);
            _lblTitle.Name = "_lblTitle";
            _lblTitle.Size = new Size(70, 20);
            _lblTitle.TabIndex = 1;
            _lblTitle.Text = "Judul Quiz:";
            // 
            // _txtHost
            // 
            _txtHost.Location = new Point(94, 33);
            _txtHost.Name = "_txtHost";
            _txtHost.Size = new Size(598, 23);
            _txtHost.TabIndex = 2;
            // 
            // _txtTitle
            // 
            _txtTitle.Location = new Point(94, 69);
            _txtTitle.Name = "_txtTitle";
            _txtTitle.Size = new Size(598, 23);
            _txtTitle.TabIndex = 3;
            // 
            // _lblSubject
            // 
            _lblSubject.AutoSize = true;
            _lblSubject.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblSubject.Location = new Point(12, 105);
            _lblSubject.Name = "_lblSubject";
            _lblSubject.Size = new Size(52, 20);
            _lblSubject.TabIndex = 4;
            _lblSubject.Text = "Subjek:";
            // 
            // _txtSubject
            // 
            _txtSubject.Location = new Point(94, 106);
            _txtSubject.Name = "_txtSubject";
            _txtSubject.Size = new Size(598, 23);
            _txtSubject.TabIndex = 5;
            // 
            // _lblMaterialTitle
            // 
            _lblMaterialTitle.AutoSize = true;
            _lblMaterialTitle.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblMaterialTitle.Location = new Point(12, 148);
            _lblMaterialTitle.Name = "_lblMaterialTitle";
            _lblMaterialTitle.Size = new Size(184, 20);
            _lblMaterialTitle.TabIndex = 6;
            _lblMaterialTitle.Text = "Materi (untuk generate soal AI):";
            // 
            // _btnUpload
            // 
            _btnUpload.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _btnUpload.Location = new Point(12, 185);
            _btnUpload.Name = "_btnUpload";
            _btnUpload.Size = new Size(248, 41);
            _btnUpload.TabIndex = 7;
            _btnUpload.Text = "Upload Materi (.txt/.pdf/.docx/.pptx)";
            _btnUpload.UseVisualStyleBackColor = true;
            _btnUpload.Click += _btnUpload_Click;
            // 
            // _lblMaterialInfo
            // 
            _lblMaterialInfo.AutoSize = true;
            _lblMaterialInfo.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblMaterialInfo.Location = new Point(278, 195);
            _lblMaterialInfo.Name = "_lblMaterialInfo";
            _lblMaterialInfo.Size = new Size(381, 20);
            _lblMaterialInfo.TabIndex = 8;
            _lblMaterialInfo.Text = "Belum ada materi. Upload file atau tempel teks langsung di bawah";
            // 
            // _rtbMaterial
            // 
            _rtbMaterial.Location = new Point(12, 232);
            _rtbMaterial.Name = "_rtbMaterial";
            _rtbMaterial.Size = new Size(680, 186);
            _rtbMaterial.TabIndex = 9;
            _rtbMaterial.Text = "";
            // 
            // _lblNote
            // 
            _lblNote.AutoSize = true;
            _lblNote.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblNote.Location = new Point(12, 421);
            _lblNote.Name = "_lblNote";
            _lblNote.Size = new Size(280, 20);
            _lblNote.TabIndex = 10;
            _lblNote.Text = "Kode lobby dibuat otomatis saat quiz disimpan.";
            // 
            // QuizEditorForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(704, 461);
            Controls.Add(_lblNote);
            Controls.Add(_rtbMaterial);
            Controls.Add(_lblMaterialInfo);
            Controls.Add(_btnUpload);
            Controls.Add(_lblMaterialTitle);
            Controls.Add(_txtSubject);
            Controls.Add(_lblSubject);
            Controls.Add(_txtTitle);
            Controls.Add(_txtHost);
            Controls.Add(_lblTitle);
            Controls.Add(_lblHost);
            Name = "QuizEditorForm";
            Text = "QuizEditorForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label _lblHost;
        private Label _lblTitle;
        private TextBox _txtHost;
        private TextBox _txtTitle;
        private Label _lblSubject;
        private TextBox _txtSubject;
        private Label _lblMaterialTitle;
        private Button _btnUpload;
        private Label _lblMaterialInfo;
        private RichTextBox _rtbMaterial;
        private Label _lblNote;
    }
}