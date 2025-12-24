namespace Expenses.API.Dtos
{
    public class PostTransactionDto
    {
        public string Type { get; set; } // e.g., "income" or "expense"
        public double Amount { get; set; }
        public string Category { get; set; }
    }
}
