namespace ABC_Medical_API.Model
{
    public class Medicine
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Notes { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public string Category { get; set; } = string.Empty;

        public string? Brand { get; set; }

        public DateOnly ExpiryDate { get; set; }
    }
}
