using Shared.Common;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Services
{
    public interface ICategoryService
    {
        Task<ApiResponse<CategoryResponse>> CreateCategoryAsync(int userId, CreateCategoryRequest request);
        Task<ApiResponse<List<CategoryResponse>>> GetCategoriesAsync(int userId);
        Task<ApiResponse<CategoryResponse>> UpdateCategoryAsync(int userId, int id, UpdateCategoryRequest request);
        Task<ApiResponse<bool>> DeleteCategoryAsync(int userId, int id);
    }
}
