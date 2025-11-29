using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers
{
    
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private static List<User> users = new List<User>
        {
            new User { Id = 1, Name = "Alice Johnson", Email = "alice@techhive.com", Department = "HR" },
            new User { Id = 2, Name = "Bob Smith", Email = "bob@techhive.com", Department = "IT" },
            new User { Id = 3, Name = "Charlie Brown", Email = "charlie@techhive.com", Department = "Finance" },
            new User { Id = 4, Name = "Diana Miller", Email = "diana@techhive.com", Department = "Marketing" },
            new User { Id = 5, Name = "Ethan Davis", Email = "ethan@techhive.com", Department = "IT" },
            new User { Id = 6, Name = "Fiona Clark", Email = "fiona@techhive.com", Department = "Operations" },
            new User { Id = 7, Name = "George Wilson", Email = "george@techhive.com", Department = "R&D" },
            new User { Id = 8, Name = "Hannah Lee", Email = "hannah@techhive.com", Department = "Customer Support" },
            new User { Id = 9, Name = "Ivan Turner", Email = "ivan@techhive.com", Department = "Logistics" },
            new User { Id = 10, Name = "Julia Roberts", Email = "julia@techhive.com", Department = "HR" }
        };

    

        // GET: api/users?page=1&pageSize=10
        [HttpGet]
        public ActionResult<IEnumerable<User>> GetUsers(int page = 1, int pageSize = 10)
        {
            try
            {
                if (page <= 0 || pageSize <= 0)
                    return BadRequest("Page and pageSize must be positive integers.");

                var pagedUsers = users.Skip((page - 1) * pageSize).Take(pageSize);
                return Ok(pagedUsers);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // GET: api/users/{id}
        [HttpGet("{id}")]
        public ActionResult<User> GetUserById(int id)
        {
            try
            {
                var user = users.FirstOrDefault(u => u.Id == id);
                if (user == null)
                    return NotFound($"User with ID {id} not found.");
                return Ok(user);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // POST: api/users
        [HttpPost]
        public ActionResult<User> CreateUser([FromBody] User newUser)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                newUser.Id = users.Any() ? users.Max(u => u.Id) + 1 : 1;
                users.Add(newUser);

                return CreatedAtAction(nameof(GetUserById), new { id = newUser.Id }, newUser);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // PUT: api/users/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, [FromBody] User updatedUser)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var user = users.FirstOrDefault(u => u.Id == id);
                if (user == null)
                    return NotFound($"User with ID {id} not found.");

                user.Name = updatedUser.Name;
                user.Email = updatedUser.Email;
                user.Department = updatedUser.Department;

                return NoContent();
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // DELETE: api/users/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            try
            {
                var user = users.FirstOrDefault(u => u.Id == id);
                if (user == null)
                    return NotFound($"User with ID {id} not found.");

                users.Remove(user);
                return NoContent();
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

    }
}