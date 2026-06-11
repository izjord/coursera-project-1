using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public interface IUserService
{
    IEnumerable<User> GetAll(string? nameFilter = null, string? departmentFilter = null);
    User? GetById(int id);
    bool EmailExists(string email, int excludeId = 0);
    User Create(CreateUserRequest request);
    User? Update(int id, CreateUserRequest request);
    bool Delete(int id);
}
