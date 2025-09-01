using TaskManagment.Data;
using TaskManagment.Models;

namespace TaskManagment.Repositories
{
    public class UserRepositoryCommand : IUserRepositoryCommand
    {
        private readonly CommandDbContext _context;

        public UserRepositoryCommand(CommandDbContext context)
        {
            _context = context;
        }
        public async Task Add(User user)
        {
            await _context.Users.AddAsync(user);
        }
        public async Task Remove(User user)
        {
            _context.Users.Remove(user);
        }
        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }
    }
}
