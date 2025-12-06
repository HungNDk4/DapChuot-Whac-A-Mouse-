
namespace DapChuot_SuperHammer_
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnPlay = new Button();
            picQ = new PictureBox();
            picW = new PictureBox();
            picE = new PictureBox();
            picD = new PictureBox();
            picS = new PictureBox();
            picA = new PictureBox();
            picC = new PictureBox();
            picX = new PictureBox();
            picZ = new PictureBox();
            countdownTimer = new System.Windows.Forms.Timer(components);
            gameTimer = new System.Windows.Forms.Timer(components);
            rbTimeMode = new RadioButton();
            rbLifeMode = new RadioButton();
            pnlMenu = new Panel();
            pnlModeSelect = new Panel();
            btnConfirmStart = new Button();
            btnExitGame = new Button();
            pictureBox1 = new PictureBox();
            pnlGame = new Panel();
            lblLives = new Label();
            lblCombo = new Label();
            lblScore = new Label();
            lblTime = new Label();
            tlpGameGrid = new TableLayoutPanel();
            pnlLoading = new Panel();
            loadingTimer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)picQ).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picW).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picE).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picS).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picC).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picX).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picZ).BeginInit();
            pnlMenu.SuspendLayout();
            pnlModeSelect.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlGame.SuspendLayout();
            tlpGameGrid.SuspendLayout();
            SuspendLayout();
            // 
            // btnPlay
            // 
            btnPlay.Anchor = AnchorStyles.Bottom;
            btnPlay.BackgroundImage = Properties.Resources.wooden_plank;
            btnPlay.BackgroundImageLayout = ImageLayout.Center;
            btnPlay.FlatAppearance.BorderSize = 0;
            btnPlay.FlatStyle = FlatStyle.Flat;
            btnPlay.Font = new Font("Comic Sans MS", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPlay.ForeColor = SystemColors.Window;
            btnPlay.Image = Properties.Resources.wooden_plank;
            btnPlay.Location = new Point(320, 355);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new Size(154, 51);
            btnPlay.TabIndex = 0;
            btnPlay.Text = "Bắt đầu";
            btnPlay.UseVisualStyleBackColor = true;
            btnPlay.Click += btnPlay_Click;
            // 
            // picQ
            // 
            picQ.Dock = DockStyle.Fill;
            picQ.Image = Properties.Resources.hole1;
            picQ.Location = new Point(3, 3);
            picQ.Name = "picQ";
            picQ.Size = new Size(142, 89);
            picQ.SizeMode = PictureBoxSizeMode.Zoom;
            picQ.TabIndex = 3;
            picQ.TabStop = false;
            // 
            // picW
            // 
            picW.Dock = DockStyle.Fill;
            picW.Image = Properties.Resources.hole1;
            picW.Location = new Point(151, 3);
            picW.Name = "picW";
            picW.Size = new Size(142, 89);
            picW.SizeMode = PictureBoxSizeMode.Zoom;
            picW.TabIndex = 4;
            picW.TabStop = false;
            // 
            // picE
            // 
            picE.Dock = DockStyle.Fill;
            picE.Image = Properties.Resources.hole1;
            picE.Location = new Point(299, 3);
            picE.Name = "picE";
            picE.Size = new Size(143, 89);
            picE.SizeMode = PictureBoxSizeMode.Zoom;
            picE.TabIndex = 5;
            picE.TabStop = false;
            // 
            // picD
            // 
            picD.Dock = DockStyle.Fill;
            picD.Image = Properties.Resources.hole1;
            picD.Location = new Point(299, 98);
            picD.Name = "picD";
            picD.Size = new Size(143, 89);
            picD.SizeMode = PictureBoxSizeMode.Zoom;
            picD.TabIndex = 8;
            picD.TabStop = false;
            // 
            // picS
            // 
            picS.Dock = DockStyle.Fill;
            picS.Image = Properties.Resources.hole1;
            picS.Location = new Point(151, 98);
            picS.Name = "picS";
            picS.Size = new Size(142, 89);
            picS.SizeMode = PictureBoxSizeMode.Zoom;
            picS.TabIndex = 7;
            picS.TabStop = false;
            // 
            // picA
            // 
            picA.Dock = DockStyle.Fill;
            picA.Image = Properties.Resources.hole1;
            picA.Location = new Point(3, 98);
            picA.Name = "picA";
            picA.Size = new Size(142, 89);
            picA.SizeMode = PictureBoxSizeMode.Zoom;
            picA.TabIndex = 6;
            picA.TabStop = false;
            // 
            // picC
            // 
            picC.Dock = DockStyle.Fill;
            picC.Image = Properties.Resources.hole1;
            picC.Location = new Point(299, 193);
            picC.Name = "picC";
            picC.Size = new Size(143, 91);
            picC.SizeMode = PictureBoxSizeMode.Zoom;
            picC.TabIndex = 11;
            picC.TabStop = false;
            // 
            // picX
            // 
            picX.Dock = DockStyle.Fill;
            picX.Image = Properties.Resources.hole1;
            picX.Location = new Point(151, 193);
            picX.Name = "picX";
            picX.Size = new Size(142, 91);
            picX.SizeMode = PictureBoxSizeMode.Zoom;
            picX.TabIndex = 10;
            picX.TabStop = false;
            // 
            // picZ
            // 
            picZ.Dock = DockStyle.Fill;
            picZ.Image = Properties.Resources.hole1;
            picZ.Location = new Point(3, 193);
            picZ.Name = "picZ";
            picZ.Size = new Size(142, 91);
            picZ.SizeMode = PictureBoxSizeMode.Zoom;
            picZ.TabIndex = 9;
            picZ.TabStop = false;
            // 
            // countdownTimer
            // 
            countdownTimer.Tick += countdownTimer_Tick1;
            // 
            // gameTimer
            // 
            gameTimer.Tick += gameTimer_Tick_1;
            // 
            // rbTimeMode
            // 
            rbTimeMode.Anchor = AnchorStyles.None;
            rbTimeMode.AutoSize = true;
            rbTimeMode.Checked = true;
            rbTimeMode.Font = new Font("Comic Sans MS", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbTimeMode.Location = new Point(308, 213);
            rbTimeMode.Name = "rbTimeMode";
            rbTimeMode.Size = new Size(172, 35);
            rbTimeMode.TabIndex = 13;
            rbTimeMode.TabStop = true;
            rbTimeMode.Text = "đua thời gian";
            rbTimeMode.UseVisualStyleBackColor = true;
            // 
            // rbLifeMode
            // 
            rbLifeMode.Anchor = AnchorStyles.None;
            rbLifeMode.AutoSize = true;
            rbLifeMode.Font = new Font("Comic Sans MS", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbLifeMode.Location = new Point(308, 281);
            rbLifeMode.Name = "rbLifeMode";
            rbLifeMode.Size = new Size(217, 35);
            rbLifeMode.TabIndex = 14;
            rbLifeMode.Text = "Sinh tồn(3 mạng)";
            rbLifeMode.UseVisualStyleBackColor = true;
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.Transparent;
            pnlMenu.BackgroundImage = Properties.Resources.background_menu;
            pnlMenu.BackgroundImageLayout = ImageLayout.Stretch;
            pnlMenu.Controls.Add(pnlModeSelect);
            pnlMenu.Controls.Add(btnPlay);
            pnlMenu.Controls.Add(btnExitGame);
            pnlMenu.Controls.Add(pictureBox1);
            pnlMenu.Dock = DockStyle.Fill;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(800, 450);
            pnlMenu.TabIndex = 16;
            // 
            // pnlModeSelect
            // 
            pnlModeSelect.BackgroundImage = Properties.Resources.wooden_board;
            pnlModeSelect.BackgroundImageLayout = ImageLayout.Stretch;
            pnlModeSelect.Controls.Add(btnConfirmStart);
            pnlModeSelect.Controls.Add(rbTimeMode);
            pnlModeSelect.Controls.Add(rbLifeMode);
            pnlModeSelect.Location = new Point(0, 0);
            pnlModeSelect.Name = "pnlModeSelect";
            pnlModeSelect.Size = new Size(800, 450);
            pnlModeSelect.TabIndex = 17;
            pnlModeSelect.Visible = false;
            // 
            // btnConfirmStart
            // 
            btnConfirmStart.Anchor = AnchorStyles.None;
            btnConfirmStart.BackgroundImage = Properties.Resources.wooden_plank;
            btnConfirmStart.BackgroundImageLayout = ImageLayout.Center;
            btnConfirmStart.FlatAppearance.BorderSize = 0;
            btnConfirmStart.FlatStyle = FlatStyle.Flat;
            btnConfirmStart.Font = new Font("Comic Sans MS", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnConfirmStart.ForeColor = SystemColors.Window;
            btnConfirmStart.Image = Properties.Resources.wooden_plank;
            btnConfirmStart.Location = new Point(336, 393);
            btnConfirmStart.Name = "btnConfirmStart";
            btnConfirmStart.Size = new Size(154, 51);
            btnConfirmStart.TabIndex = 15;
            btnConfirmStart.Text = "Chiến";
            btnConfirmStart.UseVisualStyleBackColor = true;
            btnConfirmStart.Click += btnConfirmStart_Click;
            // 
            // btnExitGame
            // 
            btnExitGame.Anchor = AnchorStyles.Bottom;
            btnExitGame.BackgroundImageLayout = ImageLayout.Stretch;
            btnExitGame.FlatAppearance.BorderSize = 0;
            btnExitGame.FlatStyle = FlatStyle.Flat;
            btnExitGame.Font = new Font("Comic Sans MS", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnExitGame.ForeColor = SystemColors.Window;
            btnExitGame.Image = Properties.Resources.wooden_plank;
            btnExitGame.Location = new Point(508, 355);
            btnExitGame.Name = "btnExitGame";
            btnExitGame.Size = new Size(159, 51);
            btnExitGame.TabIndex = 15;
            btnExitGame.Text = "Thoát";
            btnExitGame.UseVisualStyleBackColor = true;
            btnExitGame.Click += btnExit_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.ErrorImage = null;
            pictureBox1.Image = Properties.Resources.Logo;
            pictureBox1.Location = new Point(-43, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(606, 322);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 16;
            pictureBox1.TabStop = false;
            // 
            // pnlGame
            // 
            pnlGame.BackColor = Color.Transparent;
            pnlGame.BackgroundImage = Properties.Resources.bg;
            pnlGame.BackgroundImageLayout = ImageLayout.Stretch;
            pnlGame.Controls.Add(lblLives);
            pnlGame.Controls.Add(lblCombo);
            pnlGame.Controls.Add(lblScore);
            pnlGame.Controls.Add(lblTime);
            pnlGame.Controls.Add(tlpGameGrid);
            pnlGame.Dock = DockStyle.Fill;
            pnlGame.Location = new Point(0, 0);
            pnlGame.Name = "pnlGame";
            pnlGame.Size = new Size(800, 450);
            pnlGame.TabIndex = 16;
            pnlGame.Paint += pnlGame_Paint;
            // 
            // lblLives
            // 
            lblLives.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblLives.AutoSize = true;
            lblLives.BackColor = Color.Transparent;
            lblLives.Font = new Font("Comic Sans MS", 16.2F);
            lblLives.Location = new Point(641, 43);
            lblLives.Name = "lblLives";
            lblLives.Size = new Size(120, 39);
            lblLives.TabIndex = 36;
            lblLives.Text = "mạng: 3";
            // 
            // lblCombo
            // 
            lblCombo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCombo.AutoSize = true;
            lblCombo.BackColor = Color.Transparent;
            lblCombo.Font = new Font("Comic Sans MS", 16.2F);
            lblCombo.Location = new Point(641, 82);
            lblCombo.Name = "lblCombo";
            lblCombo.Size = new Size(153, 39);
            lblCombo.TabIndex = 35;
            lblCombo.Text = "Combo: 0x";
            // 
            // lblScore
            // 
            lblScore.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblScore.AutoSize = true;
            lblScore.BackColor = Color.Transparent;
            lblScore.Font = new Font("Comic Sans MS", 16.2F);
            lblScore.Location = new Point(641, 4);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(127, 39);
            lblScore.TabIndex = 33;
            lblScore.Text = "Score: 0";
            // 
            // lblTime
            // 
            lblTime.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTime.AutoSize = true;
            lblTime.BackColor = Color.Transparent;
            lblTime.Font = new Font("Comic Sans MS", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTime.Location = new Point(641, 43);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(138, 39);
            lblTime.TabIndex = 34;
            lblTime.Text = "Time : 30";
            // 
            // tlpGameGrid
            // 
            tlpGameGrid.ColumnCount = 3;
            tlpGameGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tlpGameGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            tlpGameGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333359F));
            tlpGameGrid.Controls.Add(picE, 2, 0);
            tlpGameGrid.Controls.Add(picA, 0, 1);
            tlpGameGrid.Controls.Add(picS, 1, 1);
            tlpGameGrid.Controls.Add(picD, 2, 1);
            tlpGameGrid.Controls.Add(picX, 1, 2);
            tlpGameGrid.Controls.Add(picC, 2, 2);
            tlpGameGrid.Controls.Add(picZ, 0, 2);
            tlpGameGrid.Controls.Add(picQ, 0, 0);
            tlpGameGrid.Controls.Add(picW, 1, 0);
            tlpGameGrid.Location = new Point(197, 151);
            tlpGameGrid.Name = "tlpGameGrid";
            tlpGameGrid.RowCount = 3;
            tlpGameGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tlpGameGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tlpGameGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tlpGameGrid.Size = new Size(445, 287);
            tlpGameGrid.TabIndex = 17;
            // 
            // pnlLoading
            // 
            pnlLoading.BackgroundImage = Properties.Resources.background_loading;
            pnlLoading.BackgroundImageLayout = ImageLayout.Stretch;
            pnlLoading.Dock = DockStyle.Fill;
            pnlLoading.Location = new Point(0, 0);
            pnlLoading.Name = "pnlLoading";
            pnlLoading.Size = new Size(800, 450);
            pnlLoading.TabIndex = 37;
            // 
            // loadingTimer
            // 
            loadingTimer.Interval = 50;
            loadingTimer.Tick += loadingTimer_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Center;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlLoading);
            Controls.Add(pnlGame);
            Controls.Add(pnlMenu);
            KeyPreview = true;
            Name = "Form1";
            Text = "Form1";
            FormClosed += Form1_FormClosed;
            Load += Form1_Load;
            KeyDown += Form1_KeyDown;
            Resize += Form1_Resize;
            ((System.ComponentModel.ISupportInitialize)picQ).EndInit();
            ((System.ComponentModel.ISupportInitialize)picW).EndInit();
            ((System.ComponentModel.ISupportInitialize)picE).EndInit();
            ((System.ComponentModel.ISupportInitialize)picD).EndInit();
            ((System.ComponentModel.ISupportInitialize)picS).EndInit();
            ((System.ComponentModel.ISupportInitialize)picA).EndInit();
            ((System.ComponentModel.ISupportInitialize)picC).EndInit();
            ((System.ComponentModel.ISupportInitialize)picX).EndInit();
            ((System.ComponentModel.ISupportInitialize)picZ).EndInit();
            pnlMenu.ResumeLayout(false);
            pnlModeSelect.ResumeLayout(false);
            pnlModeSelect.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlGame.ResumeLayout(false);
            pnlGame.PerformLayout();
            tlpGameGrid.ResumeLayout(false);
            ResumeLayout(false);
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void mole_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Button btnPlay;
        private PictureBox picQ;
        private PictureBox picW;
        private PictureBox picE;
        private PictureBox picD;
        private PictureBox picS;
        private PictureBox picA;
        private PictureBox picC;
        private PictureBox picX;
        private PictureBox picZ;
        private System.Windows.Forms.Timer countdownTimer;
        private System.Windows.Forms.Timer gameTimer;
        private RadioButton rbTimeMode;
        private RadioButton rbLifeMode;
        private Panel pnlMenu;
        private Button btnExitGame;
        private Panel pnlGame;
        private PictureBox pictureBox1;
        private Panel pnlModeSelect;
        private Button btnConfirmStart;
        private TableLayoutPanel tlpGameGrid;
        private Label lblLives;
        private Label lblCombo;
        private Label lblScore;
        private Label lblTime;
        private Panel pnlLoading;
        private System.Windows.Forms.Timer loadingTimer;
        private ProgressBar pgbLoading;
    }
}
