namespace StudentManagement.Models
{
    public class Student
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = "";

        public string LastName { get; set; } = "";

        public string Specialty { get; set; } = "";

        public string? ProfileImagePath { get; set; }
    }
}