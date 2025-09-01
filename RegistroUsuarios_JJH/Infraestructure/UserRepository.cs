using RegistroUsuarios_JJH.Entities;

namespace RegistroUsuarios_JJH.Infraestructure;

public class UserRepository : IUserRepository
{
    private readonly List<UserAgg> _users;

    public UserRepository()
    {
        _users = new List<UserAgg>();
        SeedData();
    }

    public async Task<IEnumerable<UserAgg>> GetAllUsersAsync()
    {
        return await Task.FromResult(_users.ToList());
    }

    public async Task<UserAgg?> GetUserByIdAsync(Guid userId)
    {
        return await Task.FromResult(_users.FirstOrDefault(c => c.Id == userId));
    }

    public async Task<UserAgg> CreateUserAsync(UserAgg car)
    {
        // car.Id = Guid.NewGuid();
        car.CreatedAt = DateTime.Now;

        _users.Add(car);
        return await Task.FromResult(car);
    }


    private void SeedData()
    {
        var users = new List<UserAgg>
        {
            new UserAgg
            {
                Id = Guid.NewGuid(),
                Nombre = "Nombre1",
                Email = "email111@gmail.com",
                CreatedAt = DateTime.UtcNow
            },
            new UserAgg
            {
                Id = Guid.NewGuid(),
                Nombre = "Nombre2",
                Email = "email222@gmail.com",
                CreatedAt = DateTime.UtcNow
            }
        };
        _users.AddRange(users);
    }
}