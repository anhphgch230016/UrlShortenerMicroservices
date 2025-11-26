using Microsoft.EntityFrameworkCore;
using UserService.Data;
using UserService.DTOs;
using UserService.Models;

namespace UserService.Services;

public class UserServiceImpl : IUserService
{
    private readonly UserDbContext _context;
    private readonly ILogger<UserServiceImpl> _logger;

    public UserServiceImpl(UserDbContext context, ILogger<UserServiceImpl> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<UserDto>> GetAllUsersAsync(int page = 1, int pageSize = 10)
    {
        _logger.LogInformation("Getting all users - Page: {Page}, PageSize: {PageSize}", page, pageSize);

        var users = await _context.Users
            .OrderByDescending(u => u.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return users.Select(MapToDto);
    }

    public async Task<UserDto?> GetUserByIdAsync(string id)
    {
        _logger.LogInformation("Getting user by ID: {UserId}", id);

        var user = await _context.Users.FindAsync(id);

        if (user == null)
        {
            _logger.LogWarning("User not found with ID: {UserId}", id);
            return null;
        }

        return MapToDto(user);
    }

    public async Task<UserDto?> GetUserByEmailAsync(string email)
    {
        _logger.LogInformation("Getting user by email: {Email}", email);

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email);

        if (user == null)
        {
            _logger.LogWarning("User not found with email: {Email}", email);
            return null;
        }

        return MapToDto(user);
    }

    public async Task<UserDto> CreateUserAsync(CreateUserDto dto)
    {
        _logger.LogInformation("Creating new user with email: {Email}", dto.Email);

        // Check if email already exists
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == dto.Email);

        if (existingUser != null)
        {
            _logger.LogWarning("User with email {Email} already exists", dto.Email);
            throw new InvalidOperationException($"User with email '{dto.Email}' already exists");
        }

        var user = new User
        {
            Id = Guid.NewGuid().ToString(),
            Email = dto.Email,
            FullName = dto.FullName,
            PhoneNumber = dto.PhoneNumber,
            Address = dto.Address,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        _logger.LogInformation("User created successfully with ID: {UserId}", user.Id);

        return MapToDto(user);
    }

    public async Task<UserDto?> UpdateUserAsync(string id, UpdateUserDto dto)
    {
        _logger.LogInformation("Updating user with ID: {UserId}", id);

        var user = await _context.Users.FindAsync(id);

        if (user == null)
        {
            _logger.LogWarning("User not found for update with ID: {UserId}", id);
            return null;
        }

        // Update only provided fields
        if (dto.FullName != null)
        {
            user.FullName = dto.FullName;
        }

        if (dto.IsActive.HasValue)
        {
            user.IsActive = dto.IsActive.Value;
        }

        if (dto.PhoneNumber != null)
        {
            user.PhoneNumber = dto.PhoneNumber;
        }

        if (dto.Address != null)
        {
            user.Address = dto.Address;
        }

        user.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        _logger.LogInformation("User updated successfully with ID: {UserId}", id);

        return MapToDto(user);
    }

    public async Task<bool> DeleteUserAsync(string id)
    {
        _logger.LogInformation("Deleting user with ID: {UserId}", id);

        var user = await _context.Users.FindAsync(id);

        if (user == null)
        {
            _logger.LogWarning("User not found for deletion with ID: {UserId}", id);
            return false;
        }

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();

        _logger.LogInformation("User deleted successfully with ID: {UserId}", id);

        return true;
    }

    public async Task<UserStatsDto> GetUserStatsAsync()
    {
        _logger.LogInformation("Getting user statistics");

        var totalUsers = await _context.Users.CountAsync();
        var activeUsers = await _context.Users.CountAsync(u => u.IsActive);
        var inactiveUsers = totalUsers - activeUsers;

        var today = DateTime.UtcNow.Date;
        var newUsersToday = await _context.Users
            .CountAsync(u => u.CreatedAt >= today);

        return new UserStatsDto
        {
            TotalUsers = totalUsers,
            ActiveUsers = activeUsers,
            InactiveUsers = inactiveUsers,
            NewUsersToday = newUsersToday
        };
    }

    public async Task<int> GetTotalUsersCountAsync()
    {
        return await _context.Users.CountAsync();
    }

    private UserDto MapToDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            FullName = user.FullName,
            CreatedAt = user.CreatedAt,
            IsActive = user.IsActive,
            LastLoginAt = user.LastLoginAt,
            PhoneNumber = user.PhoneNumber,
            Address = user.Address,
            UpdatedAt = user.UpdatedAt
        };
    }
}