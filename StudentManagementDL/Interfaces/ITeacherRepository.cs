using StudentManagement.Models.Dto;

namespace StudentManagement.DL.Interfaces
{
    public interface ITeacherRepository
    {
        void AddTeacher(Teacher teacher);

        void DeleteTeacher(Guid id);

        List<Teacher> GetAllTeachers();

        Teacher? GetById(Guid id);
    }
}