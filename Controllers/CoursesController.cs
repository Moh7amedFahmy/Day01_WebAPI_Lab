using APID1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models;

namespace APID1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        public ITIContext Db { get; }

        public CoursesController(ITIContext db)
        {
            Db = db;
        }

        // 1- get()
        // api/courses
        [HttpGet]
        public ActionResult get()
        {
            List<Course> courses = Db.Courses.ToList();

            if (courses == null || courses.Count == 0)
                return NotFound();

            return Ok(courses);
        }

        //2- getById(id)
        // api/courses/5
        [HttpGet("{id:int}")]
        public ActionResult getById(int id)
        {
            Course c = Db.Courses.Find(id);

            if (c == null)
                return NotFound();

            return Ok(c);
        }

        // 3- couseByName(name)
        // api/courses/name/sql
        [HttpGet("name/{name}")]
        public ActionResult couseByName(string name)
        {
            Course c = Db.Courses.FirstOrDefault(n => n.Crs_name == name);

            if (c == null)
                return NotFound();

            return Ok(c);
        }

        // 4- post(course)
        // api/courses
        [HttpPost]
        public ActionResult post(Course course)
        {
            if (course == null)
                return BadRequest();

            if (ModelState.IsValid)
            {
                Db.Courses.Add(course);
                Db.SaveChanges();

                return CreatedAtAction("getById", new { id = course.ID }, course);
            }

            return BadRequest(ModelState);
        }

        //5- put(id, course)
        // api/courses/5
        [HttpPut("{id}")]
        public ActionResult put(int id, Course course)
        {
            if (course == null)
                return BadRequest();

            if (id != course.ID)
                return BadRequest();

            Course oldCourse = Db.Courses.AsNoTracking().FirstOrDefault(c => c.ID == id);

            if (oldCourse == null)
                return NotFound();

            if (ModelState.IsValid)
            {
                Db.Entry(course).State = EntityState.Modified;
                Db.SaveChanges();
                return NoContent();
            }

            return BadRequest(ModelState);
        }

        // 6-deleteCourse(id)
        // api/courses/5
        [HttpDelete("{id}")]
        public ActionResult deleteCourse(int id)
        {
            Course c = Db.Courses.FirstOrDefault(x => x.ID == id);

            if (c == null)
                return NotFound();

            Db.Courses.Remove(c);
            Db.SaveChanges();

            List<Course> courses = Db.Courses.ToList();
            return Ok(courses);
        }
    }
}