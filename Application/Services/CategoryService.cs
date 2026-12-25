using Application.Entities;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Shared.Common;
using Shared.Dtos;

namespace Application.Services
{
    public class CategoryService(ICategoryRepository repository):ICategoryService
    {
        public async Task<ApiResponse<CategoryResponse>> CreateCategoryAsync(int userId, CreateCategoryRequest request)
        {
            var id = await repository.CreateAsync(new Category { UserId=userId,Name=request.Name.Trim()});
            if (id == -1)
            {
                return  ApiResponse<CategoryResponse>.Fail(409, "A category with this name is already exists");
            }
            var response = new CategoryResponse { Id = id, Name = request.Name.Trim() };
            return ApiResponse<CategoryResponse>.Success(response,"Category created.",201);
        }
        public async Task<ApiResponse<List<CategoryResponse>>> GetCategoriesAsync(int userId)
        {
            var categories = await repository.GetByUserAsync(userId);

            var response = categories
                .Select(c => new CategoryResponse { Id = c.Id, Name = c.Name })
                .ToList();

            return ApiResponse<List<CategoryResponse>>.Success(response, "Success");
        }
        public async Task<ApiResponse<CategoryResponse>> UpdateCategoryAsync(int userId, int id, UpdateCategoryRequest request)
        {
            var name = request.Name.Trim();

            var status = await repository.UpdateAsync(new Category { Id = id, UserId = userId, Name = name });

            if (status == 0)
            {
                return ApiResponse<CategoryResponse>.Fail(404, "Category not found.");
            }
            if (status == -1)
            {
                return ApiResponse<CategoryResponse>.Fail(409, "A category with this name already exists.");
            }

            var response = new CategoryResponse { Id = id, Name = name };
            return ApiResponse<CategoryResponse>.Success(response, "Category updated.");
        }
        public async Task<ApiResponse<bool>> DeleteCategoryAsync(int userId, int id)
        {
            var status = await repository.DeleteAsync(id, userId);

            if (status == 0)
            {
                return ApiResponse<bool>.Fail(404, "Category not found.");
            }
            if (status == -1)
            {
                return ApiResponse<bool>.Fail(409, "This category is used by expenses and cannot be deleted.");
            }

            return ApiResponse<bool>.Success(true, "Category deleted.");
        }
    }
}
