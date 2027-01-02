using Application.Entities;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Shared.Common;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class ExpenseService(IExpenseRepository repository) : IExpenseService
    {
        public async Task<ApiResponse<ExpenseResponse>> CreateExpenseAsync(int userId, CreateExpenseRequest request)
        {
            var expense = new Expense
            {
                UserId = userId,
                CategoryId = request.CategoryId,
                Amount = request.Amount,
                ExpenseDate = request.ExpenseDate.Date,
                Note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim()
            };

            var id = await repository.CreateAsync(expense);
            if (id == -1)
            {
                return ApiResponse<ExpenseResponse>.Fail(400, "Category not found.");
            }

            var response = new ExpenseResponse
            {
                Id = id,
                CategoryId = expense.CategoryId,
                Amount = expense.Amount,
                ExpenseDate = expense.ExpenseDate,
                Note = expense.Note
            };

            return ApiResponse<ExpenseResponse>.Success(response, "Expense created.", 201);
        }

        public async Task<ApiResponse<PagedResponse<ExpenseResponse>>> GetExpensesAsync(int userId, GetExpensesRequest request)
        {
            var rows = (await repository.GetByUserAsync(
                userId,
                request.FromDate?.Date,
                request.ToDate?.Date,
                request.CategoryId,
                request.PageNumber,
                request.PageSize)).ToList();

            var paged = new PagedResponse<ExpenseResponse>
            {
                Items = rows.Select(r => new ExpenseResponse
                {
                    Id = r.Id,
                    CategoryId = r.CategoryId,
                    CategoryName = r.CategoryName,
                    Amount = r.Amount,
                    ExpenseDate = r.ExpenseDate,
                    Note = r.Note
                }).ToList(),
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalCount = rows.FirstOrDefault()?.TotalCount ?? 0
            };

            return ApiResponse<PagedResponse<ExpenseResponse>>.Success(paged, "Success");
        }
        public async Task<ApiResponse<ExpenseResponse>> GetExpenseByIdAsync(int userId, int id)
        {
            var expense = await repository.GetByIdAsync(id, userId);
            if (expense is null)
            {
                return ApiResponse<ExpenseResponse>.Fail(404, "Expense not found.");
            }

            var response = new ExpenseResponse
            {
                Id = expense.Id,
                CategoryId = expense.CategoryId,
                CategoryName = expense.CategoryName,
                Amount = expense.Amount,
                ExpenseDate = expense.ExpenseDate,
                Note = expense.Note
            };

            return ApiResponse<ExpenseResponse>.Success(response, "Success");
        }
        public async Task<ApiResponse<ExpenseResponse>> UpdateExpenseAsync(int userId, int id, UpdateExpenseRequest request)
        {
            var expense = new Expense
            {
                Id = id,
                UserId = userId,
                CategoryId = request.CategoryId,
                Amount = request.Amount,
                ExpenseDate = request.ExpenseDate.Date,
                Note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim()
            };

            var status = await repository.UpdateAsync(expense);

            if (status == 0)
            {
                return ApiResponse<ExpenseResponse>.Fail(404, "Expense not found.");
            }
            if (status == -1)
            {
                return ApiResponse<ExpenseResponse>.Fail(400, "Category not found.");
            }

            var response = new ExpenseResponse
            {
                Id = id,
                CategoryId = expense.CategoryId,
                Amount = expense.Amount,
                ExpenseDate = expense.ExpenseDate,
                Note = expense.Note
            };

            return ApiResponse<ExpenseResponse>.Success(response, "Expense updated.");
        }
        public async Task<ApiResponse<bool>> DeleteExpenseAsync(int userId, int id)
        {
            var status = await repository.DeleteAsync(id, userId);
            if (status == 0)
            {
                return ApiResponse<bool>.Fail(404, "Expense not found.");
            }

            return ApiResponse<bool>.Success(true, "Expense deleted.");
        }
        public async Task<ApiResponse<SummaryResponse>> GetMonthlySummaryAsync(int userId, GetSummaryRequest request)
        {
            var now = DateTime.UtcNow;
            var year = request.Year ?? now.Year;
            var month = request.Month ?? now.Month;

            var from = new DateTime(year, month, 1);
            var to = from.AddMonths(1);

            var rows = (await repository.GetMonthlySummaryAsync(userId, from, to)).ToList();
            var overall = rows.Sum(r => r.TotalAmount);

            var response = new SummaryResponse
            {
                Year = year,
                Month = month,
                TotalAmount = overall,
                TotalCount = rows.Sum(r => r.ExpenseCount),
                Categories = rows.Select(r => new CategorySummaryResponse
                {
                    CategoryId = r.CategoryId,
                    CategoryName = r.CategoryName,
                    TotalAmount = r.TotalAmount,
                    ExpenseCount = r.ExpenseCount,
                    Percentage = overall > 0 ? Math.Round(r.TotalAmount / overall * 100, 1) : 0
                }).ToList()
            };

            return ApiResponse<SummaryResponse>.Success(response, "Success");
        }
    }
}