namespace CollegeEnrolement.Service.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public int DepartmentId { get; set; }
        public Department Department { get; set; }
        public StudentDetail StudentDetail { get; set; }
    }
}
