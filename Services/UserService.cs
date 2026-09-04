using DTOs;
using Interfaces;
using HadayaMapper;
using HadayaModels;
using Microsoft.AspNetCore.Identity;

namespace Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<Customer> _userManager;
        private readonly SignInManager<Customer> _signInManager;
        private readonly RoleManager<IdentityRole> _identityRole;

        public UserService(IWorkFlow repo, UserManager<Customer> userManager, SignInManager<Customer> signInManager, RoleManager<IdentityRole> identityRole)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _identityRole = identityRole;
        }

        public async Task<UserResponseDto> GetUserByIdAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                throw new InvalidOperationException("User not found");
            
            return UserMapper.ToDTO(user);
        }

        public async Task<UserResponseDto> GetUserByEmailAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                throw new InvalidOperationException("User not found");
            
            return UserMapper.ToDTO(user);
        }
        public async Task<UserResponseDto> GetUserByPhoneNumberAsync(string phoneNumber)
        {
            var user = await _userManager.FindByNameAsync(phoneNumber);
            if (user == null)
                throw new InvalidOperationException("User not found");

            return UserMapper.ToDTO(user);
        }
        public async Task<IEnumerable<UserResponseDto>> ListAllUsersAsync()
        {
            var users = _userManager.Users.ToList();
            return users.Select(UserMapper.ToDTO);
        }

        public async Task<bool> RegisterUserAsync(RegisterDto dto)
{
    if (string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
        return false;

    var user = new Customer
    {
        UserName = dto.Email,
        Email = dto.Email,
        Name = dto.Name,
        PhoneNumber = dto.PhoneNumber,
    };

    var result = await _userManager.CreateAsync(user, dto.Password);

    if (result.Succeeded)
    {
        // 1. تحديد الـ Role تلقائياً (الافتراضي Customer إلا لو أُرسلت Admin)
        string targetRole = !string.IsNullOrEmpty(dto.roleName) && 
                            dto.roleName.Equals("Admin", StringComparison.OrdinalIgnoreCase)
                            ? "Admin" 
                            : "Customer";

        // 2. التأكد من وجود الـ Role وإنشائها إذا لم تكن موجودة
        if (!await _identityRole.RoleExistsAsync(targetRole))
        {
            await _identityRole.CreateAsync(new IdentityRole(targetRole));
        }

        // 3. إسناد الـ Role للمستخدم
        await _userManager.AddToRoleAsync(user, targetRole);
    }

    return result.Succeeded;
}

        public async Task<bool> LoginUserAsync(LoginDto dto)
        {
            if (string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Password))
                return false;

            var user = await _userManager.FindByEmailAsync(dto.Email ?? string.Empty);
            if (user == null)
                return false;

            var result = await _signInManager.PasswordSignInAsync(user, dto.Password ?? string.Empty, false, false);
            return result.Succeeded;
        }

        public async Task UpdateUserAsync(string id, UpdateUserDto dto)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                throw new InvalidOperationException("User not found");

            UserMapper.UpdateUser(user, dto);
            await _userManager.UpdateAsync(user);
        }

        public async Task DeleteUserAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                throw new InvalidOperationException("User not found");

            await _userManager.DeleteAsync(user);
        }
    }
}
