using CSharpFunctionalExtensions;

namespace TaskManagment.Services
{
    public interface IReadService<T>
    {
        Task<Result<IEnumerable<T>>> GetAll();
    }
}
