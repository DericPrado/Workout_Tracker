using WorkoutTrackerAPI.Models.Entities;
using WorkoutTrackerAPI.Models.Repositories;

namespace WorkoutTrackerAPI.Infra.Repositories
{
    public class ExerciseRepository : IExerciseRepository
    {
        private TempDb _tempDb;

        public Task<bool> Add(Exercise exercise)
        {
            try
            {
                _tempDb.Exercises.Add(exercise);
                return true;
            }
            catch (Exception ex) 
            {
                return false;
            }

        }

        public Task<bool> Delete(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<Exercise>> GetAll()
        {
            throw new NotImplementedException();
        }

        public Task<Exercise> GetExerciseById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Update(Exercise exercise)
        {
            throw new NotImplementedException();
        }
    }
}
