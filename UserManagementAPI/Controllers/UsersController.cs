using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserService userService, ILogger<UsersController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    // GET api/users?name=alice&department=HR
    [HttpGet]
    public ActionResult<IEnumerable<User>> GetAll(
        [FromQuery] string? name = null,
        [FromQuery] string? department = null)
    {
        try
        {
            var users = _userService.GetAll(name, department);
            return Ok(users);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error retrieving users");
            return StatusCode(500, new { message = "An unexpected error occurred." });
        }
    }

    // GET api/users/{id}
    [HttpGet("{id:int}")]
    public ActionResult<User> GetById(int id)
    {
        try
        {
            if (id <= 0)
                return BadRequest(new { message = "ID must be a positive integer." });

            var user = _userService.GetById(id);
            if (user is null)
                return NotFound(new { message = $"User {id} not found." });

            return Ok(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error retrieving user {Id}", id);
            return StatusCode(500, new { message = "An unexpected error occurred." });
        }
    }

    // POST api/users
    [HttpPost]
    public ActionResult<User> Create([FromBody] CreateUserRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            if (_userService.EmailExists(request.Email))
                return Conflict(new { message = $"A user with email '{request.Email}' already exists." });

            var created = _userService.Create(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error creating user");
            return StatusCode(500, new { message = "An unexpected error occurred." });
        }
    }

    // PUT api/users/{id}
    [HttpPut("{id:int}")]
    public ActionResult<User> Update(int id, [FromBody] CreateUserRequest request)
    {
        try
        {
            if (id <= 0)
                return BadRequest(new { message = "ID must be a positive integer." });

            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            if (_userService.EmailExists(request.Email, excludeId: id))
                return Conflict(new { message = $"Email '{request.Email}' is already used by another user." });

            var updated = _userService.Update(id, request);
            if (updated is null)
                return NotFound(new { message = $"User {id} not found." });

            return Ok(updated);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error updating user {Id}", id);
            return StatusCode(500, new { message = "An unexpected error occurred." });
        }
    }

    // DELETE api/users/{id}
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        try
        {
            if (id <= 0)
                return BadRequest(new { message = "ID must be a positive integer." });

            if (!_userService.Delete(id))
                return NotFound(new { message = $"User {id} not found." });

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error deleting user {Id}", id);
            return StatusCode(500, new { message = "An unexpected error occurred." });
        }
    }
}
