using WorkoutTrackerAPI.Models.Entities;
using WorkoutTrackerAPI.Models.Repositories;

namespace WorkoutTrackerAPI.Services
{
    public class ExerciseServices : IExerciseServices
    {
        private readonly IExerciseRepository _repository;

        public ExerciseServices(IExerciseRepository repository)
        {
            _repository = repository;
        }


        public Task<bool> Add(Exercise exercise)
        {
            throw new NotImplementedException();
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
