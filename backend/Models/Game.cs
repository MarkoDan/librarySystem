namespace backend.Models
{
    public class Game:Item
    {
        public string? Developer { get; set; }
        public string? Platform { get; set; }
        public int? MinPlayers { get; set; }
        public int? MaxPlayers { get; set; }
        public int? ReleaseYear { get; set; }
        public string? AgeRating { get; set; }
    }

}
