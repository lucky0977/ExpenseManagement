using ExpenseManagement.Application.DTOs.Expenses;
using ExpenseManagement.Domain.Entities;

namespace ExpenseManagement.Application.Interfaces
{
    public interface IExpenseService
    {
        Task<List<Expense>> GetAllAsync(string userId);
        Task<Expense?> GetByIdAsync(int id, string userId);
        Task<Expense> CreateAsync(CreateExpenseRequest request, string userId);
        Task<bool> UpdateAsync(int id, CreateExpenseRequest request, string userId);
        Task<bool> DeleteAsync(int id, string userId);

        // 🆕 FILTERS
        Task<List<Expense>> GetByMonthAsync(int month, int year, string userId);
        Task<List<Expense>> GetByDateRangeAsync(DateTime from, DateTime to, string userId);
    }
}
