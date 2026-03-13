namespace backend.Models
{
    public class WishlistItem
    {
        public int Id { get; set; }

        // Foreign Keys
        public int ItemId { get; set; }
        public string UserId { get; set; } = string.Empty;

        // Navigation Properties
        public Item Item { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;

        // Wishlist Info
        public DateTime AddedDate { get; set; } = DateTime.UtcNow;  
        public string? Notes { get; set; }

    }
}
