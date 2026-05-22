using MongoDB.Driver;
using StudentAPI.Models;

namespace StudentAPI.Services
{
    public class StudentService
    {
        private readonly IMongoCollection<Student> _students;

        public StudentService(IConfiguration config)
        {
            var client = new MongoClient(
                config["MongoDbSettings:ConnectionString"]);

            var database = client.GetDatabase(
                config["MongoDbSettings:DatabaseName"]);

            _students = database.GetCollection<Student>(
                config["MongoDbSettings:CollectionName"]);
        }

        public async Task<List<Student>> GetAsync() =>
            await _students.Find(_ => true).ToListAsync();

        public async Task CreateAsync(Student student) =>
            await _students.InsertOneAsync(student);

        public async Task UpdateAsync(string id, Student student) =>
            await _students.ReplaceOneAsync(x => x.Id == id, student);

        public async Task DeleteAsync(string id) =>
            await _students.DeleteOneAsync(x => x.Id == id);
    }
}