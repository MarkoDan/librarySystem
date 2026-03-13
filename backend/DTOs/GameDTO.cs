namespace backend.DTOs
{
    public class GameDTO : ItemDTO
    {
        public string? Platform { get; set; }
        public string? Developer { get; set; }
        public string? AgeRating { get; set; }
        public int? MinPlayers { get; set; }
        public int? MaxPlayers { get; set; }
        public int? ReleaseYear { get; set; }
    }

    public class GameCreateDTO : ItemCreateDTO
    {
  
        public string? Platform { get; set; }
        public string? Developer { get; set; }
        public string? AgeRating { get; set; }
        public int? MinPlayers { get; set; }
        public int? MaxPlayers { get; set; }
        public int? ReleaseYear { get; set; }
    }

    public class GameUpdateDTO : ItemUpdateDTO
    {
        public int? AvailableCopies { get; set; } //TEST

        public string? Platform { get; set; }
        public string? Developer { get; set; }
        public string? AgeRating { get; set; }
        public int? MinPlayers { get; set; }
        public int? MaxPlayers { get; set; }
        public int? ReleaseYear { get; set; }
    }

}
