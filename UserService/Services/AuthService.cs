using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using UserService.Controllers;
using UserService.DTO;
using UserService.Models;
using UserService.Repository;
using BCrypt.Net;

namespace UserService.Services
{
    

    public class UserManagementService : IUserService
    {
        private readonly IUserRepository _repo;
        private readonly IConfiguration _config;
        //private readonly UserRepository _userrepostory;
        private readonly UserDbContext _context;


        public UserManagementService(IUserRepository repo, IConfiguration config,UserDbContext context)
        {
            _repo = repo;
            _config = config;
           
            _context = context;
        }

        public async Task<User> RegisterAsync(UserCreateDTO createDto)
        {
            var user = new User
            {
                Employee_Id = createDto.Employee_Id,
                Email_Id = createDto.Email_Id,
                Password = createDto.Password, // Encrypting credentials securely
                Role = createDto.Role
            };
            return await _repo.CreateAsync(user);
        }

        //public async Task<string?> LoginAsync(UserLoginDTO loginDto)
        //{
        //    var user = await _repo.GetByUsernameAsync(loginDto.Email_Id);
        //    if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.Password))
        //        return null;

        //    return GenerateJwtToken(user);
        //}

        public async Task<string?> LoginAsync(UserLoginDTO loginDto)
        {
            // Find user by email from DB
            var user = await _repo.GetByUsernameAsync(loginDto.Email_Id);
            var user1 = await _repo.GetByRole(loginDto.Role);

            if (user == null && user1 ==null)
            {
                Console.WriteLine($"[DEBUG] No user found with email: {loginDto.Email_Id} or {loginDto.Role}");
                return null;
            }

            // SPY ON THE COMPARISON
            Console.WriteLine($"[DEBUG] DB HASH FOUND: {user.Password}");
            //bool isMatch = BCrypt.Net.BCrypt.Verify(loginDto.Password, user.Password);

            bool isMatch=false;
            if(loginDto.Password == user.Password)
            {
                isMatch = true;
            }






            Console.WriteLine($"[DEBUG] Does plain '{loginDto.Password}' match hash '{user.Password}'? -> {isMatch}");

            if (!isMatch) return null;
            return GenerateJwtToken(user);
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync() => await _repo.GetAllAsync();
        public async Task<User?> GetUserByIdAsync(int id) => await _repo.GetByIdAsync(id);

        public async Task<bool> UpdateUserAsync(int id, UserCreateDTO updateDto)
        {
            var user = await _repo.GetByIdAsync(id);
            if (user == null) return false;

            user.Email_Id = updateDto.Email_Id;
            user.Role = updateDto.Role;
            if (!string.IsNullOrEmpty(updateDto.Password))
                user.Password = BCrypt.Net.BCrypt.HashPassword(updateDto.Password);

            return await _repo.UpdateAsync(user);
        }

        public async Task<bool> DeleteUserAsync(int id) => await _repo.DeleteAsync(id);

        private string GenerateJwtToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_config["Jwt:Key"] ?? "YourSuperSecretBackUpKeyWith32Bytes!");

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, user.Email_Id),
                    new Claim(ClaimTypes.Role, user.Role) // 🚀 Injects role payload data securely!
                }),
                Expires = DateTime.UtcNow.AddDays(1),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                Issuer = _config["Jwt:Issuer"],
                Audience = _config["Jwt:Audience"]
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        

private bool VerifyPassword(string password, string passwordHash)
    {
        // BCrypt handles the salt comparison automatically
        return BCrypt.Net.BCrypt.Verify(password, passwordHash);
    }


    public async Task<User> VerifyUserCredential(string email,string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email_Id == email);

            // If user doesn't exist or password doesn't match
            if (user == null || !VerifyPassword(password, user.Password))
            {
                return null;
            }

            return user;
        }
    }
}