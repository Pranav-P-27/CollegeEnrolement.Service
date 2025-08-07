namespace CollegeEnrolement.Service.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public DepartmentDetail DepartmentDetail { get; set; }
        public ICollection<Student> Students { get; set; }
    }
}
