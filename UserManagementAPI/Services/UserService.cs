using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public class UserService : IUserService
{
    private readonly List<User> _users = [];
    private readonly object _lock = new();
    private int _nextId = 1;

    public IEnumerable<User> GetAll(string? nameFilter = null, string? departmentFilter = null)
    {
        lock (_lock)
        {
            var query = _users.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(nameFilter))
                query = query.Where(u => u.Name.Contains(nameFilter.Trim(), StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(departmentFilter))
                query = query.Where(u => u.Department.Equals(departmentFilter.Trim(), StringComparison.OrdinalIgnoreCase));

            return [.. query];
        }
    }

    public User? GetById(int id)
    {
        lock (_lock)
        {
            return _users.FirstOrDefault(u => u.Id == id);
        }
    }

    public bool EmailExists(string email, int excludeId = 0)
    {
        lock (_lock)
        {
            return _users.Any(u =>
                u.Id != excludeId &&
                u.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase));
        }
    }

    public User Create(CreateUserRequest request)
    {
        lock (_lock)
        {
            var user = new User
            {
                Id = _nextId++,
                Name = request.Name.Trim(),
                Email = request.Email.Trim().ToLowerInvariant(),
                Department = request.Department.Trim(),
                CreatedAt = DateTime.UtcNow
            };
            _users.Add(user);
            return user;
        }
    }

    public User? Update(int id, CreateUserRequest request)
    {
        lock (_lock)
        {
            var existing = _users.FirstOrDefault(u => u.Id == id);
            if (existing is null) return null;

            existing.Name = request.Name.Trim();
            existing.Email = request.Email.Trim().ToLowerInvariant();
            existing.Department = request.Department.Trim();
            return existing;
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user is null) return false;

            _users.Remove(user);
            return true;
        }
    }
}
