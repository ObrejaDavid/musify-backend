namespace Musify.DTOs.ArtistDTOs
{
    public class BandUpdateDTO
    {
        public int Id { get; set; }
        public string? BandName { get; set; }
        public string? Location { get; set; }
        public DateTime? ActiveStart { get; set; }
        public DateTime? ActiveEnd { get; set; }
        public string? ImageUrl { get; set; }
    }
}
