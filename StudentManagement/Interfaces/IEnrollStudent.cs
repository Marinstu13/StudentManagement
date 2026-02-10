using StudentManagement.Models.Responses;

namespace StudentManagement.BL.Interfaces
{
    public interface IEnrollStudent
    {
        EnrollmentResult Enroll(Guid studentId, Guid teacherId);
    }
}