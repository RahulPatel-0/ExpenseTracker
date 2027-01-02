using Application.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Repositories
{
    public interface IExpenseRepository
    {
        Task<int> CreateAsync(Expense expense);
        Task<IEnumerable<ExpenseListItem>> GetByUserAsync(
    int userId, DateTime? fromDate, DateTime? toDate, int? categoryId, int pageNumber, int pageSize);
        Task<ExpenseListItem?> GetByIdAsync(int id, int userId);
        Task<int> UpdateAsync(Expense expense);
        Task<int> DeleteAsync(int id, int userId);
        Task<IEnumerable<CategorySummaryItem>> GetMonthlySummaryAsync(int userId, DateTime fromDate, DateTime toDate);
    }
}
