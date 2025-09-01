using CSharpFunctionalExtensions;

namespace TaskManagment.Services
{
    public interface IWriteService
    {
        Task<Result> Remove(int id);
    }
}
