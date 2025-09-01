using CSharpFunctionalExtensions;
using TaskManagment.DTO;
using TaskManagment.Models;

namespace TaskManagment.Services
{
    public interface IUserServiceCommand : IUpdateUserService , IWriteService
    {
        Task<Result> Add(string name, int age);
    }
}
