#nullable disable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace DapChuot_SuperHammer_
{

    public partial class Form1 : Form
    {
        // Khai báo trình phát nhạc nền
        WMPLib.WindowsMediaPlayer backgroundMusic = new WMPLib.WindowsMediaPlayer();

        // Khai báo trình phát hiệu ứng (Dùng SoundPlayer có sẵn của .NET)
        System.Media.SoundPlayer hitSound = new System.Media.SoundPlayer("hit.wav");
        System.Media.SoundPlayer boomSound = new System.Media.SoundPlayer("boom.wav");
        // === KHAI BÁO BIẾN ===
        Random ran = new Random();
        int score = 0;
        int timeLeft = 0;
        int combo = 0;
        int lives = 3;
        bool isSurvivalMode = false;
        int loadingValue = 0;

        List<PictureBox> allMoles = new List<PictureBox>();
        Dictionary<Keys, PictureBox> keyMoleMap = new Dictionary<Keys, PictureBox>();
        PictureBox activeMole = null;
        Keys activeKey;


        Image moleImage;
        Image holeImage;
        Image hitImage;
        Image bombImage;

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true; // Vẽ ở bộ nhớ đệm trước rồi mới hiện ra
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint, true);
        }

        private void Form1_Load(object sender, EventArgs e)
        {


            moleImage = Properties.Resources.mole1;
            holeImage = Properties.Resources.hole1;
            hitImage = Properties.Resources.molehit1;
            bombImage = Properties.Resources.bomb1;

            allMoles.Add(picQ); allMoles.Add(picW); allMoles.Add(picE);
            allMoles.Add(picA); allMoles.Add(picS); allMoles.Add(picD);
            allMoles.Add(picZ); allMoles.Add(picX); allMoles.Add(picC);

            keyMoleMap.Add(Keys.Q, picQ); keyMoleMap.Add(Keys.W, picW); keyMoleMap.Add(Keys.E, picE);
            keyMoleMap.Add(Keys.A, picA); keyMoleMap.Add(Keys.S, picS); keyMoleMap.Add(Keys.D, picD);
            keyMoleMap.Add(Keys.Z, picZ); keyMoleMap.Add(Keys.X, picX); keyMoleMap.Add(Keys.C, picC);


            countdownTimer.Interval = 1000;
            gameTimer.Interval = 800;
            this.KeyDown += Form1_KeyDown;

            // Trick focus (Giữ nguyên)
            foreach (Control c in this.Controls)
            {
                c.PreviewKeyDown += (s, args) => { args.IsInputKey = true; };
            }

            try
            {
                backgroundMusic.URL = "music.wav"; // Tên file bạn đã copy vào bin/Debug
                backgroundMusic.settings.setMode("loop", true); // Cho lặp lại vô tận
                backgroundMusic.settings.volume = 15; // Âm lượng vừa phải (0-100)
                                                      // Lưu ý: Nhạc sẽ tự chạy khi gán URL
            }
            catch { }



            ShowMenu();
            // === CẤU HÌNH LOADING ===
            pnlLoading.Visible = true; // Hiện màn hình chờ
            pnlLoading.Dock = DockStyle.Fill;
            pnlLoading.BringToFront(); // Đảm bảo nó che hết mọi thứ

            // Ẩn các cái khác đi cho nhẹ
            pnlMenu.Visible = false;
            pnlGame.Visible = false;

            // Bắt đầu chạy Loading
            loadingTimer.Start();

            // MẸO: Gọi Resize ngay lúc này để nó tính toán ngầm bên dưới
            Form1_Resize(this, EventArgs.Empty);


        }

        // === HÀM CHUYỂN CẢNH (Mới) ===
        private void ShowMenu()
        {
            // Dừng vẽ
            this.SuspendLayout();

            pnlMenu.Visible = true;
            pnlGame.Visible = false;
            pnlModeSelect.Visible = false;

            this.BackgroundImage = Properties.Resources.background__Game; // Hoặc background_menu

            // Tính toán lại vị trí cho Menu (đề phòng lúc chơi game bạn resize cửa sổ)
            Form1_Resize(this, EventArgs.Empty);

            // Vẽ lại
            this.ResumeLayout();

            gameTimer.Stop();
            countdownTimer.Stop();
        }

        private void StartGame()
        {
            pnlMenu.Visible = false; // Ẩn Menu
            pnlGame.Visible = true;  // Hiện Game

            // 1. Reset chỉ số
            score = 0;
            combo = 0;
            lblScore.Text = "Điểm: 0";
            lblCombo.Text = "Combo: 0x";
            gameTimer.Interval = 800;


            if (rbLifeMode.Checked)
            {
                isSurvivalMode = true;
                lives = 3;
                lblLives.Text = "Mạng: " + lives;
                lblTime.Text = "";
            }
            else
            {
                isSurvivalMode = false;
                timeLeft = 30;
                lblTime.Text = "Time: 30";
                lblLives.Text = "";
            }

            // 3. Focus & Start
            this.Focus();
            if (!isSurvivalMode) countdownTimer.Start();
            gameTimer.Start();

            Form1_Resize(this, EventArgs.Empty);
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            pnlModeSelect.Visible = true;
            pnlModeSelect.BringToFront();

            Form1_Resize(this, EventArgs.Empty);
        }


        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // === LOGIC GAME (Giữ nguyên logic cũ, chỉ sửa GameOver) ===
        private void gameTimer_Tick_1(object sender, EventArgs e)
        {
            if (activeMole != null)
            {
                // Check Miss chuột
                if (activeMole.Tag.ToString() == "mole")
                {
                    combo = 0;
                    lblCombo.Text = "Combo: 0x";
                    if (isSurvivalMode)
                    {
                        lives--;
                        lblLives.Text = "Mạng: " + lives;
                        if (lives <= 0) { GameOver(); return; }
                    }
                }
                activeMole.Image = holeImage;
            }

            int index = ran.Next(0, allMoles.Count);
            activeMole = allMoles[index];
            activeKey = keyMoleMap.FirstOrDefault(x => x.Value == activeMole).Key;


            if (ran.Next(0, 10) < 2)
            {
                activeMole.Image = bombImage;
                activeMole.Tag = "bomb";
            }
            else
            {
                activeMole.Image = moleImage;
                activeMole.Tag = "mole";
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // Chỉ nhận phím khi Panel Game đang hiện
            if (pnlGame.Visible == false) return;
            if (activeMole == null) return;

            if (e.KeyCode == activeKey)
            {
                if (activeMole.Tag.ToString() == "bomb")
                {
                    boomSound.Play();
                    // 1. Trừ điểm / Mạng (Code cũ)
                    score = Math.Max(0, score - 10);
                    combo = 0;
                    lblScore.Text = "Điểm: " + score;
                    lblCombo.Text = "BÙM!";

                    if (isSurvivalMode)
                    {
                        lives--;
                        lblLives.Text = "Mạng: " + lives;
                        if (lives <= 0) { GameOver(); return; }
                    }


                    activeMole.Image = Properties.Resources.explosion;


                    System.Windows.Forms.Timer boomTimer = new System.Windows.Forms.Timer();
                    boomTimer.Interval = 150;
                    boomTimer.Tag = activeMole;
                    boomTimer.Tick += (s, args) =>
                    {
                        boomTimer.Stop();
                        boomTimer.Dispose();
                        PictureBox p = (PictureBox)boomTimer.Tag;
                        // Kiểm tra p còn đó không rồi mới đổi lại hình cái lỗ
                        if (p != null)
                        {
                            p.Image = holeImage;
                            p.Tag = "hole";
                        }
                    };
                    boomTimer.Start();

                    // 4. CUỐI CÙNG MỚI RESET (để activeMole về null)
                    ResetActiveMole();
                }
                else
                {
                    hitSound.Play();

                    score++;
                    combo++;
                    lblScore.Text = "Điểm: " + score;
                    lblCombo.Text = "Combo: " + combo + "x";
                    // độ khó
                    if (combo % 5 == 0)
                    {
                        if (gameTimer.Interval > 500) gameTimer.Interval -= 20;
                        else gameTimer.Interval -= 10;
                    }

                    // Hit Effect
                    activeMole.Image = hitImage;
                    System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();
                    ; t.Interval = 100; t.Tag = activeMole;
                    t.Tick += (s, args) =>
                    {
                        t.Stop(); t.Dispose();
                        PictureBox p = (PictureBox)t.Tag;
                        if (p != null) { p.Image = holeImage; p.Tag = "hole"; }
                    };
                    t.Start();

                    ResetActiveMole();
                }
            }
            else
            {
                combo = 0;
                lblCombo.Text = "Combo: 0x";
            }

            // 2. TÍNH TOÁN VỊ TRÍ (Lúc này màn hình đang đóng băng, tính cực nhanh)
            Form1_Resize(this, EventArgs.Empty);

            // 3. RA LỆNH: VẼ LẠI MỘT LẦN DUY NHẤT!
            this.ResumeLayout();

            // Start Timer sau cùng
            this.Focus();
            if (!isSurvivalMode) countdownTimer.Start();
            gameTimer.Start();
        }

        private void ResetActiveMole()
        {
            activeMole = null; // Ko set về hole ngay để hiện effect hit
            activeKey = Keys.None;
            gameTimer.Stop();
            gameTimer.Start();
        }

        private void countdownTimer_Tick1(object sender, EventArgs e)
        {
            if (!isSurvivalMode)
            {
                timeLeft--;
                lblTime.Text = "Time: " + timeLeft;
                if (timeLeft <= 0) GameOver();
            }
        }

        private void GameOver()
        {
            gameTimer.Stop();
            countdownTimer.Stop();

            // Xóa chuột còn sót
            if (activeMole != null) { activeMole.Image = holeImage; activeMole = null; }

            string msg = isSurvivalMode ? "Hết mạng rồi!" : "Hết giờ!";
            MessageBox.Show(msg + "\nĐiểm tổng kết: " + score, "GAME OVER");

            // QUAY VỀ MENU
            ShowMenu();
        }
        private void Form1_Resize(object sender, EventArgs e)
        {
            if (pnlModeSelect.Visible)
            {
                pnlModeSelect.Left = (this.ClientSize.Width - pnlModeSelect.Width) / 2;
                pnlModeSelect.Top = (this.ClientSize.Height - pnlModeSelect.Height) / 2;
            }
            if (pnlGame.Visible)
            {

                pnlGame.Padding = new Padding(0);


                if (tlpGameGrid != null)
                {
                    // Tính toán lềm
                    int topMargin = (int)(this.ClientSize.Height * 0.40); // Cách bên trên 40% (cho hàng rào)
                    int sideMargin = (int)(this.ClientSize.Width * 0.15); // Cách 2 bên 15% (cho thoáng)

                    // Đặt vị trí và kích thước thủ công
                    tlpGameGrid.Left = sideMargin;
                    tlpGameGrid.Top = topMargin;
                    tlpGameGrid.Width = this.ClientSize.Width - (sideMargin * 2);
                    tlpGameGrid.Height = this.ClientSize.Height - topMargin - 20;

                    // Đảm bảo nó nằm đè lên cỏ (nếu cần)
                    tlpGameGrid.BringToFront();
                }
            }
        }

        private void pnlGame_Paint(object sender, PaintEventArgs e)
        {

        }
        bool isLoadingToGame = false;
        private void btnConfirmStart_Click(object sender, EventArgs e)
        {
            // Ẩn bảng chọn đi
            pnlModeSelect.Visible = false;

            // BẬT MÀN HÌNH LOADING LÊN
            pnlLoading.Visible = true;
            pnlLoading.BringToFront();
            loadingValue = 0; // Reset thanh loading
            isLoadingToGame = true; // Đánh dấu là đang load vào game
            loadingTimer.Start();


            StartGame();
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            backgroundMusic.close(); 
            gameTimer.Stop();
            countdownTimer.Stop();
            Application.Exit();
        }

        private void loadingTimer_Tick(object sender, EventArgs e)
        {
           
            loadingValue += 5;

            // --- ĐÃ XÓA ĐOẠN CẬP NHẬT PROGRESS BAR Ở ĐÂY ---

            // Khi chạy đủ 100% (tức là đủ thời gian chờ)
            if (loadingValue >= 100)
            {
                loadingTimer.Stop();
                pnlLoading.Visible = false; // Tắt màn hình chờ

                // Kiểm tra xem là đang vào Game hay vào Menu
                if (isLoadingToGame)
                {
                    StartGame();
                    isLoadingToGame = false;
                }
                else
                {
                    ShowMenu();
                }
            }
        }
    }
}