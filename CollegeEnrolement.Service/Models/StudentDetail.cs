namespace CollegeEnrolement.Service.Models
{
    public class StudentDetail
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public Student Student { get; set; }
    }
}
