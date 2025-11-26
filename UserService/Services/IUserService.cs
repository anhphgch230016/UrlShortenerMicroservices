using UserService.DTOs;

namespace UserService.Services;

public interface IUserService
{
    Task<IEnumerable<UserDto>> GetAllUsersAsync(int page = 1, int pageSize = 10);
    Task<UserDto?> GetUserByIdAsync(string id);
    Task<UserDto?> GetUserByEmailAsync(string email);
    Task<UserDto> CreateUserAsync(CreateUserDto dto);
    Task<UserDto?> UpdateUserAsync(string id, UpdateUserDto dto);
    Task<bool> DeleteUserAsync(string id);
    Task<UserStatsDto> GetUserStatsAsync();
    Task<int> GetTotalUsersCountAsync();
}