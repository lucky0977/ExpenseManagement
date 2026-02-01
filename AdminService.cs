using ExpenseManagement.Application.DTOs.Admin;
using ExpenseManagement.Application.Interfaces;
using ExpenseManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ExpenseManagement.Infrastructure.Services
{
    public class AdminService : IAdminService
    {
        private readonly ApplicationDbContext _context;

        public AdminService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardSummaryDto> GetDashboardSummaryAsync()
        {
            // ✅ Basic counts
            var totalUsers = await _context.Users.CountAsync();
            var totalExpenses = await _context.Expenses.CountAsync();

            // ✅ Sum with safety (in case table is empty)
            var totalExpenseAmount = await _context.Expenses
                .Select(e => (decimal?)e.Amount)
                .SumAsync() ?? 0;

            // ✅ Monthly expenses
            var monthlyExpenses = await _context.Expenses
                .GroupBy(e => new
                {
                    e.CreatedAt.Year,
                    e.CreatedAt.Month
                })
                .Select(g => new MonthlyExpenseDto
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    TotalAmount = g.Sum(x => x.Amount)
                })
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .ToListAsync();

            // ✅ Category-wise expenses (NULL SAFE)
            var categoryExpenses = await _context.Expenses
                .Include(e => e.Category)
                .GroupBy(e => e.Category != null ? e.Category.Name : "Uncategorized")
                .Select(g => new CategoryExpenseDto
                {
                    CategoryName = g.Key,
                    TotalAmount = g.Sum(x => x.Amount)
                })
                .OrderByDescending(x => x.TotalAmount)
                .ToListAsync();

            return new DashboardSummaryDto
            {
                TotalUsers = totalUsers,
                TotalExpenses = totalExpenses,
                TotalExpenseAmount = totalExpenseAmount,
                MonthlyExpenses = monthlyExpenses,
                CategoryExpenses = categoryExpenses
            };
        }
    }
}
