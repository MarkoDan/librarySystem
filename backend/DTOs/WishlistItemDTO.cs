namespace backend.DTOs
{
    public class WishlistItemDTO
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public string ItemTitle { get; set; } = string.Empty;

        public string ItemType { get; set; } = string.Empty;
        public string? CoverImageUrl { get; set; }
        public DateTime AddedDate { get; set; }
        public string? Notes { get; set; }
    }

    // Request to add an item to the wishlist
    public class WishlistCreateDTO
    {
        public int ItemId { get; set; }
        public string? Notes { get; set; }
    }
}
