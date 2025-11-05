using WorkoutTrackerAPI.Models.Entities;

namespace WorkoutTrackerAPI.Models.Repositories
{
    public interface IExerciseRepository
    {
        Task<bool> Add(Exercise exercise);
        Task<Exercise> GetExerciseById(int id);
        Task<List<Exercise>> GetAll();
        Task<bool> Update(Exercise exercise);
        Task<bool> Delete(int id);

    }
}
