namespace TamagotchiApp.Forms
{
    partial class SettingsForm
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
            this.grpGames = new GroupBox();
            this.lstGames = new ListBox();
            this.txtGame = new TextBox();
            this.btnAddGame = new Button();
            this.btnRemoveGame = new Button();
            this.grpEducation = new GroupBox();
            this.lstEducation = new ListBox();
            this.txtEdu = new TextBox();
            this.btnAddEdu = new Button();
            this.btnRemoveEdu = new Button();
            this.btnBack = new Button();
            this.grpGames.SuspendLayout();
            this.grpEducation.SuspendLayout();
            this.SuspendLayout();

            // grpGames
            this.grpGames.Controls.Add(this.lstGames);
            this.grpGames.Controls.Add(this.txtGame);
            this.grpGames.Controls.Add(this.btnAddGame);
            this.grpGames.Controls.Add(this.btnRemoveGame);
            this.grpGames.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.grpGames.ForeColor = Color.FromArgb(231, 76, 60);
            this.grpGames.Location = new Point(15, 15);
            this.grpGames.Name = "grpGames";
            this.grpGames.Size = new Size(310, 340);
            this.grpGames.TabStop = false;
            this.grpGames.Text = "Чёрный список (игры)";

            // lstGames
            this.lstGames.Font = new Font("Segoe UI", 9F);
            this.lstGames.ForeColor = Color.FromArgb(44, 62, 80);
            this.lstGames.Location = new Point(12, 28);
            this.lstGames.Name = "lstGames";
            this.lstGames.Size = new Size(285, 220);

            // txtGame
            this.txtGame.Font = new Font("Segoe UI", 9F);
            this.txtGame.Location = new Point(12, 260);
            this.txtGame.Name = "txtGame";
            this.txtGame.Size = new Size(285, 23);
            this.txtGame.PlaceholderText = "Имя процесса (например: roblox)";

            // btnAddGame
            this.btnAddGame.BackColor = Color.FromArgb(231, 76, 60);
            this.btnAddGame.FlatStyle = FlatStyle.Flat;
            this.btnAddGame.FlatAppearance.BorderSize = 0;
            this.btnAddGame.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnAddGame.ForeColor = Color.White;
            this.btnAddGame.Location = new Point(12, 295);
            this.btnAddGame.Name = "btnAddGame";
            this.btnAddGame.Size = new Size(135, 32);
            this.btnAddGame.Text = "Добавить";
            this.btnAddGame.UseVisualStyleBackColor = false;
            this.btnAddGame.Cursor = Cursors.Hand;
            this.btnAddGame.Click += new EventHandler(this.btnAddGame_Click);

            // btnRemoveGame
            this.btnRemoveGame.BackColor = Color.FromArgb(149, 165, 166);
            this.btnRemoveGame.FlatStyle = FlatStyle.Flat;
            this.btnRemoveGame.FlatAppearance.BorderSize = 0;
            this.btnRemoveGame.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnRemoveGame.ForeColor = Color.White;
            this.btnRemoveGame.Location = new Point(162, 295);
            this.btnRemoveGame.Name = "btnRemoveGame";
            this.btnRemoveGame.Size = new Size(135, 32);
            this.btnRemoveGame.Text = "Удалить";
            this.btnRemoveGame.UseVisualStyleBackColor = false;
            this.btnRemoveGame.Cursor = Cursors.Hand;
            this.btnRemoveGame.Click += new EventHandler(this.btnRemoveGame_Click);

            // grpEducation
            this.grpEducation.Controls.Add(this.lstEducation);
            this.grpEducation.Controls.Add(this.txtEdu);
            this.grpEducation.Controls.Add(this.btnAddEdu);
            this.grpEducation.Controls.Add(this.btnRemoveEdu);
            this.grpEducation.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.grpEducation.ForeColor = Color.FromArgb(39, 174, 96);
            this.grpEducation.Location = new Point(340, 15);
            this.grpEducation.Name = "grpEducation";
            this.grpEducation.Size = new Size(310, 340);
            this.grpEducation.TabStop = false;
            this.grpEducation.Text = "Белый список (учёба)";

            // lstEducation
            this.lstEducation.Font = new Font("Segoe UI", 9F);
            this.lstEducation.ForeColor = Color.FromArgb(44, 62, 80);
            this.lstEducation.Location = new Point(12, 28);
            this.lstEducation.Name = "lstEducation";
            this.lstEducation.Size = new Size(285, 220);

            // txtEdu
            this.txtEdu.Font = new Font("Segoe UI", 9F);
            this.txtEdu.Location = new Point(12, 260);
            this.txtEdu.Name = "txtEdu";
            this.txtEdu.Size = new Size(285, 23);
            this.txtEdu.PlaceholderText = "Имя процесса (например: code)";

            // btnAddEdu
            this.btnAddEdu.BackColor = Color.FromArgb(39, 174, 96);
            this.btnAddEdu.FlatStyle = FlatStyle.Flat;
            this.btnAddEdu.FlatAppearance.BorderSize = 0;
            this.btnAddEdu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnAddEdu.ForeColor = Color.White;
            this.btnAddEdu.Location = new Point(12, 295);
            this.btnAddEdu.Name = "btnAddEdu";
            this.btnAddEdu.Size = new Size(135, 32);
            this.btnAddEdu.Text = "Добавить";
            this.btnAddEdu.UseVisualStyleBackColor = false;
            this.btnAddEdu.Cursor = Cursors.Hand;
            this.btnAddEdu.Click += new EventHandler(this.btnAddEdu_Click);

            // btnRemoveEdu
            this.btnRemoveEdu.BackColor = Color.FromArgb(149, 165, 166);
            this.btnRemoveEdu.FlatStyle = FlatStyle.Flat;
            this.btnRemoveEdu.FlatAppearance.BorderSize = 0;
            this.btnRemoveEdu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnRemoveEdu.ForeColor = Color.White;
            this.btnRemoveEdu.Location = new Point(162, 295);
            this.btnRemoveEdu.Name = "btnRemoveEdu";
            this.btnRemoveEdu.Size = new Size(135, 32);
            this.btnRemoveEdu.Text = "Удалить";
            this.btnRemoveEdu.UseVisualStyleBackColor = false;
            this.btnRemoveEdu.Cursor = Cursors.Hand;
            this.btnRemoveEdu.Click += new EventHandler(this.btnRemoveEdu_Click);

            // btnBack
            this.btnBack.BackColor = Color.FromArgb(149, 165, 166);
            this.btnBack.FlatStyle = FlatStyle.Flat;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnBack.ForeColor = Color.White;
            this.btnBack.Location = new Point(270, 370);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new Size(130, 38);
            this.btnBack.Text = "Назад";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Cursor = Cursors.Hand;
            this.btnBack.Click += new EventHandler(this.btnBack_Click);

            // SettingsForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(245, 240, 250);
            this.ClientSize = new Size(665, 420);
            this.Controls.Add(this.grpGames);
            this.Controls.Add(this.grpEducation);
            this.Controls.Add(this.btnBack);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "SettingsForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Настройки";
            this.Load += new EventHandler(this.SettingsForm_Load);
            this.grpGames.ResumeLayout(false);
            this.grpGames.PerformLayout();
            this.grpEducation.ResumeLayout(false);
            this.grpEducation.PerformLayout();
            this.ResumeLayout(false);
        }

        private GroupBox grpGames;
        private ListBox lstGames;
        private TextBox txtGame;
        private Button btnAddGame;
        private Button btnRemoveGame;
        private GroupBox grpEducation;
        private ListBox lstEducation;
        private TextBox txtEdu;
        private Button btnAddEdu;
        private Button btnRemoveEdu;
        private Button btnBack;
    }
}
