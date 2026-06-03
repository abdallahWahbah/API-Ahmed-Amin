using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation
{
    [ApiController]
    [Route("api/[controller]")]
    public class BuggyController : ControllerBase
    {
        [HttpGet("notfound")] // Get: api/Buggy/notfound
        public IActionResult GetNotFoundRequest()
        {
            return NotFound(); // 404
        }

        [HttpGet("servererror")] // Get: api/Buggy/servererror
        public IActionResult GetServerErrorRequest()
        {
            throw new Exception();
        }

        [HttpGet("badrequest")] // Get: api/Buggy/badrequest
        public IActionResult GetBadRequest()
        {
            return BadRequest(); // 400
        }

        [HttpGet("badrequest/{id}/{age}")] // Get: api/Buggy/badrequest/56
        public IActionResult GetBadRequest(int id, int age) // validation error >> api/Buggy/badrequest/ahmed
        {
            return BadRequest(); // 400
        }

        [HttpGet("unauthorized")] // Get: api/Buggy/unauthorized
        public IActionResult GetUnauthorizedRequest()
        {
            return Unauthorized(); // 401
        }
    }
}
