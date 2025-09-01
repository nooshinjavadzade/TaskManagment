using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace TaskManagment.Models
{
    public class Taskk
    {
        [BsonId]
        public int Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public bool IsCompleted { get; set; }
        public int? UserId { get; set; }
        [BsonIgnore]
        public User? User { get; set; }
    }
}
