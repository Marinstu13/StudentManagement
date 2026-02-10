namespace StudentManagement.Models.Dto
{
    public class Student
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int Age { get; set; } 

        public decimal BasePrice { get; set; } // Tuition fee
    }
}