namespace TaskManagment.Repositories
{
    public interface IReadRepository<T>
    {
        Task<IEnumerable<T>> GetAll();
        Task<T?> GetById(int id);
        Task<bool> Exist(int id);
    }
}
