using API.Data;
using API.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]  //localhost:5001:/api/members
    [ApiController]
    public class MembersController(AppDbContext context) : ControllerBase  // we inject AppDbContext object --dependency injection
    {
        [HttpGet]  //an endpoint decorated this way which is an http request
        public ActionResult<IReadOnlyList<AppUser>> GetMembers()
        {
            var members = context.Users.ToList();
            return members;
        }

        [HttpGet("{id}")]   //localhost:5001:/api/members/bob-id
        public ActionResult<AppUser> GetMember(string id)
        {
            var member = context.Users.Find(id);

            if (member == null) return NotFound();
            else return member;
        }
    }
}
