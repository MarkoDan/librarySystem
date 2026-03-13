namespace backend.Models
{
    public class Film : Item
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
