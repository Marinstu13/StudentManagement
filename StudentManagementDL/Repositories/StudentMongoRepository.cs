using StudentManagement.DL.Interfaces;
using StudentManagement.Models.Configurations;
using StudentManagement.Models.Dto;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace StudentManagement.DL.Repositories
{
    public class StudentMongoRepository : IStudentRepository
    {
        private readonly IOptionsMonitor<MongoDbConfiguration> _mongoDbConfiguration;
        private readonly ILogger<StudentMongoRepository> _logger;
        private readonly IMongoCollection<Student> _studentsCollection;

        public StudentMongoRepository(
            IOptionsMonitor<MongoDbConfiguration> mongoDbConfiguration,
            ILogger<StudentMongoRepository> logger)
        {
            _mongoDbConfiguration = mongoDbConfiguration;
            _logger = logger;

            var client = new MongoClient(_mongoDbConfiguration.CurrentValue.ConnectionString);

            var database = client.GetDatabase(_mongoDbConfiguration.CurrentValue.DatabaseName);

            _studentsCollection = database.GetCollection<Student>($"{nameof(Student)}s");
        }

        public void AddStudent(Student student)
        {
            if (student == null) return;

            try
            {
                _studentsCollection.InsertOne(student);
            }
            catch (Exception e)
            {
                _logger.LogError("Error adding student to the DB:{0}-{1}", e.Message, e.StackTrace);
            }
        }

        public void DeleteStudent(Guid? id)
        {
            if (id == null || id == Guid.Empty) return;

            try
            {
                var result = _studentsCollection.DeleteOne(s => s.Id == id);

                if (result.DeletedCount == 0)
                {
                    _logger.LogWarning($"No student found with Id: {id} to delete.");
                }
            }
            catch (Exception e)
            {
                _logger.LogError($"Error in method {nameof(DeleteStudent)}:{e.Message}-{e.StackTrace}");
            }
        }

        public List<Student> GetAllStudents()
        {
            return _studentsCollection.Find(_ => true).ToList();
        }

        public Student? GetById(Guid? id)
        {
            if (id == null || id == Guid.Empty) return default;

            try
            {
                return _studentsCollection.Find(s => s.Id == id).FirstOrDefault();
            }
            catch (Exception e)
            {
                _logger.LogError($"Error in method {nameof(GetById)}:{e.Message}-{e.StackTrace}");
            }

            return default;
        }
    }
}