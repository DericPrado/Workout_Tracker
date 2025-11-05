namespace WorkoutTrackerAPI.Models.Entities
{
    public class Exercise
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool Active { get; set; }
        public List<Muscles> WorkedMuscles { get; set; }  = new List<Muscles>();
    }
}
