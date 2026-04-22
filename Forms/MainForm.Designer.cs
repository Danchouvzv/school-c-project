namespace TamagotchiApp.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip = new MenuStrip();
            this.fileMenuItem = new ToolStripMenuItem();
            this.exitMenuItem = new ToolStripMenuItem();
            this.navMenuItem = new ToolStripMenuItem();
            this.processesMenuItem = new ToolStripMenuItem();
            this.historyMenuItem = new ToolStripMenuItem();
            this.settingsMenuItem = new ToolStripMenuItem();
            this.pnlHeader = new Panel();
            this.lblPetName = new Label();
            this.lblStatus = new Label();
            this.picPet = new PictureBox();
            this.lblHealth = new Label();
            this.progressHealth = new ProgressBar();
            this.lblHappiness = new Label();
            this.progressHappiness = new ProgressBar();
            this.btnFeed = new Button();
            this.btnHeal = new Button();
            this.btnProcesses = new Button();
            this.btnHistory = new Button();
            this.btnSettings = new Button();
            this.lblLastActivity = new Label();
            this.timerMonitor = new System.Windows.Forms.Timer(this.components);
            this.menuStrip.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPet)).BeginInit();
            this.SuspendLayout();

            // menuStrip
            this.menuStrip.Items.AddRange(new ToolStripItem[] { this.fileMenuItem, this.navMenuItem });
            this.menuStrip.Location = new Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new Size(530, 24);

            // fileMenuItem
            this.fileMenuItem.DropDownItems.Add(this.exitMenuItem);
            this.fileMenuItem.Name = "fileMenuItem";
            this.fileMenuItem.Text = "Файл";

            // exitMenuItem
            this.exitMenuItem.Name = "exitMenuItem";
            this.exitMenuItem.Text = "Выход";
            this.exitMenuItem.Click += new EventHandler(this.exitMenuItem_Click);

            // navMenuItem
            this.navMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
                this.processesMenuItem, this.historyMenuItem, this.settingsMenuItem
            });
            this.navMenuItem.Name = "navMenuItem";
            this.navMenuItem.Text = "Навигация";

            // processesMenuItem
            this.processesMenuItem.Name = "processesMenuItem";
            this.processesMenuItem.Text = "Процессы";
            this.processesMenuItem.Click += new EventHandler(this.btnProcesses_Click);

            // historyMenuItem
            this.historyMenuItem.Name = "historyMenuItem";
            this.historyMenuItem.Text = "История";
            this.historyMenuItem.Click += new EventHandler(this.btnHistory_Click);

            // settingsMenuItem
            this.settingsMenuItem.Name = "settingsMenuItem";
            this.settingsMenuItem.Text = "Настройки";
            this.settingsMenuItem.Click += new EventHandler(this.btnSettings_Click);

            // pnlHeader
            this.pnlHeader.BackColor = Color.FromArgb(44, 62, 80);
            this.pnlHeader.Controls.Add(this.lblPetName);
            this.pnlHeader.Controls.Add(this.lblStatus);
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Location = new Point(0, 24);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new Size(530, 65);

            // lblPetName
            this.lblPetName.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblPetName.ForeColor = Color.White;
            this.lblPetName.Location = new Point(15, 5);
            this.lblPetName.Name = "lblPetName";
            this.lblPetName.Size = new Size(500, 32);
            this.lblPetName.Text = "";

            // lblStatus
            this.lblStatus.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblStatus.ForeColor = Color.FromArgb(46, 204, 113);
            this.lblStatus.Location = new Point(15, 37);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new Size(500, 22);
            this.lblStatus.Text = "";

            // picPet
            this.picPet.BackColor = Color.FromArgb(235, 230, 245);
            this.picPet.Location = new Point(165, 98);
            this.picPet.Name = "picPet";
            this.picPet.Size = new Size(200, 200);
            this.picPet.Paint += new PaintEventHandler(this.picPet_Paint);

            // lblHealth
            this.lblHealth.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblHealth.ForeColor = Color.FromArgb(44, 62, 80);
            this.lblHealth.Location = new Point(80, 312);
            this.lblHealth.Name = "lblHealth";
            this.lblHealth.Size = new Size(110, 20);
            this.lblHealth.Text = "Здоровье: 100%";

            // progressHealth
            this.progressHealth.Location = new Point(195, 312);
            this.progressHealth.Name = "progressHealth";
            this.progressHealth.Size = new Size(260, 20);
            this.progressHealth.Style = ProgressBarStyle.Continuous;
            this.progressHealth.Value = 100;

            // lblHappiness
            this.lblHappiness.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblHappiness.ForeColor = Color.FromArgb(44, 62, 80);
            this.lblHappiness.Location = new Point(80, 340);
            this.lblHappiness.Name = "lblHappiness";
            this.lblHappiness.Size = new Size(110, 20);
            this.lblHappiness.Text = "Настроение: 100%";

            // progressHappiness
            this.progressHappiness.Location = new Point(195, 340);
            this.progressHappiness.Name = "progressHappiness";
            this.progressHappiness.Size = new Size(260, 20);
            this.progressHappiness.Style = ProgressBarStyle.Continuous;
            this.progressHappiness.Value = 100;

            // btnFeed
            this.btnFeed.BackColor = Color.FromArgb(46, 204, 113);
            this.btnFeed.FlatStyle = FlatStyle.Flat;
            this.btnFeed.FlatAppearance.BorderSize = 0;
            this.btnFeed.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnFeed.ForeColor = Color.White;
            this.btnFeed.Location = new Point(125, 380);
            this.btnFeed.Name = "btnFeed";
            this.btnFeed.Size = new Size(130, 40);
            this.btnFeed.Text = "Покормить";
            this.btnFeed.UseVisualStyleBackColor = false;
            this.btnFeed.Cursor = Cursors.Hand;
            this.btnFeed.Click += new EventHandler(this.btnFeed_Click);

            // btnHeal
            this.btnHeal.BackColor = Color.FromArgb(52, 152, 219);
            this.btnHeal.FlatStyle = FlatStyle.Flat;
            this.btnHeal.FlatAppearance.BorderSize = 0;
            this.btnHeal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnHeal.ForeColor = Color.White;
            this.btnHeal.Location = new Point(270, 380);
            this.btnHeal.Name = "btnHeal";
            this.btnHeal.Size = new Size(130, 40);
            this.btnHeal.Text = "Вылечить";
            this.btnHeal.UseVisualStyleBackColor = false;
            this.btnHeal.Cursor = Cursors.Hand;
            this.btnHeal.Click += new EventHandler(this.btnHeal_Click);

            // btnProcesses
            this.btnProcesses.BackColor = Color.FromArgb(155, 89, 182);
            this.btnProcesses.FlatStyle = FlatStyle.Flat;
            this.btnProcesses.FlatAppearance.BorderSize = 0;
            this.btnProcesses.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnProcesses.ForeColor = Color.White;
            this.btnProcesses.Location = new Point(30, 440);
            this.btnProcesses.Name = "btnProcesses";
            this.btnProcesses.Size = new Size(150, 40);
            this.btnProcesses.Text = "Процессы";
            this.btnProcesses.UseVisualStyleBackColor = false;
            this.btnProcesses.Cursor = Cursors.Hand;
            this.btnProcesses.Click += new EventHandler(this.btnProcesses_Click);

            // btnHistory
            this.btnHistory.BackColor = Color.FromArgb(230, 126, 34);
            this.btnHistory.FlatStyle = FlatStyle.Flat;
            this.btnHistory.FlatAppearance.BorderSize = 0;
            this.btnHistory.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnHistory.ForeColor = Color.White;
            this.btnHistory.Location = new Point(190, 440);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Size = new Size(150, 40);
            this.btnHistory.Text = "История";
            this.btnHistory.UseVisualStyleBackColor = false;
            this.btnHistory.Cursor = Cursors.Hand;
            this.btnHistory.Click += new EventHandler(this.btnHistory_Click);

            // btnSettings
            this.btnSettings.BackColor = Color.FromArgb(149, 165, 166);
            this.btnSettings.FlatStyle = FlatStyle.Flat;
            this.btnSettings.FlatAppearance.BorderSize = 0;
            this.btnSettings.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnSettings.ForeColor = Color.White;
            this.btnSettings.Location = new Point(350, 440);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new Size(150, 40);
            this.btnSettings.Text = "Настройки";
            this.btnSettings.UseVisualStyleBackColor = false;
            this.btnSettings.Cursor = Cursors.Hand;
            this.btnSettings.Click += new EventHandler(this.btnSettings_Click);

            // lblLastActivity
            this.lblLastActivity.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            this.lblLastActivity.ForeColor = Color.Gray;
            this.lblLastActivity.Location = new Point(15, 495);
            this.lblLastActivity.Name = "lblLastActivity";
            this.lblLastActivity.Size = new Size(500, 20);
            this.lblLastActivity.Text = "Мониторинг запущен...";
            this.lblLastActivity.TextAlign = ContentAlignment.MiddleCenter;

            // timerMonitor
            this.timerMonitor.Interval = 10000;
            this.timerMonitor.Tick += new EventHandler(this.timerMonitor_Tick);

            // MainForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(245, 240, 250);
            this.ClientSize = new Size(530, 525);
            this.Controls.Add(this.lblLastActivity);
            this.Controls.Add(this.btnProcesses);
            this.Controls.Add(this.btnHistory);
            this.Controls.Add(this.btnSettings);
            this.Controls.Add(this.btnFeed);
            this.Controls.Add(this.btnHeal);
            this.Controls.Add(this.lblHappiness);
            this.Controls.Add(this.progressHappiness);
            this.Controls.Add(this.lblHealth);
            this.Controls.Add(this.progressHealth);
            this.Controls.Add(this.picPet);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Тамагочи-антиигра";
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picPet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private MenuStrip menuStrip;
        private ToolStripMenuItem fileMenuItem;
        private ToolStripMenuItem exitMenuItem;
        private ToolStripMenuItem navMenuItem;
        private ToolStripMenuItem processesMenuItem;
        private ToolStripMenuItem historyMenuItem;
        private ToolStripMenuItem settingsMenuItem;
        private Panel pnlHeader;
        private Label lblPetName;
        private Label lblStatus;
        private PictureBox picPet;
        private Label lblHealth;
        private ProgressBar progressHealth;
        private Label lblHappiness;
        private ProgressBar progressHappiness;
        private Button btnFeed;
        private Button btnHeal;
        private Button btnProcesses;
        private Button btnHistory;
        private Button btnSettings;
        private Label lblLastActivity;
        private System.Windows.Forms.Timer timerMonitor;
    }
}
