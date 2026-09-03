using DTOs;
using HadayaModels;

namespace HadayaMapper
{
    public static class UserMapper
    {
        public static UserResponseDto ToDTO(Customer model)
        {
            return new UserResponseDto
            {
                Id = model.Id,
                Email = model.Email,
                Name = model.Name,
                PhoneNumber = model.PhoneNumber,
                OrderCount = model.orders?.Count ?? 0
            };
        }

        public static void UpdateUser(Customer model, UpdateUserDto dto)
        {
            if (!string.IsNullOrEmpty(dto.Name))
                model.Name = dto.Name;
            
            if (!string.IsNullOrEmpty(dto.PhoneNumber) && dto.PhoneNumber.Length == 11)
                model.PhoneNumber = dto.PhoneNumber;
        }
    }
}
