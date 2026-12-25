using Application.Entities;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Settings;
using Microsoft.Extensions.Options;
using Shared.Common;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services;

public class AuthService(IUserRepository repository, IPasswordHasher passwordHasher,
    ITokenService tokenService, IOptions<JwtSettings> jwtOptions
    ) : IAuthService
{
    private readonly IUserRepository _repository=repository;
    private readonly IPasswordHasher _passwordHasher=passwordHasher;
    private readonly ITokenService _tokenService=tokenService;
    private readonly IOptions<JwtSettings> _jwtOptions=jwtOptions;
    public async Task<UserResponse> SignupAsync(SignupRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var existingUser = await repository.GetEmailByAsync(email);
        if (existingUser is not null)
        {
            return new UserResponse
            {
                StatusCode = 200,
                Message = "Email-Id already exist",
                UserMessage = "Account with this email is already exists. Use different Email-Id."
            };

        }

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = email,
            HashedPassword = passwordHasher.Hash(request.Password)
        };
        user.Id = await repository.CreateUser(user);
        return new UserResponse
        {
            StatusCode = 201,
            Message = "Account Created Successfully.",
            UserMessage = "Account Created Successfully.",
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email

        };

    }

    public async Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await repository.GetEmailByAsync(email);
        if (user is null || !passwordHasher.Verify(request.Password, user.HashedPassword))
        {
            return ApiResponse<LoginResponse>.Fail(401, "Invalid email or password.");
        }
        var (accessToken, expiresAt) = tokenService.GenerateAccessToken(user);
        var refreshToken = tokenService.GenerateRefreshToken();

        await repository.RefreshTokenAsync(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = tokenService.HashToken(refreshToken),
            ExpiresAt = DateTime.UtcNow.AddDays(jwtOptions.Value.RefreshTokenExpirationDays)
        });

        var response = new LoginResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            AccessTokenExpiration = expiresAt,
            User = new UserResponse
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                StatusCode = 200,
                Message = "Login successful.",
                UserMessage = "Login successful."
            }
        };

        return ApiResponse<LoginResponse>.Success(response, "Login successful.");
    }

    public async Task<ApiResponse<LoginResponse>> RefreshTokenAsync(RefreshTokenRequest request)
    {
        var newRefreshToken =  _tokenService.GenerateRefreshToken();
        var user = await _repository.RotateRefreshTokenAsync(
            _tokenService.HashToken(request.RefreshToken),
            _tokenService.HashToken(newRefreshToken),
            DateTime.UtcNow.AddDays(_jwtOptions.Value.RefreshTokenExpirationDays)
            );
        if(user is null)
        {
            return ApiResponse<LoginResponse>.Fail(401, "Invalid refresh token.");
        }
        var (accessToken, expiresAt) = _tokenService.GenerateAccessToken(user);
        return ApiResponse<LoginResponse>.Success(new LoginResponse
        {
            AccessToken = accessToken,
            RefreshToken = newRefreshToken,
            AccessTokenExpiration = expiresAt
        }, "Token refreshed successfully.");
    }

    public async Task<ApiResponse<bool>> LogoutAsync(RefreshTokenRequest request)
    {
        await _repository.RevokeRefreshTokenAsync(_tokenService.HashToken(request.RefreshToken));
        return ApiResponse<bool>.Success(true,"Loggedout successfully");

    }
    public async Task<ApiResponse<UserResponse>> GetCurrentUserAsync(long id)
    {
        var user=await _repository.GetUserByIdAsync(id);
        if(user is null)
        {
            return ApiResponse<UserResponse>.Fail(404, "User Not Found");
        }
        var response = new UserResponse
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email
        };
        return ApiResponse<UserResponse>.Success(response, "Success");

    }
}

