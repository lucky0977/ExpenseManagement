using ExpenseManagement.Application.DTOs;
using ExpenseManagement.Application.Interfaces;
using ExpenseManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ExpenseManagement.Infrastructure.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _context;

        public DashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ REQUIRED by IDashboardService
        public async Task<DashboardSummaryDto> GetSummaryAsync(string userId)
        {
            var today = DateTime.UtcNow.Date;

            var totalSpent = await _context.Expenses
                .Where(e => e.UserId == userId)
                .SumAsync(e => e.Amount);

            var todaySpent = await _context.Expenses
                .Where(e =>
                    e.UserId == userId &&
                    e.CreatedAt.Date == today)
                .SumAsync(e => e.Amount);

            var entries = await _context.Expenses
                .CountAsync(e => e.UserId == userId);

            return new DashboardSummaryDto
            {
                TotalSpent = totalSpent,
                TodaySpent = todaySpent,
                Entries = entries
            };
        }
    }
}
