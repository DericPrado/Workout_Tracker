using WorkoutTrackerAPI.Models.Entities;

namespace WorkoutTrackerAPI.Infra
{
    public class TempDb
    {
        public List<Exercise> Exercises { get; set; } = new List<Exercise>();

        public async Task<bool> AddExercise(Exercise exercise)
        {
            Exercises.Add(exercise);
            return true;
        }

        public async Task<Exercise> GetById(int id)
        {
            var exercise = new Exercise();
            exercise = (Exercise)Exercises.Select(e => e.Id == id);
            return exercise;
        }

        public async Task<List<Exercise>> GetAll()
        {
            var exercises = new List<Exercise>();
            exercises = (List<Exercise>)Exercises.Where(e => e.Active == true);
            return exercises;
        }

        public async Task<bool> Update(Exercise exerciseUpdated)
        {
            var exercise = new Exercise();
            exercise = (Exercise)Exercises.Select(e => e.Id == exerciseUpdated.Id);

            exercise.WorkedMuscles = exerciseUpdated.WorkedMuscles;
            exercise.Description = exerciseUpdated.Description;
            exercise.Name = exerciseUpdated.Name;

            return true;
        }

        public async Task<bool> Delete(int id)
        {
            var exercise = new Exercise();
            exercise = (Exercise)Exercises.Select(e => e.Id == id);
            exercise.Active = false;

            return true;
        }
    }
}
