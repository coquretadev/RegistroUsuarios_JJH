using RegistroUsuarios_JJH.Entities;

namespace RegistroUsuarios_JJH.Infraestructure;

public interface IUserRepository
{
    Task<IEnumerable<UserAgg>> GetAllUsersAsync();
    Task<UserAgg?> GetUserByIdAsync(Guid userId);
    Task<UserAgg> CreateUserAsync(UserAgg user);
}