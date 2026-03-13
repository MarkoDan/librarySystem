namespace backend.DTOs
{
    public class MagazineDTO : ItemDTO
    {
        public string? Publisher { get; set; }
        public string? IssueNumber { get; set; }
        public string? Category { get; set; }
        public int? PageCount { get; set; }
        public DateTime? PublishedDate { get; set; }
    }

    public class MagazineCreateDTO : ItemCreateDTO
    {
        public int? PageCount { get; set; }
        public string? Publisher { get; set; }
        public string? IssueNumber { get; set; }
        public string? Category { get; set; }
        public DateTime? PublishedDate { get; set; }
    }

    public class MagazineUpdateDTO : ItemUpdateDTO
    {
        public int? PageCount { get; set; }
        public string? Publisher { get; set; }
        public string? IssueNumber { get; set; }
        public string? Category { get; set; }
        public DateTime? PublishedDate { get; set; }
    }
}
