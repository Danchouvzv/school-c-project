namespace TamagotchiApp.Models
{
    public class PetManager
    {
        private readonly List<ActivityEntry> _log = new();
        private int _nextId = 1;

        public Pet Pet { get; }
        public IReadOnlyList<ActivityEntry> Log => _log.AsReadOnly();

        public PetManager(string petName)
        {
            Pet = new Pet { Name = petName };
            AddLog(ActivityType.StatusChanged, "Питомец создан!", "");
        }

        public void OnGameDetected(string processName)
        {
            Pet.DecreaseHealth(5);
            AddLog(ActivityType.GameDetected,
                $"Игра \"{processName}\" — здоровье -{5}%", processName);
        }

        public void OnGameRunning()
        {
            Pet.DecreaseHealth(2);
        }

        public void OnEducationDetected(string processName)
        {
            Pet.IncreaseHealth(3);
            AddLog(ActivityType.EducationDetected,
                $"Учёба \"{processName}\" — здоровье +{3}%", processName);
        }

        public void OnEducationRunning()
        {
            Pet.IncreaseHealth(1);
        }

        public void Feed()
        {
            Pet.IncreaseHealth(10);
            AddLog(ActivityType.PetFed, "Питомец покормлен! Здоровье +10%", "");
        }

        public void Heal()
        {
            Pet.IncreaseHealth(20);
            AddLog(ActivityType.PetHealed, "Питомец вылечен! Здоровье +20%", "");
        }

        public void AddLog(ActivityType type, string description, string processName)
        {
            _log.Add(new ActivityEntry
            {
                Id = _nextId++,
                Time = DateTime.Now,
                Type = type,
                Description = description,
                ProcessName = processName
            });
        }

        public List<ActivityEntry> GetAllLog()
        {
            return _log.OrderByDescending(e => e.Time).ToList();
        }

        public List<ActivityEntry> GetLogByDateRange(DateTime from, DateTime to)
        {
            return _log
                .Where(e => e.Time >= from && e.Time <= to)
                .OrderByDescending(e => e.Time)
                .ToList();
        }
    }
}
