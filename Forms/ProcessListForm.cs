using TamagotchiApp.Models;

namespace TamagotchiApp.Forms
{
    public partial class ProcessListForm : Form
    {
        private readonly ProcessMonitor _monitor;

        public ProcessListForm(ProcessMonitor monitor)
        {
            InitializeComponent();
            _monitor = monitor;
        }

        private void ProcessListForm_Load(object? sender, EventArgs e)
        {
            LoadProcesses();
        }

        private void LoadProcesses()
        {
            dgvProcesses.Rows.Clear();
            dgvProcesses.Columns.Clear();
            dgvProcesses.Columns.Add("Name", "Процесс");
            dgvProcesses.Columns.Add("Title", "Окно");
            dgvProcesses.Columns.Add("Category", "Категория");

            var processes = _monitor.GetRunningProcesses();
            int gameCount = 0, eduCount = 0;

            foreach (var (name, title, category) in processes)
            {
                int row = dgvProcesses.Rows.Add(name, title, category);

                if (category == "Игра")
                {
                    dgvProcesses.Rows[row].DefaultCellStyle.ForeColor = Color.FromArgb(231, 76, 60);
                    dgvProcesses.Rows[row].DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                    gameCount++;
                }
                else if (category == "Учёба")
                {
                    dgvProcesses.Rows[row].DefaultCellStyle.ForeColor = Color.FromArgb(39, 174, 96);
                    eduCount++;
                }
            }

            lblStats.Text = $"Всего: {processes.Count}  |  Игры: {gameCount}  |  Учёба: {eduCount}";
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            LoadProcesses();
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}
