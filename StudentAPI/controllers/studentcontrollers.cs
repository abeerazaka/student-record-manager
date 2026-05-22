using Microsoft.AspNetCore.Mvc;
using StudentAPI.Models;
using StudentAPI.Services;

namespace StudentAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly StudentService _studentService;

        public StudentsController(StudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public async Task<List<Student>> Get() =>
            await _studentService.GetAsync();

        [HttpPost]
        public async Task<IActionResult> Post(Student student)
        {
            await _studentService.CreateAsync(student);

            return Ok(student);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(string id, Student student)
        {
            await _studentService.UpdateAsync(id, student);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _studentService.DeleteAsync(id);

            return NoContent();
        }
    }
}