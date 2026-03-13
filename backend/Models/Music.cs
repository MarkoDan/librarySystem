namespace backend.Models
{
    public class Music:Item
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
