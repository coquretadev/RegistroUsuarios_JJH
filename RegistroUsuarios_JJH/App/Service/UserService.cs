using RegistroUsuarios_JJH.App.Dto;
using RegistroUsuarios_JJH.Entities;
using RegistroUsuarios_JJH.Infraestructure;

namespace RegistroUsuarios_JJH.App.Service;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ICacheService _cacheService;

    public UserService(IUserRepository userRepository, ICacheService cacheService)
    {
        _userRepository = userRepository;
        _cacheService = cacheService;
    }

    public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
    {
        const string cacheKey = "getallusers";

        var cachedUsers = await _cacheService.GetAsync<IEnumerable<UserDto>>(cacheKey);
        if (cachedUsers != null)
            return cachedUsers;

        var users = await _userRepository.GetAllUsersAsync();
        var result = users.Select(Mapping);

        await _cacheService.SetAsync(cacheKey, result, TimeSpan.FromMinutes(10));
        return result;
    }

    public async Task<UserDto> GetUserByIdAsync(Guid userId)
    {
        string cacheKey = $"user_{userId}";

        var cachedUsers = await _cacheService.GetAsync<UserDto>(cacheKey);
        if (cachedUsers != null)
            return cachedUsers;

        var user = await _userRepository.GetUserByIdAsync(userId);
        if (user == null)
            return null;

        var userDto = Mapping(user);
        await _cacheService.SetAsync(cacheKey, userDto, TimeSpan.FromMinutes(10));
        return userDto;
    }
    
    public async Task<UserDto> CreateUserAsync(CreateUserDto userDto)
    {
        var user = new UserAgg
        {
            Id = Guid.NewGuid(),
            Nombre = userDto.Nombre,
            Email = userDto.Email
        };

        var createdUser = await _userRepository.CreateUserAsync(user);
        
        var mapped = Mapping(createdUser);
        // Guarda el usuario recién creado en caché por su Id (para GetUserByIdAsync)
        await _cacheService.SetAsync($"user_{createdUser.Id}", mapped, TimeSpan.FromMinutes(10));
        // actualizar lista completa también
        var allUsers = await _userRepository.GetAllUsersAsync();
        var mappedUsers = allUsers.Select(Mapping);
        await _cacheService.SetAsync("getallusers", mappedUsers, TimeSpan.FromMinutes(10));
        return mapped;
    }
    
    private static UserDto Mapping(UserAgg user)
    {
        return new UserDto
        {
            Id = user.Id,
            Nombre = user.Nombre,
            Email = user.Email,
            CreatedAt = user.CreatedAt
        };
    }
}