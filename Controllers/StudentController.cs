using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementApi.Migrations;
using StudentManagementApi.Models;
using Student = StudentManagementApi.Models.Student;

namespace StudentManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Route("GetAll")]
        public async Task< ActionResult<IEnumerable<Student>>> GetAll()
        { 
           return await  _context.Students.ToListAsync();
        }
        [Authorize]
        [HttpPost]
        [Route("")]
        public ActionResult<Student> Add(Student student)
        {
             _context.Students.Add(student);
            _context.SaveChanges();
            return Ok(student);  
        }
        [Authorize]
        [HttpDelete]
        [Route("")]
        public ActionResult<Student> Delete(int id) 
        {
            var student = _context.Students.Find(id);
            _context.Students.Remove(student);
            _context.SaveChanges();
            return Ok(student);
        }

     


    }
}
