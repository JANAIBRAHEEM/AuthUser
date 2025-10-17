using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AuthUser.Models;
using Microsoft.AspNetCore.Authorization;

namespace AuthUser.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class UserController : ControllerBase
    {
        private readonly AuthTestDbContext _context;

        public UserController(AuthTestDbContext context)
        {
            _context = context;
        }

        // GET: api/Users
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            return await _context.Users.ToListAsync();
        }

        // GET: api/Users/5
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUser(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            return user;
        }

        // PUT: api/Users/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUser(int id, User user)
        {
            if (id != user.UserId)
            {
                return BadRequest();
            }

            _context.Entry(user).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UserExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Users
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<User>> PostUser(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetUser", new { id = user.UserId }, user);
        }

        // DELETE: api/Users/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            try
            {
                _context.Users.Remove(user);
                
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex) { return new JsonResult(ex.Message); }
            

           
        }

        private bool UserExists(int id)
        {
            return _context.Users.Any(e => e.UserId == id);
        }



        // login function  in cookies authentication 
        //[HttpPost("UserLogIn")]
        //public async Task<IActionResult> LogIn(User userInfo)
        //{

        //    if (userInfo.Email == null || userInfo.Email == string.Empty)
        //    {
        //        return BadRequest("Enter your Email");
        //    }
        //    if (userInfo.Password == null || userInfo.Password == string.Empty)
        //    {
        //        return BadRequest("Enter your Password");
        //    }

        //    var user = await _context.Users.Where(u => u.Email == userInfo.Email && u.Password == userInfo.Password).FirstOrDefaultAsync();
        //    if (user == null)
        //    {
        //        return Ok("wrong User Name or password");
        //    }

        //    return Ok("Login successful");

        //}










    }
}

//// add a authentication 

//namespace AuthUser.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class UsersController : ControllerBase
//    {
//        private readonly AuthTestDbContext _context;

//        public UsersController(AuthTestDbContext context)
//        {
//            _context = context;
//        }

//        // GET: api/Users
//        [HttpGet]
//        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
//        {
//            return await _context.Users.ToListAsync();
//        }

//        // GET: api/Users/5
//        [HttpGet("{id}")]
//        public async Task<ActionResult<User>> GetUser(int id)
//        {
//            var user = await _context.Users.FindAsync(id);

//            if (user == null)
//            {
//                return NotFound();
//            }

//            return user;
//        }

//        // PUT: api/Users/5
//        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
//        [HttpPut("{id}")]
//        public async Task<IActionResult> PutUser(int id, User user)
//        {
//            if (id != user.UserId)
//            {
//                return BadRequest();
//            }

//            _context.Entry(user).State = EntityState.Modified;

//            try
//            {
//                await _context.SaveChangesAsync();
//            }
//            catch (DbUpdateConcurrencyException)
//            {
//                if (!UserExists(id))
//                {
//                    return NotFound();
//                }
//                else
//                {
//                    throw;
//                }
//            }

//            return NoContent();
//        }

//        // POST: api/Users
//        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
//        [HttpPost("CreatedUser")]
//        public async Task<ActionResult<User>> PostUser(User user)
//        {
//            _context.Users.Add(user);
//            await _context.SaveChangesAsync();

//            return CreatedAtAction("GetUser", new { id = user.UserId }, user);
//        }

//        // DELETE: api/Users/5
//        [HttpDelete("{id}")]
//        public async Task<IActionResult> DeleteUser(int id)
//        {
//            var user = await _context.Users.FindAsync(id);
//            if (user == null)
//            {
//                return NotFound();
//            }

//            _context.Users.Remove(user);
//            await _context.SaveChangesAsync();

//            return NoContent();
//        }

//        private bool UserExists(int id)
//        {
//            return _context.Users.Any(e => e.UserId == id);
//        }

//        // login function 
//        [HttpPost("UserLogIn")]
//        public async Task<IActionResult> LogIn(User userInfo)
//        {

//            if (userInfo.Email == null || userInfo.Email == string.Empty)
//            {
//                return BadRequest("Enter your Email");
//            }
//            if (userInfo.Password == null || userInfo.Password == string.Empty)
//            {
//                return BadRequest("Enter your Password");
//            }

//            var user = await _context.Users.Where(u => u.Email == userInfo.Email && u.Password == userInfo.Password).FirstOrDefaultAsync();
//            if (user == null)
//            {
//                return Ok("wrong User Name or password");
//            }

//            return Ok("Login successful");

//        }



//    }

//}