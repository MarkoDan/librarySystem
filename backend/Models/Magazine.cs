namespace backend.Models
{
    public class Magazine : Item
    {
        public string? Publisher { get; set; }
        public string? IssueNumber { get; set; }
        public string? Category { get; set; }
        public int? PageCount { get; set; }
        public DateTime? PublishedDate { get; set; }
    }
}