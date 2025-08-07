namespace CollegeEnrolement.Service.Models
{
    public class DepartmentDetail
    {
        public int Id { get; set; }
        public int DepartmentId { get; set; }
        public string Location { get; set; }
        public string ContactEmail { get; set; }
        public Department Department { get; set; }
    }
}
