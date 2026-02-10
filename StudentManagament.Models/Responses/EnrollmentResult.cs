using StudentManagement.Models.Dto;

namespace StudentManagement.Models.Responses
{
    public class EnrollmentResult
    {
        public Student Student { get; set; }

        public Teacher Teacher { get; set; }

        public decimal Price { get; set; }
    }
}