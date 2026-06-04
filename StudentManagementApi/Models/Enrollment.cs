namespace StudentManagementApi.Models
{
    public class Enrollment
    {
        public int Id { get; set; }
        public string ? CourseName { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public int StudentId { get; set; } //this is foreign key
        public Student ? Student { get; set; } // this is the navigation property
    }
}
