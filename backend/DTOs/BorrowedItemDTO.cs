namespace backend.DTOs
{
    public class BorrowedItemDTO
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public string ItemTitle { get; set; } = string.Empty;
        public string ItemType { get; set; } = string.Empty;
        public string? CoverImageUrl { get; set; }
        public DateTime BorrowedDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnedDate { get; set; }

        public string Status { get; set; } = string.Empty;
        public bool IsOverdue => DateTime.UtcNow > DueDate && Status == "Active";
        public string? Notes { get; set; }

    }

    // Used when a user wants to borrow an item (Request)
    public class BorrowRequestDTO
    {
        public int ItemId { get; set; }
    }
}
