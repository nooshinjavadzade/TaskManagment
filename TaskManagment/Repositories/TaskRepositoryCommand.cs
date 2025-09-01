using TaskManagment.Data;
using TaskManagment.Models;

namespace TaskManagment.Repositories
{
    public class TaskRepositoryCommand : ITaskRepositoryCommand
    {
        private readonly CommandDbContext _context;

        public TaskRepositoryCommand(CommandDbContext context)
        {
            _context = context;
        }
        public async Task Add(Taskk task)
        {
            await _context.Tasks.AddAsync(task);
        }
        public async Task Remove(Taskk Task)
        {
            _context.Tasks.Remove(Task);
        }
        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }
    }
}
