using Application.Entities;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetEmailByAsync(string email);
        Task<int> CreateUser(User request);
        Task<int> RefreshTokenAsync(RefreshToken request);
        Task<User?> RotateRefreshTokenAsync(string oldTokenHash, string newTokenHash, DateTime newExpiresAt);
        Task<int> RevokeRefreshTokenAsync(string tokenHash);
        Task<User?> GetUserByIdAsync(long id);
    }

}
