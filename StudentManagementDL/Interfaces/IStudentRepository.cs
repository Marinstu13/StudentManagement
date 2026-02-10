using StudentManagement.Models.Dto;

namespace StudentManagement.DL.Interfaces
{
    public interface IStudentRepository
    {
        void AddStudent(Student student);

        void DeleteStudent(Guid? id);

        List<Student> GetAllStudents();

        Student? GetById(Guid? id);
    }
}