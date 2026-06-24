using UserService.DTO;
using UserService.Models;

namespace UserService.Services
{
   
    public interface IUserService
    {
        Task<string?> LoginAsync(UserLoginDTO loginDto);
        Task<User> RegisterAsync(UserCreateDTO createDto);
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User?> GetUserByIdAsync(int id);
        Task<bool> UpdateUserAsync(int id, UserCreateDTO updateDto);
        Task<bool> DeleteUserAsync(int id);
    }
}
