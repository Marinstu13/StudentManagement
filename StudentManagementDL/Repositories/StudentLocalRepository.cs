using StudentManagement.DL.Interfaces;
using StudentManagement.DL.LocalDb;
using StudentManagement.Models.Dto;

namespace StudentManagement.DL.Repositories
{
    public class StudentLocalRepository : IStudentRepository
    {
        public void AddStudent(Student student)
        {
            StaticDb.Students.Add(student);
        }

        public void DeleteStudent(Guid? id)
        {
            StaticDb.Students.RemoveAll(s => s.Id == id);
        }

        public List<Student> GetAllStudents()
        {
            return StaticDb.Students;
        }

        public Student? GetById(Guid? id)
        {
            return StaticDb.Students
                .FirstOrDefault(s => s.Id == id);
        }
    }
}