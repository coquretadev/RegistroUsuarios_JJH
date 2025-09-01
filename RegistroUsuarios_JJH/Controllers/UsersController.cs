using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using RegistroUsuarios_JJH.App.Dto;
using RegistroUsuarios_JJH.App.Service;

namespace RegistroUsuarios_JJH.Controllers;

[ApiController]
[Route("[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ICacheService _cacheService;
    private readonly IValidator<CreateUserDto> _createValidator;
    
    public UsersController(IUserService userService, IValidator<CreateUserDto> createValidator)
    {
        _userService = userService;
        _createValidator = createValidator;
    }
    
    [HttpGet]
    [Route("all")]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetUsers()
    {
        var cars = await _userService.GetAllUsersAsync();
        return Ok(cars);
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<UserDto>> GetUserById(Guid id)
    {
        var user = await _userService.GetUserByIdAsync(id);
        if (user == null)
            return NotFound($"Car with ID {id} not found");

        return Ok(user);
    }
    
    [HttpPost]
    [Route("")]
    public async Task<ActionResult<UserDto>> CreateUser(CreateUserDto userDto)
    {
        var validation = await _createValidator.ValidateAsync(userDto);
        if (!validation.IsValid)
            return BadRequest(validation.Errors);

        var newUser = await _userService.CreateUserAsync(userDto);
        
        if (newUser == null)
            return NotFound("user could not be created");

        return Ok(newUser);
    }
}