namespace TamagotchiApp.Models
{
    public class Pet
    {
        public string Name { get; set; } = "";
        public int Health { get; set; } = 100;
        public int Happiness { get; set; } = 100;
        public PetStatus Status { get; private set; } = PetStatus.Happy;

        public void UpdateStatus()
        {
            if (Health >= 75)
                Status = PetStatus.Happy;
            else if (Health >= 50)
                Status = PetStatus.Normal;
            else if (Health >= 25)
                Status = PetStatus.Sick;
            else
                Status = PetStatus.Critical;
        }

        public void DecreaseHealth(int amount)
        {
            Health = Math.Max(0, Health - amount);
            Happiness = Math.Max(0, Happiness - amount / 2);
            UpdateStatus();
        }

        public void IncreaseHealth(int amount)
        {
            Health = Math.Min(100, Health + amount);
            Happiness = Math.Min(100, Happiness + amount / 2);
            UpdateStatus();
        }

        public string GetStatusText()
        {
            return Status switch
            {
                PetStatus.Happy => "Счастлив!",
                PetStatus.Normal => "Нормально",
                PetStatus.Sick => "Болеет...",
                PetStatus.Critical => "КРИТИЧЕСКОЕ СОСТОЯНИЕ!",
                _ => "Неизвестно"
            };
        }

        public override string ToString()
        {
            return $"{Name} — Здоровье: {Health}%, Статус: {GetStatusText()}";
        }
    }
}
