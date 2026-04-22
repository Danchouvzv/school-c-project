using System.Drawing.Drawing2D;
using TamagotchiApp.Models;

namespace TamagotchiApp.Forms
{
    public partial class MainForm : Form
    {
        private readonly PetManager _petManager;
        private readonly ProcessMonitor _processMonitor;
        private readonly HashSet<string> _knownGames = new(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> _knownEdu = new(StringComparer.OrdinalIgnoreCase);

        public MainForm(string petName)
        {
            InitializeComponent();
            _petManager = new PetManager(petName);
            _processMonitor = new ProcessMonitor();
            UpdateUI();
            timerMonitor.Start();
        }

        private void UpdateUI()
        {
            lblPetName.Text = _petManager.Pet.Name;

            progressHealth.Value = Math.Clamp(_petManager.Pet.Health, 0, 100);
            progressHappiness.Value = Math.Clamp(_petManager.Pet.Happiness, 0, 100);

            lblHealth.Text = $"Здоровье: {_petManager.Pet.Health}%";
            lblHappiness.Text = $"Настроение: {_petManager.Pet.Happiness}%";

            lblStatus.Text = _petManager.Pet.GetStatusText();
            lblStatus.ForeColor = _petManager.Pet.Status switch
            {
                PetStatus.Happy => Color.FromArgb(46, 204, 113),
                PetStatus.Normal => Color.FromArgb(241, 196, 15),
                PetStatus.Sick => Color.FromArgb(230, 126, 34),
                PetStatus.Critical => Color.FromArgb(231, 76, 60),
                _ => Color.Black
            };

            picPet.Invalidate();
        }

        private void timerMonitor_Tick(object? sender, EventArgs e)
        {
            var games = _processMonitor.DetectGames();
            var edu = _processMonitor.DetectEducation();

            foreach (var game in games)
            {
                if (_knownGames.Add(game))
                {
                    _petManager.OnGameDetected(game);
                    lblLastActivity.Text = $"Обнаружена игра: {game}!";
                    lblLastActivity.ForeColor = Color.FromArgb(231, 76, 60);
                }
            }
            if (games.Count > 0)
                _petManager.OnGameRunning();

            foreach (var app in edu)
            {
                if (_knownEdu.Add(app))
                {
                    _petManager.OnEducationDetected(app);
                    lblLastActivity.Text = $"Учебное приложение: {app}";
                    lblLastActivity.ForeColor = Color.FromArgb(46, 204, 113);
                }
            }
            if (edu.Count > 0)
                _petManager.OnEducationRunning();

            _knownGames.IntersectWith(games);
            _knownEdu.IntersectWith(edu);

            UpdateUI();
        }

        private void picPet_Paint(object? sender, PaintEventArgs e)
        {
            DrawPet(e.Graphics, picPet.ClientRectangle, _petManager.Pet);
        }

        private void DrawPet(Graphics g, Rectangle bounds, Pet pet)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int size = Math.Min(bounds.Width, bounds.Height) - 30;
            int cx = bounds.Width / 2;
            int cy = bounds.Height / 2;
            int r = size / 2;

            Color bodyColor = pet.Status switch
            {
                PetStatus.Happy => Color.FromArgb(46, 204, 113),
                PetStatus.Normal => Color.FromArgb(241, 196, 15),
                PetStatus.Sick => Color.FromArgb(230, 126, 34),
                PetStatus.Critical => Color.FromArgb(231, 76, 60),
                _ => Color.Gray
            };

            using var bodyBrush = new SolidBrush(bodyColor);
            g.FillEllipse(bodyBrush, cx - r, cy - r, size, size);

            using var outlinePen = new Pen(Color.FromArgb(44, 62, 80), 3);
            g.DrawEllipse(outlinePen, cx - r, cy - r, size, size);

            int eyeSize = size / 7;
            int eyeY = cy - r / 4;

            if (pet.Status == PetStatus.Critical)
            {
                using var xPen = new Pen(Color.FromArgb(44, 62, 80), 3);
                int xl = cx - r / 3; int xr = cx + r / 3;
                g.DrawLine(xPen, xl - eyeSize / 2, eyeY - eyeSize / 2, xl + eyeSize / 2, eyeY + eyeSize / 2);
                g.DrawLine(xPen, xl + eyeSize / 2, eyeY - eyeSize / 2, xl - eyeSize / 2, eyeY + eyeSize / 2);
                g.DrawLine(xPen, xr - eyeSize / 2, eyeY - eyeSize / 2, xr + eyeSize / 2, eyeY + eyeSize / 2);
                g.DrawLine(xPen, xr + eyeSize / 2, eyeY - eyeSize / 2, xr - eyeSize / 2, eyeY + eyeSize / 2);
            }
            else
            {
                using var eyeBrush = new SolidBrush(Color.FromArgb(44, 62, 80));
                g.FillEllipse(eyeBrush, cx - r / 3 - eyeSize / 2, eyeY - eyeSize / 2, eyeSize, eyeSize);
                g.FillEllipse(eyeBrush, cx + r / 3 - eyeSize / 2, eyeY - eyeSize / 2, eyeSize, eyeSize);

                using var hlBrush = new SolidBrush(Color.White);
                int hl = eyeSize / 3;
                g.FillEllipse(hlBrush, cx - r / 3 - hl, eyeY - hl, hl, hl);
                g.FillEllipse(hlBrush, cx + r / 3 - hl, eyeY - hl, hl, hl);
            }

            int mouthY = cy + r / 3;
            int mw = r / 2;
            using var mouthPen = new Pen(Color.FromArgb(44, 62, 80), 3);

            if (pet.Status == PetStatus.Happy)
                g.DrawArc(mouthPen, cx - mw, mouthY - mw / 2, mw * 2, mw, 0, 180);
            else if (pet.Status == PetStatus.Normal)
                g.DrawLine(mouthPen, cx - mw / 2, mouthY, cx + mw / 2, mouthY);
            else
                g.DrawArc(mouthPen, cx - mw, mouthY, mw * 2, mw, 180, 180);

            if (pet.Status == PetStatus.Sick || pet.Status == PetStatus.Critical)
            {
                using var tearBrush = new SolidBrush(Color.FromArgb(160, 52, 152, 219));
                g.FillEllipse(tearBrush, cx + r - 12, cy - r / 2, 10, 14);
            }
        }

        private void btnFeed_Click(object? sender, EventArgs e)
        {
            _petManager.Feed();
            lblLastActivity.Text = "Питомец покормлен!";
            lblLastActivity.ForeColor = Color.FromArgb(46, 204, 113);
            UpdateUI();
        }

        private void btnHeal_Click(object? sender, EventArgs e)
        {
            _petManager.Heal();
            lblLastActivity.Text = "Питомец вылечен!";
            lblLastActivity.ForeColor = Color.FromArgb(52, 152, 219);
            UpdateUI();
        }

        private void btnProcesses_Click(object? sender, EventArgs e)
        {
            using var form = new ProcessListForm(_processMonitor);
            form.ShowDialog();
        }

        private void btnHistory_Click(object? sender, EventArgs e)
        {
            using var form = new HistoryForm(_petManager);
            form.ShowDialog();
        }

        private void btnSettings_Click(object? sender, EventArgs e)
        {
            using var form = new SettingsForm(_processMonitor);
            form.ShowDialog();
        }

        private void exitMenuItem_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
