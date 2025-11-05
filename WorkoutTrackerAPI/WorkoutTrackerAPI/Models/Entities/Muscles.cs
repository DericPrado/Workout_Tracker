namespace WorkoutTrackerAPI.Models.Entities
{
    public class Muscles
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Score { get; set; }
    }
}
