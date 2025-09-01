using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using TaskManagment.Data;
using TaskManagment.Models;

namespace TaskManagment.Repositories
{
    public class UserRepositoryQuery : IUserRepositoryQuery
    {
        private readonly QueryDbContext _dbContext;

        public UserRepositoryQuery(QueryDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<User>> GetAll() => await _dbContext.Users.Find(_ => true).ToListAsync();
        public async Task<bool> Exist(int id) => await _dbContext.Users.Find(u => u.Id == id).AnyAsync();
        public async Task<User?> GetById(int id) => await _dbContext.Users.Find(u => u.Id == id).FirstOrDefaultAsync();

    }
}
