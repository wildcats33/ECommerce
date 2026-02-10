using ApparelStore.Core.DTOs;

namespace ApparelStore.Core.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto?> RegisterAsync(RegisterDto registerDto);
    Task<AuthResponseDto?> LoginAsync(LoginDto loginDto);
    Task<UserDto?> GetUserByIdAsync(string userId);
    Task<bool> UpdateUserAsync(string userId, UpdateUserDto updateDto);
}
