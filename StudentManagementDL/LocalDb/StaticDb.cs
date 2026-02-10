using StudentManagement.Models.Dto;

namespace StudentManagement.DL.LocalDb
{
    public static class StaticDb
    {
        public static List<Student> Students = new List<Student>
        {
            new Student { Id = Guid.NewGuid(), Name = "Ivan Petrov", Age = 20 },
            new Student { Id = Guid.NewGuid(), Name = "Maria Georgieva", Age = 22 },
            new Student { Id = Guid.NewGuid(), Name = "Georgi Todorov", Age = 21 }
        };

        public static List<Teacher> Teachers = new List<Teacher>
        {
            new Teacher
            {
                Id = Guid.NewGuid(),
                Name = "Prof. Simeonov",
                Email = "simeonov@uni.bg",
                Subject = "Mathematics"
            },
            new Teacher
            {
                Id = Guid.NewGuid(),
                Name = "Assoc. Prof. Petrova",
                Email = "petrova@uni.bg",
                Subject = "Programming"
            }
        };
    }
}