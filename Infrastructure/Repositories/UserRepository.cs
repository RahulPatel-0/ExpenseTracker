using Application.Entities;
using Application.Interfaces.Repositories;
using Dapper;
using ExpenseTracker.Infrastructure.Data;
using Infrastructure.Data;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class UserRepository(IDapperHelper _dapper):IUserRepository
    {
        public Task<User?> GetEmailByAsync(string email)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@Email", email);
            return _dapper.QuerySingleOrDefaultAsync<User?>("USP_User_GetByEmail", param);
        }
        
        public async Task<int> CreateUser(User user)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@FullName", user.FullName);
            param.Add("@Email", user.Email);
            param.Add("@PasswordHash", user.HashedPassword);
            return await _dapper.ExecuteScalarAsync<int>
                ("USP_User_Create", param);
        }

        public async Task<int> RefreshTokenAsync(RefreshToken request)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@UserId", request.UserId);
            param.Add("@TokenHash", request.TokenHash);
            param.Add("@ExpiresAt", request.ExpiresAt);
            return await _dapper.ExecuteScalarAsync<int>("USP_RefreshToken_Create", param);
        }

        public async Task<User?> RotateRefreshTokenAsync(string oldTokenHash, string newTokenHash, DateTime newExpiresAt)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@OldTokenHash", oldTokenHash);
            param.Add("@NewTokenHash", newTokenHash);
            param.Add("@NewExpiresAt", newExpiresAt);
            return await _dapper.QuerySingleOrDefaultAsync<User?>("USP_RefreshToken_Rotate", param);
        }
        public async Task<int> RevokeRefreshTokenAsync(string tokenHash)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@TokenHash", tokenHash);
           return  await _dapper.ExecuteScalarAsync<int>("USP_RefreshToken_RevokeByHash", parameters);
        }
        public async Task<User?> GetUserByIdAsync(long id)
        {
            DynamicParameters parameters= new DynamicParameters();
            parameters.Add("@Id", id);
            return await  _dapper.QuerySingleOrDefaultAsync<User>("USP_User_GetById", parameters);
        }
    }
}
