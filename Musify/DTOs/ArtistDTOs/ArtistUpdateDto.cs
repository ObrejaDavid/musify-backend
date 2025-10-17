namespace Musify.DTOs.ArtistDTOs
{
    public class ArtistUpdateDTO
    {
        public int Id { get; set; }
        public string? StageName { get; set; }
        public string? Location { get; set; }
        public DateTime? ActiveStart { get; set; }
        public DateTime? ActiveEnd { get; set; }
        public string? ImageUrl { get; set; }
    }
}
