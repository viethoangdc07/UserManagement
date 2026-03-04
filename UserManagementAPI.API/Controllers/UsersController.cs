using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Application.Interfaces;

namespace UserManagementAPI.API.Controllers;


[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "admin")]
public class UsersController : ControllerBase
{
    private readonly ILogger<UsersController> _logger;
    private readonly IUserService _userService;
    private readonly IUserRepository _userRepository;

    public UsersController(IUserRepository userRepository, IUserService userService, ILogger<UsersController> logger)
    {
    _userRepository = userRepository;
    _logger = logger;
    _userService = userService;
    }
    [Authorize(Roles = "admin")]
    [HttpGet]
    public async Task<IActionResult> GetUsers(int page = 1, int pageSize = 10)
    {
        var users = _userService.GetPagedAsync(page,pageSize);
        return Ok(users);
        
    }
    
    [Authorize(Roles = "admin")]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetUser(int id)
    {
        var user = await _userService.GetByIdAsync(id);

        if (user == null)
            return NotFound();

        return Ok(user);
    }
}