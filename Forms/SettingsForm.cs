using TamagotchiApp.Models;

namespace TamagotchiApp.Forms
{
    public partial class SettingsForm : Form
    {
        private readonly ProcessMonitor _monitor;

        public SettingsForm(ProcessMonitor monitor)
        {
            InitializeComponent();
            _monitor = monitor;
        }

        private void SettingsForm_Load(object? sender, EventArgs e)
        {
            RefreshLists();
        }

        private void RefreshLists()
        {
            lstGames.Items.Clear();
            foreach (var game in _monitor.GameBlacklist)
                lstGames.Items.Add(game);

            lstEducation.Items.Clear();
            foreach (var edu in _monitor.EducationWhitelist)
                lstEducation.Items.Add(edu);
        }

        private void btnAddGame_Click(object? sender, EventArgs e)
        {
            string name = txtGame.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите название процесса!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _monitor.AddToBlacklist(name);
            txtGame.Text = "";
            RefreshLists();
        }

        private void btnRemoveGame_Click(object? sender, EventArgs e)
        {
            if (lstGames.SelectedItem == null)
            {
                MessageBox.Show("Выберите процесс для удаления!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _monitor.RemoveFromBlacklist(lstGames.SelectedItem.ToString()!);
            RefreshLists();
        }

        private void btnAddEdu_Click(object? sender, EventArgs e)
        {
            string name = txtEdu.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите название процесса!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _monitor.AddToWhitelist(name);
            txtEdu.Text = "";
            RefreshLists();
        }

        private void btnRemoveEdu_Click(object? sender, EventArgs e)
        {
            if (lstEducation.SelectedItem == null)
            {
                MessageBox.Show("Выберите процесс для удаления!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _monitor.RemoveFromWhitelist(lstEducation.SelectedItem.ToString()!);
            RefreshLists();
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}
