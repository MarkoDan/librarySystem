namespace backend.DTOs
{
    // Used when returning film data to the client
    public class FilmDTO : ItemDTO
    {
        public string? Director { get; set; }
        public string? Studio { get; set; }
        public int? ReleaseYear { get; set; }
        public int? DurationMinutes { get; set; }
        public string? AgeRating { get; set; }
        public string? Format { get; set; }
        public string? Cast { get; set; }
    }

    // Used when creating a new film
    public class FilmCreateDTO : ItemCreateDTO
    {

        public string? Director { get; set; }
        public string? Studio { get; set; }
        public int? ReleaseYear { get; set; }
        public int? DurationMinutes { get; set; }
        public string? AgeRating { get; set; }
        public string? Format { get; set; }
        public string? Cast { get; set; }
    }

    // Used when updating an existing film
    public class FilmUpdateDTO : ItemUpdateDTO
    {
        public string? Director { get; set; }
        public string? Studio { get; set; }
        public int? ReleaseYear { get; set; }
        public int? DurationMinutes { get; set; }
        public string? AgeRating { get; set; }
        public string? Format { get; set; }
        public string? Cast { get; set; }
    }
}