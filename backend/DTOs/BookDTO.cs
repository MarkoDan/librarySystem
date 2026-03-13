namespace backend.DTOs
{
    public class BookDTO: ItemDTO
    {
        public string Author { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public string? Publisher { get; set; }
        public int? PublishedYear { get; set; }
        public int? PageCount { get; set; }

    }


    public class BookCreateDTO : ItemCreateDTO
    {
        public string Author { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public int? PageCount { get; set; }
        public string? Publisher { get; set; }
        public int? PublishedYear { get; set; }
    }

    public class BookUpdateDTO : ItemUpdateDTO
    {
        public string? Author { get; set; }
        public string? ISBN { get; set; }
        public int? PageCount { get; set; }
        public string? Publisher { get; set; }
        public int? PublishedYear { get; set; }
    }
}
