using StudentManagement.BL.Interfaces;
using StudentManagement.DL.Interfaces;
using StudentManagement.Models.Responses;

namespace StudentManagement.BL.Services
{
    public class EnrollmentService : IEnrollStudent
    {
        private readonly IStudentCrudService _studentCrudService;
        private readonly ITeacherRepository _teacherRepository;

        public EnrollmentService(IStudentCrudService studentCrudService, ITeacherRepository teacherRepository)
        {
            _studentCrudService = studentCrudService;
            _teacherRepository = teacherRepository;
        }

        public EnrollmentResult Enroll(Guid studentId, Guid teacherId)
        {
            var student = _studentCrudService.GetById(studentId);

            var teacher = _teacherRepository.GetById(teacherId);

            if (student == null || teacher == null)
            {
                throw new ArgumentException($"Student with ID {studentId} not found.");
            }

            var semesterFee = 1000 - student.GPA * 10; // Logic to determine fee goes here

            return new EnrollmentResult
            {
                SemesterFee = semesterFee,
                Student = student,
                Teacher = teacher
            };
        }
    }
}