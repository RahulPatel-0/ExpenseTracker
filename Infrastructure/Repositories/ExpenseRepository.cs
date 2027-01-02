using Application.Entities;
using Application.Interfaces.Repositories;
using Dapper;
using Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class ExpenseRepository(IDapperHelper dapper) : IExpenseRepository
    {
        public async Task<int> CreateAsync(Expense expense)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@UserId", expense.UserId);
            parameters.Add("@CategoryId", expense.CategoryId);
            parameters.Add("@Amount", expense.Amount);
            parameters.Add("@ExpenseDate", expense.ExpenseDate);
            parameters.Add("@Note", expense.Note);
            return await dapper.ExecuteScalarAsync<int>("USP_Expense_Create", parameters);
        }
        public async Task<IEnumerable<ExpenseListItem>> GetByUserAsync(
    int userId, DateTime? fromDate, DateTime? toDate, int? categoryId, int pageNumber, int pageSize)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            parameters.Add("@FromDate", fromDate);
            parameters.Add("@ToDate", toDate);
            parameters.Add("@CategoryId", categoryId);
            parameters.Add("@PageNumber", pageNumber);
            parameters.Add("@PageSize", pageSize);
            return await dapper.QueryAsync<ExpenseListItem>("USP_Expense_GetByUser", parameters);
        }
        public async Task<ExpenseListItem?> GetByIdAsync(int id, int userId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@Id", id);
            parameters.Add("@UserId", userId);
            return await dapper.QuerySingleOrDefaultAsync<ExpenseListItem>(
                "usp_Expense_GetById", parameters);
        }

        public async Task<int> UpdateAsync(Expense expense)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@Id", expense.Id);
            parameters.Add("@UserId", expense.UserId);
            parameters.Add("@CategoryId", expense.CategoryId);
            parameters.Add("@Amount", expense.Amount);
            parameters.Add("@ExpenseDate", expense.ExpenseDate);
            parameters.Add("@Note", expense.Note);
            return await dapper.ExecuteScalarAsync<int>("USP_Expense_Update", parameters);
        }
        public async Task<int> DeleteAsync(int id, int userId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@Id", id);
            parameters.Add("@UserId", userId);
            return await dapper.ExecuteScalarAsync<int>(
                "usp_Expense_Delete", parameters);
        }
        public async  Task<IEnumerable<CategorySummaryItem>> GetMonthlySummaryAsync(int userId, DateTime fromDate, DateTime toDate)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            parameters.Add("@FromDate", fromDate);
            parameters.Add("@ToDate", toDate);
            return await dapper.QueryAsync<CategorySummaryItem>( "usp_Expense_GetMonthlySummary",parameters);
        }
    }
}