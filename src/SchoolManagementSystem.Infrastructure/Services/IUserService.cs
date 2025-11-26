
using SchoolManagementSystem.Domain.Entities;

namespace SchoolManagementSystem.API.Services
{
    public interface IUserService
    {
        Task<User?> GetByIdAsync(int id);
        Task<User?> GetByEmailAsync(string email);
    }
}