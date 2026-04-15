using APID1.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        public ITIContext Db { get; }

        public StudentsController(ITIContext db)
        {
            Db = db;
        }

        //getall
        [HttpGet]//api/students
        public List<student> getall()
        {
            return Db.students.ToList();
        }


        //getbyid
        [HttpGet("{id:int}")]//api/students/2
     public ActionResult getbyid(int id)
        {
            student s = Db.students.Find(id);
            if (s == null) return NotFound();
            else return Ok(s);
        }

        //getbyname
       // [HttpGet("searchbyname/{name}")]//api/students/searchbyname/ali
        [HttpGet("{name:alpha}")]//api/students/ali
        public ActionResult getbyname(string name)
        {
            student s = Db.students.FirstOrDefault(n=>n.name == name);
            if (s == null) return NotFound();
            else return Ok(s);
        }

        //add
        [HttpPost]
        public ActionResult add(student s)
        {
            if (s == null) return BadRequest();
            if (ModelState.IsValid)
            {
                Db.students.Add(s);
                Db.SaveChanges();
                // return Created($"http://localhost:5022/api/students/{s.Id}", s);
                return CreatedAtAction("getbyid", new { id = s.Id }, s);
            }
            else
                return BadRequest(ModelState);

        }



        //edit
        [HttpPut("{id}")]
      // public ActionResult edit([FromBody]string s ,[FromQuery]int id)
      public ActionResult edit(student s , int id)
        {
            if(s==null ) return BadRequest();
            if(s.Id!=id) return BadRequest();
            if (ModelState.IsValid)
            {
                Db.Entry(s).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                Db.SaveChanges();
                return NoContent();
            }
            else return BadRequest(ModelState);
        }


        //delete
        [HttpDelete("{id}")]
        public ActionResult delete(int id)
        {
            student s = Db.students.Where(n => n.Id == id).FirstOrDefault();
            if(s== null ) return NotFound();
            else
            {
                Db.students.Remove(s);
                Db.SaveChanges();
                return Ok(s);
            }
        }

    }
}
