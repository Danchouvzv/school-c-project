namespace TamagotchiApp.Models
{
    public class ActivityEntry
    {
        public int Id { get; set; }
        public DateTime Time { get; set; }
        public ActivityType Type { get; set; }
        public string Description { get; set; } = "";
        public string ProcessName { get; set; } = "";

        public string GetTypeText()
        {
            return Type switch
            {
                ActivityType.GameDetected => "Игра",
                ActivityType.EducationDetected => "Учёба",
                ActivityType.PetFed => "Кормление",
                ActivityType.PetHealed => "Лечение",
                ActivityType.StatusChanged => "Статус",
                _ => "Другое"
            };
        }

        public override string ToString()
        {
            return $"[{Time:HH:mm:ss}] {Description}";
        }
    }
}
