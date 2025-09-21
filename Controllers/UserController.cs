using Microsoft.AspNetCore.Mvc;
using AssuranceBackend.Entities;
using Microsoft.IdentityModel.Tokens;
namespace AssuranceBackend.Controllers;

[ApiController]
[Route("[controller]")]
public class UserController : ControllerBase
{
    private static readonly List<User> users = new List<User>();

    private readonly ILogger<UserController> _logger;

    private readonly DBContext context;
    public UserController(ILogger<UserController> logger , DBContext context)
    {
        _logger = logger;
        this.context = context;

    }

    [HttpGet(Name = "User")]
    public IEnumerable<User> Get()
    {
        // Querying the student
        var query = context.Users;

        return query.ToList(); 
    }

    [HttpPost(Name = "User")]
    public IEnumerable<User> Save()
    {
        // Querying the student
        var query = context.Users;

        return query.ToList();
    }


}
