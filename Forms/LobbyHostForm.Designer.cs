namespace Brainrot.Forms
{
    partial class LobbyHostForm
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
            _lblCode = new Label();
            _lblCount = new Label();
            _gridPlayers = new DataGridView();
            _colPlayerId = new DataGridViewTextBoxColumn();
            _colNickname = new DataGridViewTextBoxColumn();
            _colJoinedAt = new DataGridViewTextBoxColumn();
            _menuPlayers = new ContextMenuStrip(components);
            _timer = new System.Windows.Forms.Timer(components);
            _menuKick = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)_gridPlayers).BeginInit();
            _menuPlayers.SuspendLayout();
            SuspendLayout();
            // 
            // _lblTitle
            // 
            _lblTitle.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblTitle.Location = new Point(12, 9);
            _lblTitle.Name = "_lblTitle";
            _lblTitle.Size = new Size(520, 23);
            _lblTitle.TabIndex = 0;
            _lblTitle.Text = "Kode Lobby (bagikan ke player):";
            _lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // _lblCode
            // 
            _lblCode.Font = new Font("Bungee", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblCode.Location = new Point(12, 52);
            _lblCode.Name = "_lblCode";
            _lblCode.Size = new Size(520, 85);
            _lblCode.TabIndex = 1;
            _lblCode.Text = "------";
            _lblCode.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // _lblCount
            // 
            _lblCount.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _lblCount.Location = new Point(12, 148);
            _lblCount.Name = "_lblCount";
            _lblCount.Size = new Size(134, 23);
            _lblCount.TabIndex = 2;
            _lblCount.Text = "Player bergabung: 0";
            _lblCount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // _gridPlayers
            // 
            _gridPlayers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            _gridPlayers.Columns.AddRange(new DataGridViewColumn[] { _colPlayerId, _colNickname, _colJoinedAt });
            _gridPlayers.ContextMenuStrip = _menuPlayers;
            _gridPlayers.Location = new Point(12, 174);
            _gridPlayers.Name = "_gridPlayers";
            _gridPlayers.Size = new Size(520, 273);
            _gridPlayers.TabIndex = 3;
            // 
            // _colPlayerId
            // 
            _colPlayerId.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _colPlayerId.HeaderText = "PlayerId";
            _colPlayerId.Name = "_colPlayerId";
            // 
            // _colNickname
            // 
            _colNickname.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _colNickname.HeaderText = "Player";
            _colNickname.Name = "_colNickname";
            // 
            // _colJoinedAt
            // 
            _colJoinedAt.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _colJoinedAt.HeaderText = "Bergabung";
            _colJoinedAt.Name = "_colJoinedAt";
            // 
            // _menuPlayers
            // 
            _menuPlayers.Font = new Font("Plus Jakarta Sans", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            _menuPlayers.Items.AddRange(new ToolStripItem[] { _menuKick });
            _menuPlayers.Name = "_menuPlayers";
            _menuPlayers.Size = new Size(173, 28);
            // 
            // _timer
            // 
            _timer.Tick += _timer_Tick;
            // 
            // _menuKick
            // 
            _menuKick.Name = "_menuKick";
            _menuKick.Size = new Size(172, 24);
            _menuKick.Text = "Keluarkan Player";
            _menuKick.Click += _menuKick_Click;
            // 
            // LobbyHostForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(544, 474);
            Controls.Add(_gridPlayers);
            Controls.Add(_lblCount);
            Controls.Add(_lblCode);
            Controls.Add(_lblTitle);
            Name = "LobbyHostForm";
            Text = "LobbyHostForm";
            FormClosed += LobbyHostForm_FormClosed;
            Load += LobbyHostForm_Load;
            ((System.ComponentModel.ISupportInitialize)_gridPlayers).EndInit();
            _menuPlayers.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label _lblTitle;
        private Label _lblCode;
        private Label _lblCount;
        private DataGridView _gridPlayers;
        private DataGridViewTextBoxColumn _colPlayerId;
        private DataGridViewTextBoxColumn _colNickname;
        private DataGridViewTextBoxColumn _colJoinedAt;
        private ContextMenuStrip _menuPlayers;
        private System.Windows.Forms.Timer _timer;
        private ToolStripMenuItem _menuKick;
    }
}