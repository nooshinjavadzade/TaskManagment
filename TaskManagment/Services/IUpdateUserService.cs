using CSharpFunctionalExtensions;

namespace TaskManagment.Services
{
    public interface IUpdateUserService
    {
        Task<Result> UpdateName(int id, string newname);
    }
}
