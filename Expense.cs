using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpenseManagement.Domain.Entities
{
    [Table("expenses")]
    public class Expense
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("title")]
        public string Title { get; set; } = null!;

        [Column("amount")]
        public decimal Amount { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("category_id")]
        public int? CategoryId { get; set; }

        // ✅ Navigation property
        public Category? Category { get; set; }

        // 🔥 FIXED: UserId must be STRING (JWT GUID)
        [Column("user_id")]
        public string UserId { get; set; } = null!;
    }
}
