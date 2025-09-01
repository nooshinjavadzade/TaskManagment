using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using TaskManagment.Data;
using TaskManagment.Models;

namespace TaskManagment.Repositories
{
    public class TaskRepositoryQuery : ITaskRepositoryQuery
    {
        private readonly QueryDbContext _dbContext;

        public TaskRepositoryQuery(QueryDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Taskk>> GetAll() => await _dbContext.Tasks.Find(_ => true).ToListAsync();
        public async Task<bool> Exist(int id) => await _dbContext.Tasks.Find(t => t.Id == id).AnyAsync();
        public async Task<Taskk?> GetById(int id) => await _dbContext.Tasks.Find(t => t.Id == id).FirstOrDefaultAsync();
    }
}
