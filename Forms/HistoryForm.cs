using TamagotchiApp.Models;

namespace TamagotchiApp.Forms
{
    public partial class HistoryForm : Form
    {
        private readonly PetManager _petManager;

        public HistoryForm(PetManager petManager)
        {
            InitializeComponent();
            _petManager = petManager;
        }

        private void HistoryForm_Load(object? sender, EventArgs e)
        {
            LoadData(_petManager.GetAllLog());
        }

        private void LoadData(List<ActivityEntry> list)
        {
            dgvHistory.Rows.Clear();
            dgvHistory.Columns.Clear();
            dgvHistory.Columns.Add("Id", "ID");
            dgvHistory.Columns.Add("Time", "Время");
            dgvHistory.Columns.Add("Type", "Тип");
            dgvHistory.Columns.Add("Description", "Описание");
            dgvHistory.Columns.Add("Process", "Процесс");

            dgvHistory.Columns["Id"]!.Width = 40;
            dgvHistory.Columns["Time"]!.Width = 80;
            dgvHistory.Columns["Type"]!.Width = 80;

            foreach (var entry in list)
            {
                int row = dgvHistory.Rows.Add(
                    entry.Id,
                    entry.Time.ToString("HH:mm:ss"),
                    entry.GetTypeText(),
                    entry.Description,
                    entry.ProcessName);

                dgvHistory.Rows[row].DefaultCellStyle.ForeColor = entry.Type switch
                {
                    ActivityType.GameDetected => Color.FromArgb(231, 76, 60),
                    ActivityType.EducationDetected => Color.FromArgb(39, 174, 96),
                    ActivityType.PetFed => Color.FromArgb(52, 152, 219),
                    ActivityType.PetHealed => Color.FromArgb(52, 152, 219),
                    _ => Color.FromArgb(44, 62, 80)
                };
            }

            lblCount.Text = $"Всего записей: {list.Count}";
        }

        private void btnFilter_Click(object? sender, EventArgs e)
        {
            var filtered = _petManager.GetLogByDateRange(dtpFrom.Value, dtpTo.Value);
            LoadData(filtered);
        }

        private void btnShowAll_Click(object? sender, EventArgs e)
        {
            LoadData(_petManager.GetAllLog());
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}
