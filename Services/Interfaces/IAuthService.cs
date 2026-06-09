namespace backend.Services.Interfaces;

using backend.DTOs;

public interface IAuthService
{
    Task<ApiResponseDto> RegisterAsync(RegisterDto registerDto);
    Task<ApiResponseDto<object>> LoginAsync(LoginDto loginDto);
}
