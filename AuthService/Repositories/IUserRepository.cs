using AuthService.Entities;

namespace AuthService.Repositories;

public interface IUserRepository
{
    Task<bool> EmailExistsAsync(string email);
    Task<bool> PhoneExistsAsync(string phone);
    Task<User?> GetByEmailWithRolesAsync(string email);
    Task AddWithRoleAsync(User user, Role role);
}
