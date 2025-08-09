using CollegeEnrolement.Service.DbContexts;
using CollegeEnrolement.Service.SQLDataModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CollegeEnrolement.Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly PK_Learn_DBContext _context;

        public DepartmentsController(PK_Learn_DBContext pK_Learn_DBContext)
        {
            _context = pK_Learn_DBContext;
        }

        [HttpGet]
        [Route("GetDepartment")]
        public async Task<ActionResult<IEnumerable<Department>>> GetStudents()
        {
            List<Department> resultstud = [];
            try
            {
                resultstud = await _context.Departments.ToListAsync();
                //resultstud.ForEach(department =>
                //{
                //    department.Students = _context.Students.Where(s => s.DepartmentId == department.Id).ToList();
                //});
            }
            catch (Exception ex)
            {


            }
            return resultstud;
        }



    }
}
