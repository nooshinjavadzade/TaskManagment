using CSharpFunctionalExtensions;
using Mapster;
using MapsterMapper;
using TaskManagment.Models;
using TaskManagment.Repositories;

namespace TaskManagment.Services
{
    public class UserServiceCommand : IUserServiceCommand
    {
        private readonly IUserRepositoryCommand _repositorycommand;
        private readonly IUserRepositoryQuery _repositoryquery;

        public UserServiceCommand(IUserRepositoryCommand userRepositoryCommand,IUserRepositoryQuery userRepositoryQuery, IMapper mapper)
        {
            _repositorycommand = userRepositoryCommand;
            _repositoryquery = userRepositoryQuery;
        }
        public async Task<Result> Add(string name, int age)
        {
            var user = (name, age).Adapt<User>();
            await _repositorycommand.Add(user);
            await _repositorycommand.Save();
            return Result.Success();
        }

        public async Task<Result> Remove(int id)
        {
            var user = await _repositoryquery.GetById(id);
            await _repositorycommand.Remove(user);
            await _repositorycommand.Save();
            return Result.Success();
        }

        public async Task<Result> UpdateName(int id, string name)
        {
            var user = await _repositoryquery.GetById(id);
            if (user.Name == name)
                return Result.Failure("The old name must not be the same as the new name.");
            user.Name = name;
            await _repositorycommand.Save();
            return Result.Success();
        }
    }
}
