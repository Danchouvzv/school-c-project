namespace TamagotchiApp.Forms
{
    partial class HistoryForm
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
            this.dgvHistory = new DataGridView();
            this.lblFrom = new Label();
            this.dtpFrom = new DateTimePicker();
            this.lblTo = new Label();
            this.dtpTo = new DateTimePicker();
            this.btnFilter = new Button();
            this.btnShowAll = new Button();
            this.lblCount = new Label();
            this.btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).BeginInit();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            this.lblTitle.Location = new Point(0, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(700, 30);
            this.lblTitle.Text = "История активности питомца";
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // lblFrom
            this.lblFrom.Font = new Font("Segoe UI", 9F);
            this.lblFrom.Location = new Point(15, 48);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new Size(28, 22);
            this.lblFrom.Text = "От:";

            // dtpFrom
            this.dtpFrom.Font = new Font("Segoe UI", 9F);
            this.dtpFrom.Format = DateTimePickerFormat.Short;
            this.dtpFrom.Location = new Point(45, 46);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new Size(120, 23);
            this.dtpFrom.Value = DateTime.Today;

            // lblTo
            this.lblTo.Font = new Font("Segoe UI", 9F);
            this.lblTo.Location = new Point(178, 48);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new Size(28, 22);
            this.lblTo.Text = "До:";

            // dtpTo
            this.dtpTo.Font = new Font("Segoe UI", 9F);
            this.dtpTo.Format = DateTimePickerFormat.Short;
            this.dtpTo.Location = new Point(208, 46);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new Size(120, 23);

            // btnFilter
            this.btnFilter.BackColor = Color.FromArgb(155, 89, 182);
            this.btnFilter.FlatStyle = FlatStyle.Flat;
            this.btnFilter.FlatAppearance.BorderSize = 0;
            this.btnFilter.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnFilter.ForeColor = Color.White;
            this.btnFilter.Location = new Point(345, 43);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new Size(110, 30);
            this.btnFilter.Text = "Фильтровать";
            this.btnFilter.UseVisualStyleBackColor = false;
            this.btnFilter.Cursor = Cursors.Hand;
            this.btnFilter.Click += new EventHandler(this.btnFilter_Click);

            // btnShowAll
            this.btnShowAll.BackColor = Color.FromArgb(52, 152, 219);
            this.btnShowAll.FlatStyle = FlatStyle.Flat;
            this.btnShowAll.FlatAppearance.BorderSize = 0;
            this.btnShowAll.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnShowAll.ForeColor = Color.White;
            this.btnShowAll.Location = new Point(465, 43);
            this.btnShowAll.Name = "btnShowAll";
            this.btnShowAll.Size = new Size(110, 30);
            this.btnShowAll.Text = "Показать всё";
            this.btnShowAll.UseVisualStyleBackColor = false;
            this.btnShowAll.Cursor = Cursors.Hand;
            this.btnShowAll.Click += new EventHandler(this.btnShowAll_Click);

            // btnBack
            this.btnBack.BackColor = Color.FromArgb(149, 165, 166);
            this.btnBack.FlatStyle = FlatStyle.Flat;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnBack.ForeColor = Color.White;
            this.btnBack.Location = new Point(585, 43);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new Size(95, 30);
            this.btnBack.Text = "Назад";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Cursor = Cursors.Hand;
            this.btnBack.Click += new EventHandler(this.btnBack_Click);

            // dgvHistory
            this.dgvHistory.AllowUserToAddRows = false;
            this.dgvHistory.AllowUserToDeleteRows = false;
            this.dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHistory.BackgroundColor = Color.White;
            this.dgvHistory.BorderStyle = BorderStyle.None;
            this.dgvHistory.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvHistory.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(155, 89, 182);
            this.dgvHistory.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvHistory.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.dgvHistory.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(155, 89, 182);
            this.dgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvHistory.ColumnHeadersHeight = 30;
            this.dgvHistory.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            this.dgvHistory.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 210, 240);
            this.dgvHistory.DefaultCellStyle.SelectionForeColor = Color.Black;
            this.dgvHistory.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 240, 255);
            this.dgvHistory.EnableHeadersVisualStyles = false;
            this.dgvHistory.GridColor = Color.FromArgb(220, 220, 230);
            this.dgvHistory.Location = new Point(15, 82);
            this.dgvHistory.MultiSelect = false;
            this.dgvHistory.Name = "dgvHistory";
            this.dgvHistory.ReadOnly = true;
            this.dgvHistory.RowHeadersVisible = false;
            this.dgvHistory.RowTemplate.Height = 26;
            this.dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvHistory.Size = new Size(665, 330);

            // lblCount
            this.lblCount.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblCount.ForeColor = Color.FromArgb(44, 62, 80);
            this.lblCount.Location = new Point(15, 420);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new Size(300, 25);
            this.lblCount.Text = "";

            // HistoryForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(245, 240, 250);
            this.ClientSize = new Size(700, 460);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblFrom);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.btnFilter);
            this.Controls.Add(this.btnShowAll);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.dgvHistory);
            this.Controls.Add(this.lblCount);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "HistoryForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "История активности";
            this.Load += new EventHandler(this.HistoryForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).EndInit();
            this.ResumeLayout(false);
        }

        private Label lblTitle;
        private DataGridView dgvHistory;
        private Label lblFrom;
        private DateTimePicker dtpFrom;
        private Label lblTo;
        private DateTimePicker dtpTo;
        private Button btnFilter;
        private Button btnShowAll;
        private Label lblCount;
        private Button btnBack;
    }
}
