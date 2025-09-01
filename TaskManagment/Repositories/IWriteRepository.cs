namespace TaskManagment.Repositories
{
    public interface IWriteRepository<T>
    {
        Task Add(T Task);
        Task Remove(T Task);
        Task Save();
    }
}
