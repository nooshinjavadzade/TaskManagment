using MongoDB.Driver;
using TaskManagment.Models;

namespace TaskManagment.Data
{
    public class QueryDbContext
    {
        private readonly IMongoDatabase _database;

        public QueryDbContext(string connectionString, string databaseName)
        {
            var client = new MongoClient(connectionString);
            _database = client.GetDatabase(databaseName);
        }

        public IMongoCollection<User> Users => _database.GetCollection<User>("Users");
        public IMongoCollection<Taskk> Tasks => _database.GetCollection<Taskk>("Tasks");
    }
}
