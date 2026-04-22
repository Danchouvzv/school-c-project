namespace TamagotchiApp.Forms
{
    public partial class WelcomeForm : Form
    {
        public WelcomeForm()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object? sender, EventArgs e)
        {
            string name = txtPetName.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите имя питомца!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPetName.Focus();
                return;
            }

            var mainForm = new MainForm(name);
            mainForm.FormClosed += (s, args) => this.Close();
            mainForm.Show();
            this.Hide();
        }
    }
}
