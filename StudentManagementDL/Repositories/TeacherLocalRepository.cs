using StudentManagement.DL.Interfaces;
using StudentManagement.Models.StaticDataBase;
using StudentManagement.Models.Dto;

namespace StudentManagement.DL.Repositories
{
    public class TeacherLocalRepository : ITeacherRepository
    {
        public void AddTeacher(Teacher teacher)
        {
            StaticDb.Teachers.Add(teacher);
        }

        public void DeleteTeacher(Guid id)
        {
            StaticDb.Teachers.RemoveAll(t => t.Id == id);
        }

        public List<Teacher> GetAllTeachers()
        {
            return StaticDb.Teachers;
        }

        public Teacher? GetById(Guid id)
        {
            return StaticDb.Teachers
                .FirstOrDefault(t => t.Id == id);
        }
    }
}