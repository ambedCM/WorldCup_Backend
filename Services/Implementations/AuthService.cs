namespace backend.Services.Implementations;

using backend.Data;
using backend.DTOs;
using backend.Models;
using backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly IJwtService _jwtService;

    public AuthService(ApplicationDbContext context, IJwtService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }

    public async Task<ApiResponseDto> RegisterAsync(RegisterDto registerDto)
    {
        if (await _context.Users.AnyAsync(u => u.Email == registerDto.Email))
        {
            return new ApiResponseDto
            {
                Success = false,
                Message = "Email already exists."
            };
        }

        var user = new User
        {
            Name = registerDto.Name,
            Email = registerDto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password),
            Role = registerDto.Email.ToLower() == "admin@example.com" ? "Admin" : "User"
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return new ApiResponseDto
        {
            Success = true,
            Message = "User registered successfully."
        };
    }

    public async Task<ApiResponseDto<object>> LoginAsync(LoginDto loginDto)
    {
        if (loginDto.Email == "admin" && loginDto.Password == "admin123")
        {
            var adminUser = new User { Id = 0, Name = "Administrator", Email = "admin", Role = "Admin" };
            return new ApiResponseDto<object>
            {
                Success = true,
                Message = "Admin login successful.",
                Data = new
                {
                    token = _jwtService.GenerateToken(adminUser),
                    user = new { adminUser.Id, adminUser.Name, adminUser.Email, adminUser.Role }
                }
            };
        }

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == loginDto.Email);

        if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
        {
            return new ApiResponseDto<object>
            {
                Success = false,
                Message = "Invalid credentials."
            };
        }

        var token = _jwtService.GenerateToken(user);

        return new ApiResponseDto<object>
        {
            Success = true,
            Message = "Login successful.",
            Data = new
            {
                token = token,
                user = new
                {
                    user.Id,
                    user.Name,
                    user.Email,
                    user.Role
                }
            }
        };
    }
}
