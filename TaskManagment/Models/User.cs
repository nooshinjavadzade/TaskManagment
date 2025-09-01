using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TaskManagment.Models
{
    public class User
    {
        [BsonId]
        public int Id { get; set; }
        public string Name { get; set; }
        public int? Age { get; set; }
        public ICollection<Taskk>? Tasks { get; set; }
    }
}
