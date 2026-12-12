using Microsoft.AspNetCore.Mvc;
using StudentApp.Models;
using System.Linq;

namespace StudentAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private static List<Student> students = new()
        {
            new Student
            {
                Id = 1,
                Name = "Yuvraj",
                Marks = 85
            },
            new Student
            {
                Id = 2,
                Name = "Rahul",
                Marks = 75
            }
        };

        // READ ALL
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(students);
        }

        // READ BY ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var student = students
                .FirstOrDefault(s => s.Id == id);

            if (student == null)
                return NotFound();

            return Ok(student);
        }

        // CREATE
        [HttpPost]
        public IActionResult Create(Student student)
        {
            student.Id = students.Count == 0
                ? 1
                : students.Max(s => s.Id) + 1;

            students.Add(student);

            return CreatedAtAction(
                nameof(GetById),
                new { id = student.Id },
                student
            );
        }

        // UPDATE
        [HttpPut("{id}")]
        public IActionResult Update(int id, Student student)
        {
            var existing = students
                .FirstOrDefault(s => s.Id == id);

            if (existing == null)
                return NotFound();

            existing.Name = student.Name;
            existing.Marks = student.Marks;

            return NoContent();
        }

        // DELETE
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var student = students
                .FirstOrDefault(s => s.Id == id);

            if (student == null)
                return NotFound();

            students.Remove(student);

            return NoContent();
        }
    }
}