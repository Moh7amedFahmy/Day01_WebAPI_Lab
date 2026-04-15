using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class testController : ControllerBase
    {
        [HttpGet]
        //api/test
        public string getstring()
        {
            return "welcome to API";
        }

        [HttpGet("{id?}")]
        //[Route("{id}")]
        //api/test/id
        public string getbyid(int? id)
        {
            return "hi" + id.ToString();
        }
    }
}
