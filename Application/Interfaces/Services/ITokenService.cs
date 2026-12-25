using Application.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Services
{
    public interface ITokenService
    {
        (string Token,DateTime ExpiresAt) GenerateAccessToken(User user);
        string GenerateRefreshToken();
        string HashToken(string token);
    }
}
