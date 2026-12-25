using Application.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Repositories
{
    public interface ICategoryRepository
    {
        Task<int> CreateAsync(Category category);
        Task<IEnumerable<Category>> GetByUserAsync(int userId);
        Task<int> UpdateAsync(Category category);
        Task<int> DeleteAsync(int id, int userId);
    }
}
