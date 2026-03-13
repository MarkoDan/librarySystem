namespace backend.Models
{
    public class BorrowedItem
    {
        public int Id { get; set; }

        // Foreign Keys
        public int ItemId { get; set; }
        public string UserId { get; set; } = string.Empty;

        // Navigation Properties
        public Item Item { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;

        // Borrow Info
        public DateTime BorrowedDate { get; set; } = DateTime.UtcNow;
        public DateTime DueDate { get; set; }
        public DateTime? ReturnedDate { get; set; }

        //Logics
        public LoanStatus Status { get; set; } = LoanStatus.Active;
        public bool IsReturned => Status == LoanStatus.Returned || Status == LoanStatus.Lost || Status == LoanStatus.Damaged; 
        public string? Notes { get; set; }
    }
}
