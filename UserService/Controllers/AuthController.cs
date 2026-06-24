using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserService.DTO;
using UserService.Models;
using UserService.Services;

namespace UserService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _service;
        private readonly UserDbContext _context;

        //private readonly UserManagementService _s; 

        //public UserController(IUserService service) => _service = service;

        public UserController(IUserService service,UserDbContext context)
        {
            _service = service;
            _context = context;
            
        }

        //[HttpPost("login")]
        //public async Task<IActionResult> Login([FromBody] UserLoginDTO loginDto)
        //{
        //    if (loginDto.Email_Id)
        //        var token = await _service.LoginAsync(loginDto);
        //    if (token == null) return Unauthorized("Invalid username or password.");
        //    return Ok(new { Token = token });
        //}

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDTO loginDTO)
        {
            //var user = await _s.VerifyUserCredential(loginDTO.Email_Id, loginDTO.Password);
            var token = await _service.LoginAsync(loginDTO);
            User g = _context.Users.FirstOrDefault(o => o.Email_Id == loginDTO.Email_Id);

            if (token == null)
            {
                return Unauthorized(new { message = "Sorry credentails wrong" });
            }
            return Ok(new { Token = token,role = g.Role,email = loginDTO.Email_Id});
        }




        [HttpPost("register")]
        //[Authorize(Roles = "FleetManager")] // Only Fleet Managers can register new accounts
        public async Task<IActionResult> Register([FromBody] UserCreateDTO createDto)
        {
            var user = await _service.RegisterAsync(createDto);
            return Ok(user);
        }

        [HttpGet]
        //[Authorize(Roles = "FleetManager")]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllUsersAsync());

        [HttpDelete("{id}")]
        [Authorize(Roles = "FleetManager")]
        public async Task<IActionResult> Delete(int id) =>
            await _service.DeleteUserAsync(id) ? Ok("User deleted.") : NotFound();
    }
}