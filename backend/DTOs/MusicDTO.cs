namespace backend.DTOs
{
    public class MusicDTO : ItemDTO
    {

        public string? Artist { get; set; }
        public string? Album { get; set; }
        public int? ReleaseYear { get; set; }
        public int? TrackCount { get; set; }
        public string? Format { get; set; }
        public string? Label { get; set; }
        public int? DurationMinutes { get; set; }
    }

    public class MusicCreateDTO : ItemCreateDTO
    {
        public string? Artist { get; set; }
        public string? Album { get; set; }
        public int? ReleaseYear { get; set; }
        public int? TrackCount { get; set; }
        public string? Format { get; set; }
        public string? Label { get; set; }
        public int? DurationMinutes { get; set; }
    }

    public class MusicUpdateDTO : ItemUpdateDTO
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