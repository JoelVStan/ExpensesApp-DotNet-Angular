namespace Expenses.API.Dtos
{
    public class PutTransactionDto
    {
        public string Type { get; set; } // e.g., "income" or "expense"
        public double Amount { get; set; }
        public string Category { get; set; }
    }
}
