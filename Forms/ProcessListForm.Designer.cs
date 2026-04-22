namespace TamagotchiApp.Forms
{
    partial class ProcessListForm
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
            this.dgvProcesses = new DataGridView();
            this.lblStats = new Label();
            this.btnRefresh = new Button();
            this.btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProcesses)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            this.lblTitle.Location = new Point(0, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(680, 30);
            this.lblTitle.Text = "Запущенные процессы";
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // dgvProcesses
            this.dgvProcesses.AllowUserToAddRows = false;
            this.dgvProcesses.AllowUserToDeleteRows = false;
            this.dgvProcesses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProcesses.BackgroundColor = Color.White;
            this.dgvProcesses.BorderStyle = BorderStyle.None;
            this.dgvProcesses.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvProcesses.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(155, 89, 182);
            this.dgvProcesses.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvProcesses.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.dgvProcesses.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(155, 89, 182);
            this.dgvProcesses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvProcesses.ColumnHeadersHeight = 32;
            this.dgvProcesses.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            this.dgvProcesses.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 210, 240);
            this.dgvProcesses.DefaultCellStyle.SelectionForeColor = Color.Black;
            this.dgvProcesses.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 240, 255);
            this.dgvProcesses.EnableHeadersVisualStyles = false;
            this.dgvProcesses.GridColor = Color.FromArgb(220, 220, 230);
            this.dgvProcesses.Location = new Point(15, 48);
            this.dgvProcesses.MultiSelect = false;
            this.dgvProcesses.Name = "dgvProcesses";
            this.dgvProcesses.ReadOnly = true;
            this.dgvProcesses.RowHeadersVisible = false;
            this.dgvProcesses.RowTemplate.Height = 26;
            this.dgvProcesses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvProcesses.Size = new Size(650, 330);

            // lblStats
            this.lblStats.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblStats.ForeColor = Color.FromArgb(44, 62, 80);
            this.lblStats.Location = new Point(15, 390);
            this.lblStats.Name = "lblStats";
            this.lblStats.Size = new Size(400, 25);
            this.lblStats.Text = "";

            // btnRefresh
            this.btnRefresh.BackColor = Color.FromArgb(155, 89, 182);
            this.btnRefresh.FlatStyle = FlatStyle.Flat;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnRefresh.ForeColor = Color.White;
            this.btnRefresh.Location = new Point(430, 385);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new Size(110, 35);
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Cursor = Cursors.Hand;
            this.btnRefresh.Click += new EventHandler(this.btnRefresh_Click);

            // btnBack
            this.btnBack.BackColor = Color.FromArgb(149, 165, 166);
            this.btnBack.FlatStyle = FlatStyle.Flat;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnBack.ForeColor = Color.White;
            this.btnBack.Location = new Point(555, 385);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new Size(110, 35);
            this.btnBack.Text = "Назад";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Cursor = Cursors.Hand;
            this.btnBack.Click += new EventHandler(this.btnBack_Click);

            // ProcessListForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(245, 240, 250);
            this.ClientSize = new Size(680, 435);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.dgvProcesses);
            this.Controls.Add(this.lblStats);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnBack);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ProcessListForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Мониторинг процессов";
            this.Load += new EventHandler(this.ProcessListForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProcesses)).EndInit();
            this.ResumeLayout(false);
        }

        private Label lblTitle;
        private DataGridView dgvProcesses;
        private Label lblStats;
        private Button btnRefresh;
        private Button btnBack;
    }
}
