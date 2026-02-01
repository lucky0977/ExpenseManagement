using ExpenseManagement.Application.DTOs.Expenses;
using ExpenseManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ExpenseManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ExpenseController : ControllerBase
    {
        private readonly IExpenseService _expenseService;

        public ExpenseController(IExpenseService expenseService)
        {
            _expenseService = expenseService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Ok(await _expenseService.GetAllAsync(userId!));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var expense = await _expenseService.GetByIdAsync(id, userId!);

            return expense == null ? NotFound() : Ok(expense);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateExpenseRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Ok(await _expenseService.CreateAsync(request, userId!));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreateExpenseRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var updated = await _expenseService.UpdateAsync(id, request, userId!);

            return updated ? Ok() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var deleted = await _expenseService.DeleteAsync(id, userId!);

            return deleted ? Ok() : NotFound();
        }

        [HttpGet("month")]
        public async Task<IActionResult> GetByMonth(int month, int year)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Ok(await _expenseService.GetByMonthAsync(month, year, userId!));
        }

        [HttpGet("range")]
        public async Task<IActionResult> GetByDateRange(DateTime from, DateTime to)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Ok(await _expenseService.GetByDateRangeAsync(from, to, userId!));
        }
    }
}
