using WorkoutTrackerAPI.Models;

namespace WorkoutTrackerAPI.Infra
{
    public class TempDb
    {
        public List<Exercise> Exercises { get; set; } = new List<Exercise>();
    }
}
