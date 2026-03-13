namespace backend.DTOs
{
    public class ItemDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? CoverImageUrl { get; set; }
        public string? Language { get; set; }
        public string? ShelfLocation { get; set; }
        public string? Genre { get; set; }
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public string ItemType { get; set; } = string.Empty; // To tell frontend if it's a Book/Game/other
    }
}