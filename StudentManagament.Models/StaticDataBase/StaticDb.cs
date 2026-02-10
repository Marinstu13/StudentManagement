using StudentManagement.Models.Dto;

namespace StudentManagement.Models.StaticDataBase
{
    public static class StaticDb
    {
        public static List<Student> Students { get; set; } = new List<Student>()
        {
            new Student() { Id=Guid.NewGuid(), Name="Ivan", Age=20, BasePrice=1000 },
            new Student() { Id=Guid.NewGuid(), Name="Maria", Age=22, BasePrice=1200 },
            new Student() { Id=Guid.NewGuid(), Name="Georgi", Age=21, BasePrice=1100 },
        };

        public static List<Teacher> Teachers { get; set; } = new List<Teacher>()
        {
            new Teacher() { Id=Guid.NewGuid(), Name="Prof. Simeonov", Email="s@uni.bg", Discount=10 },
            new Teacher() { Id=Guid.NewGuid(), Name="Dr. Petrova", Email="p@uni.bg", Discount=5 },
        };
    }
}