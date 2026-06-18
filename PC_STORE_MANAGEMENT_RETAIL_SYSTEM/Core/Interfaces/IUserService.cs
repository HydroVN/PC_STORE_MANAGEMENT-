using System.Collections.Generic;
using System.Threading.Tasks;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.DTOs;
using PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Entities;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Interfaces
{
    public interface IUserService
    {
        Task<UserDto?> AuthenticateAsync(string email, string password);
        Task<UserDto> RegisterAsync(string username, string email, string password);
        Task<UserDto?> GetByIdAsync(int id);
        Task<IEnumerable<UserDto>> GetUsersAsync();
        Task DeleteUserAsync(int id, string deletedBy);
    }
}
