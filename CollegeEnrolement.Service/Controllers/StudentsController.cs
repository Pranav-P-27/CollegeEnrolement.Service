using CollegeEnrolement.Service.DbContexts;
using CollegeEnrolement.Service.SQLDataModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CollegeEnrolement.Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly PK_Learn_DBContext _context;

        public StudentsController(PK_Learn_DBContext pK_Learn_DBContext)
        {
            _context = pK_Learn_DBContext;
        }


        [HttpGet]
        [Route("GetStudents")]
        public async Task<ActionResult<IEnumerable<Student>>> GetStudents()
        {
            List<Student> resultstud = [];
            try
            {
                resultstud = await _context.Students.ToListAsync();
            }
            catch (Exception ex)
            {

            }
            return resultstud;
        }

        [HttpGet]
        [Route("GetStudentByID")]
        public async Task<ActionResult<Student>> GetStudentByID(int id)
        {
            Student student = new();
            try
            {
                student = await _context.Students.FindAsync(id);

                if (student == null)
                {
                    return NotFound();
                }
            }
            catch (Exception ex) { }

            return student;
        }

       
    }
}
