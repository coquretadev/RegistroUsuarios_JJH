using RegistroUsuarios_JJH.App.Dto;

namespace RegistroUsuarios_JJH.App.Service;

public interface IUserService
{
    Task<IEnumerable<UserDto>> GetAllUsersAsync();
    Task<UserDto> GetUserByIdAsync(Guid userId);
    Task<UserDto> CreateUserAsync(CreateUserDto userDto);
}