using Application.Entities;
using Application.Interfaces.Repositories;
using Dapper;
using Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class CategoryRepository(IDapperHelper dapper): ICategoryRepository
    {
        public async Task<int> CreateAsync(Category request)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@UserId", request.UserId);
            parameters.Add("@Name", request.Name);
            return await dapper.ExecuteScalarAsync<int>("USP_Category_Create", parameters);

        }
        public async  Task<IEnumerable<Category>> GetByUserAsync(int userId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            return await dapper.QueryAsync<Category>("USP_Category_GetByUser", parameters);
        }
        public async Task<int> UpdateAsync(Category category)
        {
            DynamicParameters parameters= new DynamicParameters();
            parameters.Add("@Id", category.Id);
            parameters.Add("@UserId", category.UserId);
            parameters.Add("@Name", category.Name);
            return await dapper.ExecuteScalarAsync<int>(
                "usp_Category_Update",parameters);
        }
        public async Task<int> DeleteAsync(int id, int userId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@Id", id);
            parameters.Add("@UserId", userId);
            return await dapper.ExecuteScalarAsync<int>("USP_Category_Delete",parameters);
        }
    }
}
