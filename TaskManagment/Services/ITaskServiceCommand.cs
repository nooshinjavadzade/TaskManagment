using CSharpFunctionalExtensions;
using TaskManagment.DTO;

namespace TaskManagment.Services
{
    public interface ITaskServiceCommand : IUpdateTaskService , IWriteService
    {
        Task<Result> Add(string Title, bool IsCompleted, string Description);
    }
}
