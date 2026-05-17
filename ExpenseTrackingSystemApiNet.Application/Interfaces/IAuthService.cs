using ExpenseTrackingSystemApiNet.Application.DTOs.Auth;
using ExpenseTrackingSystemApiNet.Application.DTOs.Common;

namespace ExpenseTrackingSystemApiNet.Application.Interfaces;

public interface IAuthService
{
    Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterDto dto);
    Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto);
    Task<ApiResponse<object>> ChangePasswordAsync(string userEmail, ChangePasswordDto dto);
}
