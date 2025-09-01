using CSharpFunctionalExtensions;
using Mapster;
using MapsterMapper;
using TaskManagment.Models;
using TaskManagment.Repositories;

namespace TaskManagment.Services
{
    public class TaskServiceCommand : ITaskServiceCommand
    {
        private readonly ITaskRepositoryCommand _taskRepositoryCommand;
        private readonly ITaskRepositoryQuery _taskRepositoryQuery;
        private readonly IUserRepositoryQuery _userRepositoryQuery;
        
        public TaskServiceCommand(ITaskRepositoryCommand taskRepositoryCommand, ITaskRepositoryQuery taskRepositoryQuery, IUserRepositoryQuery userRepositoryQuery)
        {
            _taskRepositoryCommand = taskRepositoryCommand;
            _taskRepositoryQuery = taskRepositoryQuery;
            _userRepositoryQuery = userRepositoryQuery;
        }

        public async Task<Result> Add(string Title, bool IsCompleted, string Description)
        {
            var task = (Title, Description, IsCompleted).Adapt<Taskk>();
            await _taskRepositoryCommand.Add(task);
            await _taskRepositoryCommand.Save();
            return Result.Success();

        }

        public async Task<Result> Remove(int id)
        {
            var task = await _taskRepositoryQuery.GetById(id);
            await _taskRepositoryCommand.Remove(task);
            await _taskRepositoryCommand.Save();
            return Result.Success();
        }

        public async Task<Result> UpdateStatuse(int TaskId, bool IsCompleted)
        {
            var task = await _taskRepositoryQuery.GetById(TaskId);
            task.IsCompleted = IsCompleted;
            await _taskRepositoryCommand.Save();
            return Result.Success();
        }

        public async Task<Result> GiveTaskToUser(int TaskId, int UserId)
        {
            var task = await _taskRepositoryQuery.GetById(TaskId);

            if (task.UserId != null)
                return Result.Failure("This task is already assigned");
            var user = await _userRepositoryQuery.GetById(UserId);
            task.UserId = UserId;
            await _taskRepositoryCommand.Save();
            return Result.Success();
        }
    }
}
