namespace backend.DTOs
{
    public abstract class ItemCreateDTO
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? CoverImageUrl { get; set; }
        public string? Language { get; set; }
        public string? ShelfLocation { get; set; }
        public string? Genre { get; set; }
        public int TotalCopies { get; set; }
    }

    public abstract class ItemUpdateDTO
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Genre { get; set; }
        public string? CoverImageUrl { get; set; }
        public string? Language { get; set; }
        public string? ShelfLocation { get; set; }
        public int? TotalCopies { get; set; }
    }

}