using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly UserService _userService;

    public UserController(UserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public ActionResult<IEnumerable<User>> GetAllUsers()
    {
        try
        {
            return Ok(_userService.GetAllUsers());
        }
        catch (Exception ex)
        {   
            return Problem($"Unexpected error: {ex.Message}");
        }
    }

    [HttpGet("{id}")]
    public ActionResult<User> GetUserById(int id)
    {
       try
       {
         var user = _userService.GetById(id);
        if (user == null) return NotFound();
        return Ok(user);
       }
       catch (Exception ex)
       {
        
        return Problem($"Unexpected error: {ex.Message}");
       }
    }

    [HttpPost]
    public ActionResult CreateUser(User user)
    {
        if(string.IsNullOrWhiteSpace(user.FirstName) || string.IsNullOrWhiteSpace(user.LastName))
        {
            return BadRequest("First name and last name are required.");
        }

        if (!user.Email.Contains("@"))
        {
            return BadRequest("Invalid email format.");
        }

        try
        {
            _userService.Create(user);
            return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, user);
        }
        catch (Exception ex)
        {
            return Problem($"Unexpected error: {ex.Message}");
        }
    }

    [HttpPut("{id}")]
    public ActionResult UpdateUser(int id, User user)
    {
       try
       {
         if (id != user.Id) return BadRequest();
        var existingUser = _userService.GetById(id);
        if (existingUser == null) return NotFound();
        _userService.Update(id, user);
        return NoContent();
       }
       catch (Exception ex)
       {
        
            return Problem($"Unexpected error: {ex.Message}");
       }
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteUser(int id)
    {
        try
        {
            var existingUser = _userService.GetById(id);
        if (existingUser == null) return NotFound();
        _userService.Delete(id);
        return NoContent();
        }
        catch (Exception ex)
        {
            return Problem($"Unexpected error: {ex.Message}");
        }
    }
}
