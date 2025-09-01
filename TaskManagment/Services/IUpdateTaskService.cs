using CSharpFunctionalExtensions;
using TaskManagment.DTO;

namespace TaskManagment.Services
{
    public interface IUpdateTaskService
    {
        Task<Result> UpdateStatuse(int TaskId, bool IsCompleted);
        Task<Result> GiveTaskToUser(int TaskId, int UserId);
    }
}
