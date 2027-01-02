using Shared.Common;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Services
{
    public interface IExpenseService
    {
        Task<ApiResponse<ExpenseResponse>> CreateExpenseAsync(int userId, CreateExpenseRequest request);
        Task<ApiResponse<PagedResponse<ExpenseResponse>>> GetExpensesAsync(int userId, GetExpensesRequest request);
        Task<ApiResponse<ExpenseResponse>> GetExpenseByIdAsync(int userId, int id);
        Task<ApiResponse<ExpenseResponse>> UpdateExpenseAsync(int userId, int id, UpdateExpenseRequest request);
        Task<ApiResponse<bool>> DeleteExpenseAsync(int userId, int id);
        Task<ApiResponse<SummaryResponse>> GetMonthlySummaryAsync(int userId, GetSummaryRequest request);
    }
}
