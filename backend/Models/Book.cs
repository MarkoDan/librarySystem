namespace backend.Models
{
    public class Book : Item
    {
        //Book Info
        public string Author { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public string? Publisher { get; set; }
        public int? PublishedYear { get; set; }
        public int? PageCount { get; set; }

    }
}
