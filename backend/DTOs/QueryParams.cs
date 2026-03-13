namespace backend.DTOs
{
    public class ItemQueryParams
    {
        private const int MaxPageSize = 100;
        private int _pageSize = 20;

        public string? Title { get; set; }
        public string? Genre { get; set; }
        public string? ItemType { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value > MaxPageSize ? MaxPageSize : value;
        }
    }

    public class BookQueryParams : ItemQueryParams
    {
 

        public string? Isbn { get; set; }
        public int? Year { get; set; }
        public string? Author { get; set; }
        public int? PageCount { get; set; }


    }

    public class GameQueryParams : ItemQueryParams
    {

        public string? Platform { get; set; }
        public string? Developer { get; set; }
        public string? AgeRating { get; set; }
        public int? MinPlayers { get; set; }
        public int? MaxPlayers {  get; set; }
        public int? ReleaseYear { get; set; }

    }

    public class MagazineQueryParams : ItemQueryParams
    {
        public string? Publisher { get; set; }
        public string? IssueNumber { get; set; }
        public string? Category { get; set; }
        public DateTime? PublishedDate { get; set; }
        public int? PageCount { get; set; }

    }

    public class FilmQueryParams : ItemQueryParams
    {
        public string? Director { get; set; }
        public string? Studio { get; set; }
        public int? ReleaseYear { get; set; }
        public int? DurationMinutes { get; set; }
        public string? AgeRating { get; set; }
        public string? Format { get; set; }
        public string? Cast { get; set; }

    }

    public class MusicQueryParams : ItemQueryParams
    {
        public string? Artist { get; set; }
        public string? Album { get; set; }
        public int? ReleaseYear { get; set; }
        public int? TrackCount { get; set; }
        public string? Format { get; set; }
        public string? Label { get; set; }
        public int? DurationMinutes { get; set; }
    }


}