using Application.Entities;
using Shared.Common;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<UserResponse> SignupAsync(SignupRequest request);
        Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request);
        Task<ApiResponse<LoginResponse>> RefreshTokenAsync(RefreshTokenRequest request);
        Task<ApiResponse<bool>> LogoutAsync(RefreshTokenRequest request);
        Task<ApiResponse<UserResponse>> GetCurrentUserAsync(long id);
    }
}
