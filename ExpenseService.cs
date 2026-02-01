using ExpenseManagement.Application.DTOs.Expenses;
using ExpenseManagement.Application.Interfaces;
using ExpenseManagement.Domain.Entities;

namespace ExpenseManagement.Application.Services
{
    public class ExpenseService : IExpenseService
    {
        private readonly IExpenseRepository _expenseRepository;

        public ExpenseService(IExpenseRepository expenseRepository)
        {
            _expenseRepository = expenseRepository;
        }

        public async Task<List<Expense>> GetAllAsync(string userId)
        {
            return await _expenseRepository.GetAllByUserIdAsync(userId);
        }

        public async Task<Expense?> GetByIdAsync(int id, string userId)
        {
            return await _expenseRepository.GetByIdAndUserIdAsync(id, userId);
        }

        public async Task<Expense> CreateAsync(CreateExpenseRequest request, string userId)
        {
            var expense = new Expense
            {
                Title = request.Title,
                Amount = request.Amount,
                CategoryId = request.CategoryId,
                CreatedAt = request.CreatedAt,
                UserId = userId // ✅ STRING
            };

            await _expenseRepository.AddAsync(expense);
            return expense;
        }

        public async Task<bool> UpdateAsync(int id, CreateExpenseRequest request, string userId)
        {
            var expense = await _expenseRepository.GetByIdAndUserIdAsync(id, userId);
            if (expense == null)
                return false;

            expense.Title = request.Title;
            expense.Amount = request.Amount;
            expense.CategoryId = request.CategoryId;
            expense.CreatedAt = request.CreatedAt;

            await _expenseRepository.UpdateAsync(expense);
            return true;
        }

        public async Task<bool> DeleteAsync(int id, string userId)
        {
            var expense = await _expenseRepository.GetByIdAndUserIdAsync(id, userId);
            if (expense == null)
                return false;

            await _expenseRepository.DeleteAsync(expense);
            return true;
        }

        public async Task<List<Expense>> GetByMonthAsync(int month, int year, string userId)
        {
            if (month < 1 || month > 12)
                throw new ArgumentException("Invalid month");

            return await _expenseRepository.GetByMonthAsync(month, year, userId);
        }

        public async Task<List<Expense>> GetByDateRangeAsync(DateTime from, DateTime to, string userId)
        {
            if (from > to)
                throw new ArgumentException("From date cannot be after To date");

            return await _expenseRepository.GetByDateRangeAsync(from, to, userId);
        }
    }
}
