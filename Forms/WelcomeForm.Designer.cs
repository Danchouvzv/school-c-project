namespace TamagotchiApp.Forms
{
    partial class WelcomeForm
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
            this.lblTitle = new Label();
            this.lblSubtitle = new Label();
            this.lblName = new Label();
            this.txtPetName = new TextBox();
            this.lblHint = new Label();
            this.btnStart = new Button();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(155, 89, 182);
            this.lblTitle.Location = new Point(0, 30);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(484, 45);
            this.lblTitle.Text = "Тамагочи-антиигра";
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // lblSubtitle
            this.lblSubtitle.Font = new Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = Color.FromArgb(120, 120, 140);
            this.lblSubtitle.Location = new Point(0, 78);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new Size(484, 40);
            this.lblSubtitle.Text = "Десктоп-питомец, который болеет\r\nпри открытии игр вместо учёбы";
            this.lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;

            // lblName
            this.lblName.Font = new Font("Segoe UI", 12F);
            this.lblName.ForeColor = Color.FromArgb(44, 62, 80);
            this.lblName.Location = new Point(90, 155);
            this.lblName.Name = "lblName";
            this.lblName.Size = new Size(140, 28);
            this.lblName.Text = "Имя питомца:";

            // txtPetName
            this.txtPetName.Font = new Font("Segoe UI", 12F);
            this.txtPetName.Location = new Point(240, 153);
            this.txtPetName.Name = "txtPetName";
            this.txtPetName.Size = new Size(170, 29);

            // lblHint
            this.lblHint.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
            this.lblHint.ForeColor = Color.Gray;
            this.lblHint.Location = new Point(240, 186);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new Size(170, 18);
            this.lblHint.Text = "например: Барсик, Пикачу";

            // btnStart
            this.btnStart.BackColor = Color.FromArgb(155, 89, 182);
            this.btnStart.FlatStyle = FlatStyle.Flat;
            this.btnStart.FlatAppearance.BorderSize = 0;
            this.btnStart.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.btnStart.ForeColor = Color.White;
            this.btnStart.Location = new Point(152, 240);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new Size(180, 52);
            this.btnStart.Text = "Начать!";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Cursor = Cursors.Hand;
            this.btnStart.Click += new EventHandler(this.btnStart_Click);

            // WelcomeForm
            this.AcceptButton = this.btnStart;
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(245, 240, 250);
            this.ClientSize = new Size(484, 340);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtPetName);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.btnStart);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "WelcomeForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Тамагочи — Добро пожаловать";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblName;
        private TextBox txtPetName;
        private Label lblHint;
        private Button btnStart;
    }
}
