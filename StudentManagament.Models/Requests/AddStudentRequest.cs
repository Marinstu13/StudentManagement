namespace StudentManagement.Models.Requests
{
    public class AddStudentRequest
    {
        public string Name { get; set; } = string.Empty;

        public int Age { get; set; }
    }
}