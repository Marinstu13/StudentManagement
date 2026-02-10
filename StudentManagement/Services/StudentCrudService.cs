using StudentManagement.BL.Interfaces;
using StudentManagement.DL.Interfaces;
using StudentManagement.Models.Dto;

namespace StudentManagement.BL.Services
{
    public class StudentCrudService : IStudentCrudService
    {
        private readonly IStudentRepository _studentRepository;

        public StudentCrudService(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public void AddStudent(Student student)
        {
            if (student == null) return;

            if (student?.Id == null || student.Id == Guid.Empty)
            {
                student!.Id = Guid.NewGuid();
            }

            _studentRepository.AddStudent(student);
        }

        public void DeleteStudent(Guid id)
        {
            _studentRepository.DeleteStudent(id);
        }

        public List<Student> GetAllStudents()
        {
            return _studentRepository.GetAllStudents();
        }

        public Student? GetById(Guid id)
        {
            return _studentRepository.GetById(id);
        }
    }
}