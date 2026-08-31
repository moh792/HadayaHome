using DTOs;
using HadayaModels;

namespace Interfaces
{
    public interface IUserService
    {
        Task<UserResponseDto> GetUserByIdAsync(string id);
        Task<UserResponseDto> GetUserByEmailAsync(string email);
        Task<UserResponseDto> GetUserByPhoneNumberAsync(string phoneNumber);
        Task<IEnumerable<UserResponseDto>> ListAllUsersAsync();
        Task<bool> RegisterUserAsync(RegisterDto dto);
        Task<bool> LoginUserAsync(LoginDto dto);
        Task UpdateUserAsync(string id, UpdateUserDto dto);
        Task DeleteUserAsync(string id);
    }
}
